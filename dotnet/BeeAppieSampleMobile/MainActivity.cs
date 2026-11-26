using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Util;
using Android.Views;
using BeeAppie.Contracts;
using BeeAppie.Core;
using BeeAppie.Mobile;
using BeeAppieSamples;

namespace BeeAppieSampleMobile;

/// <summary>
/// A plain .NET for Android app on BeeAppie.Mobile, what Avalonia and Uno apps run on under their UI. The home page lists
/// every feature by group (BeeAppieSamples.Shared/SampleCatalog.cs); a feature opens its page, and its SDK calls are in
/// BeeAppieSamples.Shared/Features/. BeeAppie's ready-made screens come with the UI packages (MAUI, Avalonia, Uno samples).
/// </summary>
[Activity(Label = "@string/app_name", MainLauncher = true, Theme = "@android:style/Theme.Material.Light.NoActionBar")]
public class MainActivity : Activity, ISampleUi
{
    private static readonly Color Honey = Color.ParseColor("#F5B301");
    private static readonly Color Ink = Color.ParseColor("#1F1B16");
    private static readonly Color Muted = Color.ParseColor("#6E6758");
    private static readonly Color Cream = Color.ParseColor("#FAF8F3");
    private static readonly Color Sand = Color.ParseColor("#F3EFE6");
    private static readonly Color CardBorder = Color.ParseColor("#ECE6D9");
    private static readonly Color Danger = Color.ParseColor("#B42318");
    private static readonly Color DangerLight = Color.ParseColor("#FDE2E1");

    private TextView _status = null!;
    private TextView _welcome = null!;
    private TextView _appStatus = null!;
    private TextView _suspension = null!;
    private ScrollView _home = null!;
    private View? _page;
    private string _player = "alice";

    /// <summary>The status or the config changed: an open page that shows them updates.</summary>
    private event Action? Changed;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        // Your app's test key: pasted when the sample first opens (KeyView), or built in with -p:BeeAppieAppKey=bak_test_…
        // BeeAppie's production API, unless the build names another (SampleSettings.ApiAddress).
        if (SampleSettings.AppKey is not { } appKey)
        {
            SetContentView(KeyView());
            return;
        }
        // As an Avalonia or Uno app would: from the app's code, once its activity exists.
        var beeAppie = BeeAppieMobile.Start(appKey, options =>
        {
            if (SampleSettings.ApiAddress() is { } api)
                options.BaseAddress = api;
        });
        // The permission is asked from the Push page, as an app would at a good moment rather than at launch.
        BeeAppieMobilePush.Start(options => options.AskForPermissionAtStartup = false);
        beeAppie.PushNotificationOpened += (_, push) => SampleLog.Add($"Opened from a notification: {push.CommunicationId ?? push.ConversationId}");
        beeAppie.UserChanged += (_, _) => RunOnUiThread(ShowStatus);
        beeAppie.ConfigChanged += (_, config) => RunOnUiThread(() => ShowConfig(config));
        beeAppie.Suspended += (_, _) => RunOnUiThread(ShowStatus);

        _status = Text(13, Muted);
        _welcome = Text(16, Ink, bold: true);
        _appStatus = Text(14, Color.ParseColor("#5C3D00"));
        _suspension = Text(14, Color.ParseColor("#7A1A14"));

