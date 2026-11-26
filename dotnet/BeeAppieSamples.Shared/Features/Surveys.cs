using BeeAppie.Contracts;

namespace BeeAppieSamples;

public static partial class SampleFeatures
{
    // Feature surveys (docs/plans/19-feature-surveys.md): shown by the UI packages.
    public static SampleFeature Surveys(ISampleUi ui) => new("Engage", "⭐", "Feature surveys", "One question, inline or over the screen",
        SurveysAbout, "Features/Surveys.cs",
        ui.HasScreens
            ?
            [
                // Inline: the view asks its survey where it sits, and takes no space when there is none to ask.
                new SampleViewItem(SampleView.InlineSurvey),
                // Over the screen: a card at the bottom, closed by an answer or a tap outside.
                new SampleAction("Ask a survey over the screen", SampleKind.Primary, async () => SurveyResultText(await ui.ShowSurveyCardAsync(CardSurveyKey)))
            ]
            : []);

    /// <summary>
    /// The surveys to create under Surveys in the dashboard, with these keys: one asked inline, one as a card over the screen.
    /// With Ask again set and no wait between surveys, the sample can show them more than once.
    /// </summary>
    public const string InlineSurveyKey = "sample-value", CardSurveyKey = "sample-helpful";

    public const string SurveysAbout =
        "One question about a feature, set up in the dashboard (Surveys) and shown by key: inline here, or as a card over the screen. " +
        "Each install is asked once (these two again a day later); a low answer with a comment arrives under Feedback.";

    public static string SurveyResultText(SurveyResult result) => result switch
    {
        SurveyResult.Answered => "Survey answered",
        SurveyResult.Dismissed => "Survey closed without an answer (counts as asked)",
        _ => "No survey to ask now (not live, answered already, offline, or a plan without surveys)"
    };
}
