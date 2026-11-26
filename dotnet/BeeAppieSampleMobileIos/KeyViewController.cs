using BeeAppieSamples;

namespace BeeAppieSampleMobileIos;

/// <summary>Shown at the first launch without an app key: the developer pastes their app's test key, kept on the device.</summary>
public sealed class KeyViewController (Action<UINavigationController> connected) : UIViewController {
	public override void ViewDidLoad ()
	{
		base.ViewDidLoad ();
		OverrideUserInterfaceStyle = UIUserInterfaceStyle.Light;
		View!.BackgroundColor = SampleUI.Cream;
		Title = "BeeAppie";

		var key = new UITextField {
			Placeholder = SampleKey.Placeholder, BorderStyle = UITextBorderStyle.RoundedRect,
			AutocorrectionType = UITextAutocorrectionType.No, AutocapitalizationType = UITextAutocapitalizationType.None
		};
		var status = SampleUI.Label (14, SampleUI.Danger);
		var connect = SampleUI.Button ("Connect", SampleKind.Primary, () => {
			if (SampleKey.Save (key.Text) is { } problem)
				status.Text = problem;
			else
				connected (NavigationController!);
		});
		var page = new UIStackView ([
			SampleUI.Label (22, SampleUI.Ink, bold: true, text: SampleKey.Title),
			SampleUI.Label (14, SampleUI.Muted, text: SampleKey.Message),
			key, connect, status
		]) { Axis = UILayoutConstraintAxis.Vertical, Spacing = 16, TranslatesAutoresizingMaskIntoConstraints = false };
		View.AddSubview (page);
		NSLayoutConstraint.ActivateConstraints ([
			page.TopAnchor.ConstraintEqualTo (View.SafeAreaLayoutGuide.TopAnchor, 24),
			page.LeadingAnchor.ConstraintEqualTo (View.LeadingAnchor, 24),
			page.TrailingAnchor.ConstraintEqualTo (View.TrailingAnchor, -24)
		]);
	}
}
