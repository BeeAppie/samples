using BeeAppie.Maui;

namespace BeeAppieSampleMaui;

public partial class PollsPage : FeaturePage
{
    public PollsPage() => InitializeComponent();

    private async void OnOpenPolls(object? sender, EventArgs e) => await Run(null, () => Navigation.PushAsync(PageFactory.GetPollsPage()));
    private async void OnOpenCommunications(object? sender, EventArgs e) => await Run(null, () => Navigation.PushAsync(PageFactory.GetCommunicationsPage()));
}
