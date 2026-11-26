#nullable enable
using BeeAppie.Unity;
using BeeAppie.Unity.UI;

namespace BeeAppieSample
{
    public static partial class SampleFeatures
    {
        // Create the survey under Surveys in the dashboard, with the key below. Unity has the card over the game only.
        public static SampleFeature Surveys() => new SampleFeature("Engage", "Feature surveys", "One question, over the game",
            "One question about a feature, set up in the dashboard (Surveys) and shown by key, as a card over the game. Each install is asked once " +
            "(this one again a day later); a low answer with a comment arrives under Feedback.",
            "Features/Surveys.cs",
            new SampleAction("Ask a survey over the game", SampleKind.Primary, async () =>
                SurveyResultText(await BeeAppieUI.ShowSurveyAsync(CardSurveyKey, SurveyPosition.Bottom))));

        public const string CardSurveyKey = "sample-helpful";

        public static string SurveyResultText(SurveyResult result) => result switch
        {
            SurveyResult.Answered => "Survey answered",
            SurveyResult.Dismissed => "Survey closed without an answer (counts as asked)",
            _ => "No survey to ask now (not live, answered already, offline, or a plan without surveys)"
        };
    }
}
