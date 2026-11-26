using BeeAppie.Contracts;
using BeeAppie.Core;
using BeeAppie.Maui;
using BeeAppieSamples;

namespace BeeAppieSampleMaui;

public partial class SurveysPage : FeaturePage
{
    public SurveysPage()
    {
        InitializeComponent();
        About = SampleFeatures.SurveysAbout;
        // Inline: the view asks its survey where it sits, and takes no space when there is none to ask.
        InlineSurvey.SurveyKey = SampleFeatures.InlineSurveyKey;
    }

    private void OnNoSurvey(object? sender, EventArgs e) => Log(SampleFeatures.SurveyResultText(SurveyResult.NotShown) + " (inline)");

    private void OnSurveyFinished(object? sender, SurveyResult result) => Log(SampleFeatures.SurveyResultText(result) + " (inline)");

    // Over the screen: a card at the bottom, closed by an answer or a tap outside.
    private async void OnShowSurvey(object? sender, EventArgs e) =>
        Log(SampleFeatures.SurveyResultText(await BeeAppieUI.ShowSurveyAsync(SampleFeatures.CardSurveyKey, SurveyPosition.Bottom, Navigation)));
}
