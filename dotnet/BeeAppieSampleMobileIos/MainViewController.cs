using BeeAppie.Contracts;
using BeeAppie.Core;
using BeeAppie.Mobile;
using BeeAppieSamples;
using CoreGraphics;

namespace BeeAppieSampleMobileIos;

/// <summary>
/// A plain .NET for iOS app on BeeAppie.Mobile, what Avalonia and Uno apps run on under their UI. The home page lists every
/// feature by group (BeeAppieSamples.Shared/SampleCatalog.cs); a feature opens its page (FeatureViewController), and its SDK
/// calls are in BeeAppieSamples.Shared/Features/. BeeAppie's ready-made screens come with the UI packages (MAUI, Avalonia, Uno samples).
/// </summary>
public sealed class MainViewController : UIViewController, ISampleUi {
	readonly UILabel status = SampleUI.Label (13, SampleUI.Muted);
	readonly UILabel welcome = SampleUI.Label (17, SampleUI.Ink, bold: true);
	readonly UILabel appStatus = SampleUI.Label (15, SampleUI.Rgb (0x5C3D00));
	readonly UILabel suspension = SampleUI.Label (15, SampleUI.Rgb (0x7A1A14));

	/// <summary>The status or the config changed: an open page that shows them updates.</summary>
	public event Action? Changed;

	/// <summary>The test player's name, as typed on the Account page.</summary>
	public string PlayerName { get; set; } = "alice";

	public override void ViewDidLoad ()
	{
		base.ViewDidLoad ();
		OverrideUserInterfaceStyle = UIUserInterfaceStyle.Light;
		NavigationController!.OverrideUserInterfaceStyle = UIUserInterfaceStyle.Light;
		NavigationController.NavigationBar.TintColor = SampleUI.Ink;
		View!.BackgroundColor = SampleUI.Cream;
		Title = "BeeAppie";

		var beeAppie = BeeAppieSdk.Instance;
		beeAppie.UserChanged += (_, _) => InvokeOnMainThread (ShowStatus);
		beeAppie.Suspended += (_, _) => InvokeOnMainThread (ShowStatus);
		beeAppie.ConfigChanged += (_, config) => InvokeOnMainThread (() => ShowConfig (config));
		beeAppie.PushNotificationOpened += (_, push) => SampleLog.Add ($"Opened from a notification: {push.CommunicationId ?? push.ConversationId}");

		var page = new UIStackView { Axis = UILayoutConstraintAxis.Vertical, Spacing = 12, TranslatesAutoresizingMaskIntoConstraints = false };
		page.AddArrangedSubview (Header ());
		// Which app key the sample uses, in case you don't remember; a pasted one can be swapped.
		var key = SampleUI.Label (12, SampleUI.Muted, text: SampleKey.InUse);
		UIButton? changeKey = null;
		changeKey = SampleUI.Button (SampleKey.Change, SampleKind.Plain, () => {
			SampleKey.Forget ();
			key.Text = SampleKey.Forgotten;
			changeKey!.Hidden = true;
		});
		changeKey.Hidden = !SampleKey.CanChange;
		page.AddArrangedSubview (SampleUI.Card (welcome, status, SampleUI.Banner (appStatus, 0xFFF4D6), SampleUI.Banner (suspension, 0xFDE2E1), key, changeKey));
		foreach (var group in SampleCatalog.All (this).GroupBy (f => f.Group)) {
			var heading = SampleUI.Label (13, SampleUI.Muted, bold: true, text: group.Key.ToUpperInvariant ());
			page.AddArrangedSubview (Padded (heading, new UIEdgeInsets (8, 4, 0, 0)));
			var rows = new UIStackView { Axis = UILayoutConstraintAxis.Vertical, BackgroundColor = UIColor.White };
			rows.Layer.CornerRadius = 12;
			rows.Layer.BorderWidth = 1;
			rows.Layer.BorderColor = SampleUI.CardBorder.CGColor;
			foreach (var feature in group) {
				if (rows.ArrangedSubviews.Length > 0)
					rows.AddArrangedSubview (Divider ());
				rows.AddArrangedSubview (Row (feature));
			}
			page.AddArrangedSubview (rows);
		}
		SampleUI.Fill (View, page);

		_ = StartAsync (beeAppie);
	}