        var list = new LinearLayout(this) { Orientation = Orientation.Vertical };
        list.SetPadding(Dp(16), Dp(16), Dp(16), Dp(24));
        list.AddView(Header());
        // Which app key the sample uses, in case you don't remember; a pasted one can be swapped.
        var key = Text(12, Muted, text: SampleKey.InUse);
        Button? changeKey = null;
        changeKey = Button(SampleKey.Change, SampleKind.Plain, () =>
        {
            SampleKey.Forget();
            key.Text = SampleKey.Forgotten;
            changeKey!.Visibility = ViewStates.Gone;
        });
        changeKey.Visibility = SampleKey.CanChange ? ViewStates.Visible : ViewStates.Gone;
        list.AddView(Card(_welcome, _status, Banner(_appStatus, "#FFF4D6"), Banner(_suspension, "#FDE2E1"), key, changeKey));
        foreach (var group in SampleCatalog.All(this).GroupBy(f => f.Group))
        {
            var heading = Text(13, Muted, bold: true, text: group.Key.ToUpperInvariant());
            heading.SetPadding(Dp(4), Dp(20), 0, Dp(8));
            list.AddView(heading);
            var rows = new LinearLayout(this) { Orientation = Orientation.Vertical, Background = Rounded(Color.White, 12, CardBorder) };
            rows.SetPadding(Dp(1), Dp(1), Dp(1), Dp(1));
            foreach (var feature in group)
            {
                if (rows.ChildCount > 0)
                {
                    var divider = new View(this);
                    divider.SetBackgroundColor(CardBorder);
                    rows.AddView(divider, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, Dp(1)) { LeftMargin = Dp(60) });
                }
                rows.AddView(Row(feature));
            }
            list.AddView(rows);
        }

        _home = new ScrollView(this) { FillViewport = true };
        _home.SetBackgroundColor(Cream);
        _home.AddView(list);
        // Clear of the system bars (Android 15 draws apps edge to edge), with dark icons on the light page.
        _home.SetFitsSystemWindows(true);
        SetContentView(_home);
        Window?.InsetsController?.SetSystemBarsAppearance((int)WindowInsetsControllerAppearance.LightStatusBars,
            (int)WindowInsetsControllerAppearance.LightStatusBars);

        _ = StartAsync(beeAppie);
    }


    // In a single-top activity (as Avalonia's template is), a notification tapped while the app is open arrives here.
    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        BeeAppieMobilePush.OnNewIntent(intent);
    }

    // The back button closes the page before it leaves the app: a callback while a page is open (Android 13 and later, where
    // apps targeting Android 16 no longer get OnBackPressed), OnBackPressed before.
    private BackCallback? _back;

#pragma warning disable CS0672, CA1422
    public override void OnBackPressed()
    {
        if (_page != null)
            CloseFeature();
        else
            base.OnBackPressed();
    }
