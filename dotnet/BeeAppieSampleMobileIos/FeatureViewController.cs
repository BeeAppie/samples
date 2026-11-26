using BeeAppie.Core;
using BeeAppieSamples;

namespace BeeAppieSampleMobileIos;

/// <summary>
/// A feature's page: what it does, a card with its buttons, their results, and its code's file; the navigation bar has its
/// title and the back button. What each button does is in BeeAppieSamples.Shared/Features/ (the file the page names).
/// </summary>
public sealed class FeatureViewController (SampleFeature feature, MainViewController home) : UIViewController {
	readonly UILabel results = SampleUI.Label (12, SampleUI.Ink);
	readonly List<Action> detach = [];
	UIView resultsCard = null!;

	public override void ViewDidLoad ()
	{
		base.ViewDidLoad ();
		Title = feature.Title;
		View!.BackgroundColor = SampleUI.Cream;

		resultsCard = SampleUI.Card (SampleUI.Label (15, SampleUI.Ink, bold: true, text: "Results"), results);
		resultsCard.Hidden = true;
		var page = new UIStackView { Axis = UILayoutConstraintAxis.Vertical, Spacing = 16, TranslatesAutoresizingMaskIntoConstraints = false };
		page.AddArrangedSubview (SampleUI.Label (13, SampleUI.Muted, text: feature.About));
		page.AddArrangedSubview (SampleUI.Card (feature.Items.Select (Item).ToArray ()));
		page.AddArrangedSubview (resultsCard);
		if (feature.File is { } file)
			page.AddArrangedSubview (SampleUI.Label (12, SampleUI.Muted, text: $"Code: BeeAppieSamples.Shared/{file}"));
		SampleUI.Fill (View, page);
	}

	public override void ViewWillAppear (bool animated)
	{
		base.ViewWillAppear (animated);
		NavigationController!.SetNavigationBarHidden (false, animated);
		// The screen goes into the trail sent with errors and crashes.
		BeeAppieSdk.Instance.Screen (feature.Title);
	}

	public override void ViewDidDisappear (bool animated)
	{
		base.ViewDidDisappear (animated);
		// Back to the list: this page is gone.
		if (IsMovingFromParentViewController)
			detach.ForEach (d => d ());
	}

	void Write (string message)
	{
		var line = SampleLog.Add (message);
		if (line.Length == 0)
			return;
		results.Text = string.IsNullOrEmpty (results.Text) ? line : $"{line}\n{results.Text}";
		resultsCard.Hidden = false;
	}

	UIView Item (SampleItem item) => item switch {
		SampleAction action => SampleUI.Button (action.Title, action.Kind, async () => {
			Write (await SampleCatalog.RunAsync (action));
			home.ShowStatus ();
		}),
		SampleLiveAction live => SampleUI.Button (live.Title, live.Kind, async () => {
			await live.Run (line => InvokeOnMainThread (() => Write (line)));
			home.ShowStatus ();
		}),
		// Not through RunAsync: its catch would report the crash as a failed button.
		SampleUnguarded unguarded => SampleUI.Button (unguarded.Title, SampleKind.Danger, unguarded.Run),
		SampleViewItem { View: SampleView.Status } => Follow (SampleFeatures.Status),
		SampleViewItem { View: SampleView.Config } => Follow (() => SampleFeatures.ConfigSummary (BeeAppieSdk.Instance.Config)),
		SampleViewItem { View: SampleView.PlayerName } => PlayerField (),
		SampleViewItem { View: SampleView.Activity } => ActivityLabel (),
		_ => throw new ArgumentOutOfRangeException (nameof (item), $"{item} needs BeeAppie's screens")
	};

	/// <summary>A label kept up to date while the page is open, as the status or the config change.</summary>
	UILabel Follow (Func<string> value)
	{
		var label = SampleUI.Label (13, SampleUI.Ink, text: value ());
		Action update = () => label.Text = value ();
		home.Changed += update;
		detach.Add (() => home.Changed -= update);
		return label;
	}

	UITextField PlayerField ()
	{
		var player = new UITextField {
			Text = home.PlayerName, Placeholder = "Player name, e.g. alice", BorderStyle = UITextBorderStyle.RoundedRect,
			AutocorrectionType = UITextAutocorrectionType.No
		};
		player.EditingChanged += (_, _) => home.PlayerName = player.Text ?? "";
		return player;
	}

	UILabel ActivityLabel ()
	{
		var lines = SampleUI.Label (11, SampleUI.Ink);
		lines.Font = UIFont.GetMonospacedSystemFont (11, UIFontWeight.Regular)!;
		void Show () => lines.Text = SampleLog.All.Count == 0 ? "Nothing yet: what the feature pages do shows up here." : string.Join ("\n", SampleLog.All);
		Show ();
		Action<string> added = _ => InvokeOnMainThread (Show);
		SampleLog.Added += added;
		detach.Add (() => SampleLog.Added -= added);
		return lines;
	}
}