	public override void ViewWillAppear (bool animated)
	{
		base.ViewWillAppear (animated);
		// The home page has its own header; feature pages show the bar with a back button.
		NavigationController!.SetNavigationBarHidden (true, animated);
		// The screen goes into the trail sent with errors and crashes.
		BeeAppieSdk.Instance.Screen ("Home");
	}

	async Task StartAsync (BeeAppieSdk beeAppie)
	{
		await beeAppie.EnsureStartedAsync ();
		ShowStatus ();
		ShowConfig (beeAppie.Config);
		// Built with -p:BeeAppieSelfTest=true (BeeAppieSamples.Shared/Samples.props): every feature, once.
		if (SampleSettings.SelfTest) {
			await SampleSelfTest.RunAsync (BeeAppieSdk.Instance, Platform, line => SampleLog.Add (line));
			if (SampleSettings.Crash)
				SampleSelfTest.Crash (BeeAppieSdk.Instance);
		}
	}

	public void ShowStatus ()
	{
		status.Text = SampleFeatures.Status ();
		Show (suspension, SampleFeatures.Suspension (BeeAppieSdk.Instance.Suspension));
		Changed?.Invoke ();
	}

	void ShowConfig (RemoteConfig remoteConfig)
	{
		// Remote config: values the dashboard changes without a new release.
		welcome.Text = remoteConfig.GetString ("welcome_message", "Welcome!");
		Show (appStatus, SampleFeatures.AppStatus (remoteConfig));
		Changed?.Invoke ();
	}

	static void Show (UILabel label, string? message)
	{
		label.Text = message;
		label.Superview!.Hidden = message is null;
	}

	UIView Row (SampleFeature feature)
	{
		var icon = SampleUI.Label (18, SampleUI.Ink, text: feature.Icon);
		icon.TextAlignment = UITextAlignment.Center;
		icon.BackgroundColor = SampleUI.Sand;
		icon.Layer.CornerRadius = 8;
		icon.ClipsToBounds = true;
		icon.WidthAnchor.ConstraintEqualTo (36).Active = true;
		icon.HeightAnchor.ConstraintEqualTo (36).Active = true;
		var texts = new UIStackView ([SampleUI.Label (15, SampleUI.Ink, bold: true, text: feature.Title), SampleUI.Label (12, SampleUI.Muted, text: feature.Line)]) {
			Axis = UILayoutConstraintAxis.Vertical, Spacing = 2
		};
		var chevron = SampleUI.Label (22, SampleUI.Muted, text: "›");
		chevron.SetContentHuggingPriority (1000, UILayoutConstraintAxis.Horizontal);
		var row = new UIStackView ([icon, texts, chevron]) { Spacing = 12, Alignment = UIStackViewAlignment.Center, LayoutMarginsRelativeArrangement = true };
		row.LayoutMargins = new UIEdgeInsets (10, 12, 10, 12);
		row.AddGestureRecognizer (new UITapGestureRecognizer (() => Open (feature)));
		return row;
	}

	void Open (SampleFeature feature) => NavigationController!.PushViewController (new FeatureViewController (feature, this), true);

	static UIView Divider ()
	{
		var line = new UIView { BackgroundColor = SampleUI.CardBorder, TranslatesAutoresizingMaskIntoConstraints = false };
		line.HeightAnchor.ConstraintEqualTo (1).Active = true;
		return Padded (line, new UIEdgeInsets (0, 60, 0, 0));
	}

	static UIView Padded (UIView view, UIEdgeInsets insets)
	{
		var box = new UIStackView ([view]) { LayoutMarginsRelativeArrangement = true };
		box.LayoutMargins = insets;
		return box;
	}