#pragma warning restore CS0672, CA1422

    private sealed class BackCallback(System.Action back) : Java.Lang.Object, Android.Window.IOnBackInvokedCallback
    {
        public void OnBackInvoked() => back();
    }

    private async Task StartAsync(BeeAppieSdk beeAppie)
    {
        // The screen goes into the trail sent with errors and crashes.
        beeAppie.Screen("Home");
        await beeAppie.EnsureStartedAsync();
        ShowStatus();
        ShowConfig(beeAppie.Config);
        // Built with -p:BeeAppieSelfTest=true (BeeAppieSamples.Shared/Samples.props): every feature, once.
        if (SampleSettings.SelfTest)
        {
            await SampleSelfTest.RunAsync(BeeAppieSdk.Instance, Platform, line =>
            {
                Log.Info("BeeAppieSample", $"[BeeAppieSample] {line}");
                SampleLog.Add(line);
            });
            if (SampleSettings.Crash)
                SampleSelfTest.Crash(BeeAppieSdk.Instance);
        }
    }

    private void ShowStatus()
    {
        _status.Text = SampleFeatures.Status();
        Show(_suspension, SampleFeatures.Suspension(BeeAppieSdk.Instance.Suspension));
        Changed?.Invoke();
    }

    private void ShowConfig(RemoteConfig config)
    {
        // Remote config: values the dashboard changes without a new release.
        _welcome.Text = config.GetString("welcome_message", "Welcome!");
        Show(_appStatus, SampleFeatures.AppStatus(config));
        Changed?.Invoke();
    }

    private static void Show(TextView text, string? message)
    {
        text.Text = message;
        ((View)text.Parent!).Visibility = message != null ? ViewStates.Visible : ViewStates.Gone;
    }

    // A feature's page: a back row with its title, what it does, a card with its buttons, their results, and its code's file.

    private void OpenFeature(SampleFeature feature)
    {
        var results = Text(12, Ink);
        var resultsCard = Card(Text(15, Ink, bold: true, text: "Results"), results);
        resultsCard.Visibility = ViewStates.Gone;
        var detach = new List<System.Action>();

        void Write(string message)
        {
            var line = SampleLog.Add(message);
            if (line.Length == 0)
                return;
            Log.Info("BeeAppieSample", $"[BeeAppieSample] {message}");
            results.Text = string.IsNullOrEmpty(results.Text) ? line : $"{line}\n{results.Text}";
            resultsCard.Visibility = ViewStates.Visible;
        }

        View Follow(TextView text, Func<string> value)
        {
            text.Text = value();
            System.Action update = () => text.Text = value();
            Changed += update;
            detach.Add(() => Changed -= update);
            return text;
        }

        View Item(SampleItem item) => item switch
        {
            SampleAction action => Button(action.Title, action.Kind, async () =>
            {
                Write(await SampleCatalog.RunAsync(action));
                ShowStatus();
            }),
            SampleLiveAction live => Button(live.Title, live.Kind, async () =>
            {
                await live.Run(line => RunOnUiThread(() => Write(line)));
                ShowStatus();
            }),
            // Not through RunAsync: its catch would report the crash as a failed button.
            SampleUnguarded unguarded => Button(unguarded.Title, SampleKind.Danger, unguarded.Run),
            SampleViewItem { View: SampleView.Status } => Follow(Text(13, Ink), SampleFeatures.Status),
            SampleViewItem { View: SampleView.Config } => Follow(Text(13, Ink), () => SampleFeatures.ConfigSummary(BeeAppieSdk.Instance.Config)),
            SampleViewItem { View: SampleView.PlayerName } => PlayerBox(),
            SampleViewItem { View: SampleView.Activity } => ActivityText(detach),
            _ => throw new ArgumentOutOfRangeException(nameof(item), $"{item} needs BeeAppie's screens")
        };

        var back = Text(24, Ink, text: "←");
        back.SetPadding(Dp(12), Dp(8), Dp(16), Dp(8));
        back.Click += (_, _) => CloseFeature();
        var bar = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        bar.SetGravity(GravityFlags.CenterVertical);
        bar.AddView(back);
        bar.AddView(Text(19, Ink, bold: true, text: feature.Title));

        var page = new LinearLayout(this) { Orientation = Orientation.Vertical };
        page.SetPadding(Dp(16), 0, Dp(16), Dp(24));
        page.AddView(Text(13, Muted, text: feature.About));
        page.AddView(Card(feature.Items.Select(Item).ToArray()));
        page.AddView(resultsCard);
        if (feature.File != null)
        {
            var code = Text(12, Muted, text: $"Code: BeeAppieSamples.Shared/{feature.File}");
            code.SetPadding(Dp(4), Dp(16), Dp(4), 0);
            page.AddView(code);
        }

        var scroll = new ScrollView(this) { FillViewport = true };
        scroll.AddView(page);
        var screen = new LinearLayout(this) { Orientation = Orientation.Vertical };
        screen.SetBackgroundColor(Cream);
        screen.SetFitsSystemWindows(true);
        screen.AddView(bar);
        screen.AddView(scroll, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 0, 1));
        screen.ViewDetachedFromWindow += (_, _) => detach.ForEach(d => d());

        _page = screen;
        SetContentView(screen);
        if (OperatingSystem.IsAndroidVersionAtLeast(33) && _back == null)
        {
            _back = new BackCallback(CloseFeature);
            OnBackInvokedDispatcher.RegisterOnBackInvokedCallback(Android.Window.IOnBackInvokedDispatcher.PriorityDefault, _back);
        }
        // The screen goes into the trail sent with errors and crashes.
        BeeAppieSdk.Instance.Screen(feature.Title);
    }

    private void CloseFeature()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(33) && _back != null)
        {
            OnBackInvokedDispatcher.UnregisterOnBackInvokedCallback(_back);
            _back = null;
        }
        _page = null;
        SetContentView(_home);
        BeeAppieSdk.Instance.Screen("Home");
    }

    private EditText PlayerBox()
    {
        var player = new EditText(this) { Hint = "Player name, e.g. alice", Text = _player };
        player.SetSingleLine();
        player.TextChanged += (_, _) => _player = player.Text ?? "";
        return player;
    }

    private TextView ActivityText(List<System.Action> detach)
    {
        var lines = Text(12, Ink);
        lines.Typeface = Typeface.Monospace;
        void Show() => lines.Text = SampleLog.All.Count == 0 ? "Nothing yet: what the feature pages do shows up here." : string.Join("\n", SampleLog.All);
        Show();
        Action<string> added = _ => RunOnUiThread(Show);
        SampleLog.Added += added;
        detach.Add(() => SampleLog.Added -= added);
        return lines;
    }

    // What the shared features need from the sample's UI. No ready-made screens here: the SDK alone.

    public string Platform => "dotnet-android";
    string ISampleUi.Player => string.IsNullOrWhiteSpace(_player) ? "alice" : _player.Trim();
    bool ISampleUi.HasScreens => false;
    bool ISampleUi.HasPush => true;
    Task ISampleUi.OpenAsync(SampleScreen screen) => throw new NotSupportedException();
    Task ISampleUi.OpenConversationAsync(string conversationId) => throw new NotSupportedException();
    Task<bool> ISampleUi.AskConsentAsync() => throw new NotSupportedException();
    Task<SurveyResult> ISampleUi.ShowSurveyCardAsync(string surveyKey) => throw new NotSupportedException();
    Task<bool> ISampleUi.ShowFullscreenPromoAsync() => throw new NotSupportedException();
    Task<bool> ISampleUi.RequestPushPermissionAsync() => BeeAppieMobilePush.RequestPermissionAsync();

    Task<bool> ISampleUi.ConfirmAsync(string title, string message, string confirm)
    {
        var answer = new TaskCompletionSource<bool>();
        new AlertDialog.Builder(this)
            .SetTitle(title)!
            .SetMessage(message)!
            .SetPositiveButton(confirm, (_, _) => answer.TrySetResult(true))!
            .SetNegativeButton("Cancel", (_, _) => answer.TrySetResult(false))!
            .SetOnCancelListener(new CancelListener(() => answer.TrySetResult(false)))!
            .Show();
        return answer.Task;
    }

    private sealed class CancelListener(System.Action cancelled) : Java.Lang.Object, IDialogInterfaceOnCancelListener
    {
        public void OnCancel(IDialogInterface? dialog) => cancelled();
    }

    // The layout: a header, cards, rows and buttons in BeeAppie's colors.

    private View Header()
    {
        var logo = new ImageView(this);
        logo.SetImageResource(Resource.Drawable.beeappie_icon_foreground);
        var titles = new LinearLayout(this) { Orientation = Orientation.Vertical };
        titles.AddView(Text(22, Ink, bold: true, text: "BeeAppie"));
        titles.AddView(Text(13, Muted, text: ".NET for Android sample"));
        var header = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        header.SetGravity(GravityFlags.CenterVertical);
        header.AddView(logo, new LinearLayout.LayoutParams(Dp(64), Dp(64)));
        header.AddView(titles);
        return header;
    }

    private View Row(SampleFeature feature)
    {
        var icon = Text(18, Ink, text: feature.Icon);
        icon.Gravity = GravityFlags.Center;
        icon.Background = Rounded(Sand, 8);
        var texts = new LinearLayout(this) { Orientation = Orientation.Vertical };
        texts.AddView(Text(15, Ink, bold: true, text: feature.Title));
        texts.AddView(Text(12, Muted, text: feature.Line));
        var row = new LinearLayout(this) { Orientation = Orientation.Horizontal, Clickable = true };
        row.SetGravity(GravityFlags.CenterVertical);
        row.SetPadding(Dp(12), Dp(10), Dp(12), Dp(10));
        row.AddView(icon, new LinearLayout.LayoutParams(Dp(36), Dp(36)) { RightMargin = Dp(12) });
        row.AddView(texts, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));
        row.AddView(Text(22, Muted, text: "›"));
        row.Click += (_, _) => OpenFeature(feature);
        return row;
    }

    private LinearLayout Card(params View[] content)
    {
        var card = new LinearLayout(this) { Orientation = Orientation.Vertical };
        card.SetPadding(Dp(16), Dp(8), Dp(16), Dp(16));
        card.Background = Rounded(Color.White, 12, CardBorder);
        foreach (var view in content)
            card.AddView(view, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent) { TopMargin = Dp(8) });
        card.LayoutParameters = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent) { TopMargin = Dp(16) };
        return card;
    }

    private View Banner(TextView text, string color)
    {
        var banner = new FrameLayout(this) { Visibility = ViewStates.Gone, Background = Rounded(Color.ParseColor(color), 8) };
        banner.SetPadding(Dp(12), Dp(12), Dp(12), Dp(12));
        banner.AddView(text);
        return banner;
    }

    // Not all caps: on Android 16 an all-caps button can crash when drawn again after a call (platform bug, any app).
    /// <summary>Shown at the first launch without an app key: the developer pastes their app's test key, kept on the device.</summary>
    private View KeyView()
    {
        var key = new EditText(this) { Hint = SampleKey.Placeholder };
        key.SetSingleLine(true);
        var status = Text(14, Danger);
        var layout = new LinearLayout(this) { Orientation = Orientation.Vertical };
        layout.SetPadding(Dp(24), Dp(48), Dp(24), Dp(24));
        layout.SetBackgroundColor(Cream);
        foreach (var view in new View[]
                 {
                     Text(22, Ink, bold: true, text: SampleKey.Title), Text(14, Muted, text: SampleKey.Message), key,
                     // Started again with the key: OnCreate then starts BeeAppie and shows the sample.
                     Button("Connect", SampleKind.Primary, () =>
                     {
                         if (SampleKey.Save(key.Text) is { } problem)
                             status.Text = problem;
                         else
                             Recreate();
                     }),
                     status
                 })
        {
            var parameters = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent) { BottomMargin = Dp(16) };
            layout.AddView(view, parameters);
        }
        var scroll = new ScrollView(this) { FillViewport = true };
        scroll.AddView(layout);
        return scroll;
    }

    private Button Button(string text, SampleKind kind, System.Action onClick)
    {
        var (background, foreground) = kind switch
        {
            SampleKind.Primary => (Honey, Ink),
            SampleKind.Danger => (DangerLight, Danger),
            _ => (Sand, Ink)
        };
        var button = new Button(this) { Text = text, Background = Rounded(background, 8), StateListAnimator = null };
        button.SetAllCaps(false);
        button.SetTextColor(foreground);
        button.SetPadding(Dp(12), Dp(10), Dp(12), Dp(10));
        button.Click += (_, _) => onClick();
        return button;
    }

    private TextView Text(float size, Color color, bool bold = false, string? text = null)
    {
        var view = new TextView(this) { Text = text, TextSize = size };
        view.SetTextColor(color);
        if (bold)
            view.SetTypeface(view.Typeface, TypefaceStyle.Bold);
        return view;
    }

    private GradientDrawable Rounded(Color color, int radius, Color? border = null)
    {
        var drawable = new GradientDrawable();
        drawable.SetColor(color);
        drawable.SetCornerRadius(Dp(radius));
        if (border is { } stroke)
            drawable.SetStroke(Dp(1), stroke);
        return drawable;
    }

    private int Dp(float value) => (int)TypedValue.ApplyDimension(ComplexUnitType.Dip, value, Resources!.DisplayMetrics);
}