	static UIView Header ()
	{
		var titles = new UIStackView ([SampleUI.Label (26, SampleUI.Ink, bold: true, text: "BeeAppie"), SampleUI.Label (13, SampleUI.Muted, text: ".NET for iOS sample")]) {
			Axis = UILayoutConstraintAxis.Vertical
		};
		var header = new UIStackView ([new LogoView (), titles]) { Spacing = 12, Alignment = UIStackViewAlignment.Center };
		header.LayoutMargins = new UIEdgeInsets (8, 4, 4, 0);
		header.LayoutMarginsRelativeArrangement = true;
		return header;
	}

	// What the shared features need from the sample's UI. No ready-made screens here: the SDK alone.

	public string Platform => "dotnet-ios";
	string ISampleUi.Player => string.IsNullOrWhiteSpace (PlayerName) ? "alice" : PlayerName.Trim ();
	bool ISampleUi.HasScreens => false;
	bool ISampleUi.HasPush => true;
	Task ISampleUi.OpenAsync (SampleScreen screen) => throw new NotSupportedException ();
	Task ISampleUi.OpenConversationAsync (string conversationId) => throw new NotSupportedException ();
	Task<bool> ISampleUi.AskConsentAsync () => throw new NotSupportedException ();
	Task<SurveyResult> ISampleUi.ShowSurveyCardAsync (string surveyKey) => throw new NotSupportedException ();
	Task<bool> ISampleUi.ShowFullscreenPromoAsync () => throw new NotSupportedException ();
	Task<bool> ISampleUi.RequestPushPermissionAsync () => BeeAppieMobilePush.RequestPermissionAsync ();

	Task<bool> ISampleUi.ConfirmAsync (string title, string message, string confirm)
	{
		var answer = new TaskCompletionSource<bool> ();
		var alert = UIAlertController.Create (title, message, UIAlertControllerStyle.Alert);
		alert.AddAction (UIAlertAction.Create ("Cancel", UIAlertActionStyle.Cancel, _ => answer.TrySetResult (false)));
		alert.AddAction (UIAlertAction.Create (confirm, UIAlertActionStyle.Destructive, _ => answer.TrySetResult (true)));
		(NavigationController?.TopViewController ?? this).PresentViewController (alert, true, null);
		return answer.Task;
	}

	/// <summary>BeeAppie's logo, as on the website: a honey hexagon with three lines.</summary>
	sealed class LogoView : UIView {
		public LogoView ()
		{
			BackgroundColor = UIColor.Clear;
			TranslatesAutoresizingMaskIntoConstraints = false;
			WidthAnchor.ConstraintEqualTo (40).Active = true;
			HeightAnchor.ConstraintEqualTo (40).Active = true;
		}

		public override void Draw (CGRect rect)
		{
			using var context = UIGraphics.GetCurrentContext ()!;
			context.ScaleCTM (Bounds.Width / 28, Bounds.Height / 28);
			context.AddLines ([new (14, 1.5), new (25, 7.75), new (25, 20.25), new (14, 26.5), new (3, 20.25), new (3, 7.75)]);
			context.ClosePath ();
			context.SetFillColor (SampleUI.Honey.CGColor);
			context.FillPath ();
			foreach (var (x1, x2, y) in new [] { (9.0, 19.0, 11.5), (9.0, 19.0, 15.0), (10.5, 17.5, 18.5) }) {
				context.MoveTo ((nfloat) x1, (nfloat) y);
				context.AddLineToPoint ((nfloat) x2, (nfloat) y);
			}
			context.SetStrokeColor (SampleUI.Ink.CGColor);
			context.SetLineWidth (2.2f);
			context.SetLineCap (CGLineCap.Round);
			context.StrokePath ();
		}
	}
}

/// <summary>Not part of BeeAppie: the sample's look, shared by the home page and the feature pages.</summary>
static class SampleUI {
	public static readonly UIColor Honey = Rgb (0xF5B301);
	public static readonly UIColor Ink = Rgb (0x1F1B16);
	public static readonly UIColor Muted = Rgb (0x6E6758);
	public static readonly UIColor Cream = Rgb (0xFAF8F3);
	public static readonly UIColor Sand = Rgb (0xF3EFE6);
	public static readonly UIColor CardBorder = Rgb (0xECE6D9);
	public static readonly UIColor Danger = Rgb (0xB42318);
	public static readonly UIColor DangerLight = Rgb (0xFDE2E1);

	/// <summary>A scrolling page in <paramref name="view"/>: <paramref name="page"/> inset 16 points, clear of the top bars.</summary>
	public static UIScrollView Fill (UIView view, UIView page)
	{
		var scroll = new UIScrollView { TranslatesAutoresizingMaskIntoConstraints = false, KeyboardDismissMode = UIScrollViewKeyboardDismissMode.OnDrag };
		scroll.AddSubview (page);
		view.AddSubview (scroll);
		NSLayoutConstraint.ActivateConstraints ([
			scroll.TopAnchor.ConstraintEqualTo (view.SafeAreaLayoutGuide.TopAnchor),
			scroll.BottomAnchor.ConstraintEqualTo (view.BottomAnchor),
			scroll.LeadingAnchor.ConstraintEqualTo (view.LeadingAnchor),
			scroll.TrailingAnchor.ConstraintEqualTo (view.TrailingAnchor),
			page.TopAnchor.ConstraintEqualTo (scroll.ContentLayoutGuide.TopAnchor, 16),
			page.BottomAnchor.ConstraintEqualTo (scroll.ContentLayoutGuide.BottomAnchor, -24),
			page.LeadingAnchor.ConstraintEqualTo (scroll.FrameLayoutGuide.LeadingAnchor, 16),
			page.TrailingAnchor.ConstraintEqualTo (scroll.FrameLayoutGuide.TrailingAnchor, -16),
		]);
		return scroll;
	}

	public static UIStackView Card (params UIView [] content)
	{
		var stack = new UIStackView (content) { Axis = UILayoutConstraintAxis.Vertical, Spacing = 8 };
		stack.LayoutMargins = new UIEdgeInsets (16, 16, 16, 16);
		stack.LayoutMarginsRelativeArrangement = true;
		stack.BackgroundColor = UIColor.White;
		stack.Layer.CornerRadius = 12;
		stack.Layer.BorderWidth = 1;
		stack.Layer.BorderColor = CardBorder.CGColor;
		return stack;
	}

	public static UIView Banner (UILabel label, uint color)
	{
		var banner = new UIStackView ([label]) { Hidden = true, BackgroundColor = Rgb (color), LayoutMarginsRelativeArrangement = true };
		banner.LayoutMargins = new UIEdgeInsets (12, 12, 12, 12);
		banner.Layer.CornerRadius = 8;
		return banner;
	}

	public static UIButton Button (string text, SampleKind kind, Action onTap)
	{
		var (background, foreground) = kind switch {
			SampleKind.Primary => (Honey, Ink),
			SampleKind.Danger => (DangerLight, Danger),
			_ => (Sand, Ink)
		};
		var configuration = UIButtonConfiguration.FilledButtonConfiguration;
		configuration.Title = text;
		configuration.BaseBackgroundColor = background;
		configuration.BaseForegroundColor = foreground;
		configuration.ContentInsets = new NSDirectionalEdgeInsets (12, 12, 12, 12);
		configuration.Background.CornerRadius = 8;
		configuration.CornerStyle = UIButtonConfigurationCornerStyle.Fixed;
		configuration.TitleAlignment = UIButtonConfigurationTitleAlignment.Center;
		var button = UIButton.GetButton (configuration, null);
		button.PrimaryActionTriggered += (_, _) => onTap ();
		return button;
	}

	public static UILabel Label (float size, UIColor color, bool bold = false, string? text = null) => new () {
		Text = text,
		Font = (bold ? UIFont.BoldSystemFontOfSize (size) : UIFont.SystemFontOfSize (size))!,
		TextColor = color,
		Lines = 0,
	};

	public static UIColor Rgb (uint rgb) => UIColor.FromRGB ((byte) (rgb >> 16), (byte) (rgb >> 8), (byte) rgb);
}
