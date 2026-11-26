#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BeeAppie.Unity;
using BeeAppie.Unity.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BeeAppieSample
{
    /// <summary>
    /// The home page: who the player is, then every feature by group (SampleCatalog.cs). A feature opens its page, with its
    /// buttons, their results and the file its code is in (Features/). The same groups, pages and look as the other platforms'
    /// samples. The screen is built in code, so the scene only holds this object. Press Play and paste your app's test key (or
    /// set it on <see cref="settings"/>); the data appears in the dashboard under your app's Test environment.
    /// </summary>
    public class SampleApp : MonoBehaviour, ISampleUi
    {
        private static readonly Color Honey = Hex(0xF5B301), Ink = Hex(0x1F1B16), Muted = Hex(0x6E6758), Cream = Hex(0xFAF8F3),
            Sand = Hex(0xF3EFE6), CardBorder = Hex(0xECE6D9), Danger = Hex(0xB42318), DangerLight = Hex(0xFDE2E1),
            NoticeBack = Hex(0xFFF4D6), NoticeText = Hex(0x5C3D00);

        private const float MaxWidth = 640;

        /// <summary>BeeAppie's own screens over the game (survey card, fullscreen promo, promo report): they handle back themselves.</summary>
        private static readonly string[] BeeAppieOverlays = { "BeeAppie survey", "BeeAppie promo", "BeeAppie report" };

        [SerializeField] private SampleSettings settings = new SampleSettings();

        private Font _font = null!;
        private Sprite _rounded = null!, _outlined = null!;
        private RectTransform _canvas = null!, _home = null!;
        private Text _status = null!, _welcome = null!, _notice = null!, _suspension = null!;
        private IReadOnlyList<SampleFeature> _features = Array.Empty<SampleFeature>();
        private readonly List<(RectTransform Viewport, VerticalLayoutGroup Content)> _columns = new List<(RectTransform, VerticalLayoutGroup)>();
        private volatile bool _statusDirty;

        // The open feature page, what it shows, and what to undo when it closes.
        private RectTransform? _page;
        private Text? _results;
        private RectTransform? _resultsCard;
        private readonly List<Action> _pageUpdates = new List<Action>();
        private Action<string>? _pageLogListener;
        private Action? _closeConfirm;

        /// <summary>The test player's name, as typed on the Account page.</summary>
        private string _playerName = "alice";

        private void Awake()
        {
            settings.WithCommandLine(Environment.GetCommandLineArgs());
            // Your app's test key: set on this object or on the command line, or pasted when the sample first opens (KeyScreen).
            if (settings.AppKey is { } appKey)
                StartBeeAppie(appKey);
        }

        /// <summary>Once, as early as possible: BeeAppie restores this device's player in the background.</summary>
        private void StartBeeAppie(string appKey)
        {
            SampleKey.Remember(appKey, settings);
            BeeAppieSdk.Start(appKey, o =>
            {
                // Null in the public samples: the SDK's own API, production.
                if (settings.ApiUrl is { } api)
                    o.BaseUrl = api;
                o.Log = true;
            });
            BeeAppieSdk.UserChanged += _ => _statusDirty = true;
            BeeAppieSdk.Suspended += _ => _statusDirty = true;
            // New values arrive at start, when the player changes and when the game comes back from the background.
            BeeAppieSdk.ConfigChanged += _ => _statusDirty = true;
        }

        private void Start()
        {
            if (settings.AppKey == null)
                BuildKeyScreen();
            else
                ShowSample();
        }

        /// <summary>Shown at the first launch without an app key: the developer pastes their app's test key, kept on the device.</summary>
        private void BuildKeyScreen()
        {
            BuildCanvas();
            var screen = FullPage(_canvas, "Key");
            var content = Scroll(screen, 48);
            Label(content, SampleKey.Title, 22, Ink, bold: true);
            Label(content, SampleKey.Message, 14, Muted);
            var key = Input(content, "", SampleKey.Placeholder);
            Text? problem = null;
            Button(content, "Connect", SampleKind.Primary, () =>
            {
                if (SampleKey.Save(key.text) is { } found)
                {
                    problem!.text = found;
                    return;
                }
                Destroy(_canvas.gameObject);
                _columns.Clear();
                StartBeeAppie(SampleKey.Saved!);
                ShowSample();
            });
            problem = Label(content, "", 14, Danger);
        }

        private async void ShowSample()
        {
            _features = SampleCatalog.All(this);
            BuildScreen();
            // Scenes are recorded on their own; screens inside a scene go into the trail sent with errors this way.
            BeeAppieSdk.Screen("Home");
            SampleLog.Add(await BeeAppieSdk.EnsureStartedAsync() ? "BeeAppie started" : "BeeAppie could not start yet (offline, or a wrong app key?)");
            ShowStatus();
            if (settings.selfTest)
                await RunSelfTestAtLaunchAsync();
            else if (settings.feature != null || settings.screenshot != null)
                await OpenAtLaunchAsync();
        }

        private void Update()
        {
            if (_statusDirty)
            {
                _statusDirty = false;
                ShowStatus();
            }
            // Android's back button (Escape on desktop) closes a question or the page; BeeAppie's screens over the game close themselves.
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape) && !BeeAppieOverlays.Any(name => GameObject.Find(name) != null) && !Back() &&
                Application.platform == RuntimePlatform.Android)
                Application.Quit();
            // A centred column on wide screens, the full width on phones.
            _columns.RemoveAll(c => c.Content == null);
            foreach (var (viewport, content) in _columns)
            {
                var side = (int)Mathf.Max(16, (viewport.rect.width - MaxWidth) / 2);
                if (content.padding.left != side)
                {
                    content.padding = new RectOffset(side, side, content.padding.top, content.padding.bottom);
                    LayoutRebuilder.MarkLayoutForRebuild((RectTransform)content.transform);
                }
            }
        }

        // ---- The home page ----

        /// <summary>The canvas everything is drawn on, with the font and shapes the building blocks use.</summary>
        private void BuildCanvas()
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _rounded = RoundedSprite(10, Color.white, null);
            _outlined = RoundedSprite(12, Color.white, CardBorder);
            if (FindAnyObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(480, 900);
            scaler.matchWidthOrHeight = 1;
            _canvas = (RectTransform)canvas.transform;

        }

        private void BuildScreen()
        {
            BuildCanvas();
            _home = FullPage(_canvas, "Home");
            var content = Scroll(_home, 16);
            Header(content);
            StatusCard(content);
            foreach (var group in _features.GroupBy(f => f.Group))
            {
                var heading = Label(content, group.Key.ToUpperInvariant(), 13, Muted, bold: true);
                heading.gameObject.AddComponent<LayoutElement>().minHeight = 28;
                heading.alignment = TextAnchor.LowerLeft;
                var rows = Card(content, group.Key, 0, 0);
                var first = true;
                foreach (var feature in group)
                {
                    if (!first)
                        Separator(rows);
                    first = false;
                    Row(rows, feature);
                }
            }

            // A banner at the bottom, as where an ad banner would go. It takes no space while there is nothing to show.
            Child(_home, "PromoBanner").gameObject.AddComponent<PromoBannerView>();
        }

        private void Header(RectTransform parent)
        {
            var row = Child(parent, "Header");
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            (layout.spacing, layout.childAlignment, layout.childControlWidth, layout.childControlHeight, layout.childForceExpandWidth) =
                (12, TextAnchor.MiddleLeft, true, true, false);
            layout.padding = new RectOffset(4, 0, 8, 0);
            var icon = Child(row, "Logo");
            var texture = Resources.Load<Texture2D>("BeeAppieIcon");
            icon.gameObject.AddComponent<Image>().sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            var size = icon.gameObject.AddComponent<LayoutElement>();
            (size.preferredWidth, size.preferredHeight) = (56, 56);
            var titles = Child(row, "Titles");
            var column = titles.gameObject.AddComponent<VerticalLayoutGroup>();
            (column.childControlWidth, column.childControlHeight, column.childForceExpandHeight) = (true, true, false);
            Label(titles, "BeeAppie", 22, Ink, bold: true);
            Label(titles, "Unity sample", 13, Muted);
        }

        private void StatusCard(RectTransform parent)
        {
            var card = Card(parent, "Status");
            // Remote config: values the dashboard changes without a new release.
            _welcome = Label(card, "", 16, Ink, bold: true);
            _status = Label(card, "Connecting…", 13, Muted);
            // The app's status, set in the dashboard (App status).
            _notice = Banner(card, NoticeBack, NoticeText);
            // Suspended from the dashboard (Users): nothing works for the player until it ends, so the game says why.
            _suspension = Banner(card, DangerLight, Hex(0x7A1A14));
            // Which app key the sample uses, in case you don't remember; a pasted one can be swapped.
            var key = Label(card, SampleKey.InUse ?? "", 12, Muted);
            if (SampleKey.CanChange)
            {
                GameObject? change = null;
                change = Button(card, SampleKey.Change, SampleKind.Plain, () =>
                {
                    SampleKey.Forget();
                    key.text = SampleKey.Forgotten;
                    change!.SetActive(false);
                }).transform.parent.gameObject;
            }
        }

        /// <summary>A feature on the home page: its initial, title and line; it opens the feature's page.</summary>
        private void Row(RectTransform parent, SampleFeature feature)
        {
            var row = Child(parent, feature.Title);
            row.gameObject.AddComponent<Image>().color = new Color(1, 1, 1, 0);
            row.gameObject.AddComponent<UnityEngine.UI.Button>().onClick.AddListener(() => Open(feature));
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            (layout.spacing, layout.childAlignment, layout.childControlWidth, layout.childControlHeight, layout.childForceExpandWidth) =
                (12, TextAnchor.MiddleLeft, true, true, false);
            layout.padding = new RectOffset(12, 12, 10, 10);

            // The legacy font has no emoji, so the other samples' icons are the title's initial here.
            var icon = Child(row, "Icon");
            var iconImage = icon.gameObject.AddComponent<Image>();
            (iconImage.sprite, iconImage.type, iconImage.color) = (_rounded, Image.Type.Sliced, Sand);
            var iconSize = icon.gameObject.AddComponent<LayoutElement>();
            (iconSize.preferredWidth, iconSize.preferredHeight) = (36, 36);
            var initial = Label(icon, feature.Title.Substring(0, 1), 17, Ink, bold: true);
            Stretch(initial.rectTransform);
            initial.alignment = TextAnchor.MiddleCenter;

            var titles = Child(row, "Titles");
            titles.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
            var column = titles.gameObject.AddComponent<VerticalLayoutGroup>();
            (column.childControlWidth, column.childControlHeight, column.childForceExpandHeight, column.childForceExpandWidth) = (true, true, false, true);
            Label(titles, feature.Title, 15, Ink, bold: true);
            Label(titles, feature.Line, 12, Muted);

            Label(row, "›", 24, Muted).alignment = TextAnchor.MiddleCenter;
        }

        private void Separator(RectTransform parent)
        {
            var holder = Child(parent, "Separator");
            var layout = holder.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(60, 0, 0, 0);
            (layout.childControlWidth, layout.childControlHeight, layout.childForceExpandWidth) = (true, true, true);
            var line = Child(holder, "Line");
            line.gameObject.AddComponent<Image>().color = CardBorder;
            var size = line.gameObject.AddComponent<LayoutElement>();
            (size.minHeight, size.preferredHeight) = (1, 1);
        }

        private void ShowStatus()
        {
            var config = BeeAppieSdk.Config;
            _welcome.text = config.GetString("welcome_message", "Welcome!") ?? "";
            _status.text = SampleFeatures.Status();
            SetBanner(_notice, SampleFeatures.AppStatus(config));
            SetBanner(_suspension, SampleFeatures.Suspension());
            foreach (var update in _pageUpdates.ToArray())
                update();
        }

        // ---- A feature's page ----

        /// <summary>A back row with the feature's title, what it does, a card with its buttons, their results, and its code's file.</summary>
        private RectTransform Open(SampleFeature feature)
        {
            Close();
            _page = FullPage(_canvas, feature.Title);
            _home.gameObject.SetActive(false);

            var bar = Child(_page, "Bar");
            var barLayout = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            (barLayout.spacing, barLayout.childAlignment, barLayout.childControlWidth, barLayout.childControlHeight, barLayout.childForceExpandWidth) =
                (4, TextAnchor.MiddleLeft, true, true, false);
            barLayout.padding = new RectOffset(4, 16, 8, 0);
            var barSize = bar.gameObject.AddComponent<LayoutElement>();
            (barSize.minHeight, barSize.preferredHeight, barSize.flexibleHeight) = (56, 56, 0);
            var back = Button(bar, "‹", new Color(1, 1, 1, 0), Ink, () => Back());
            back.fontSize = 32;
            back.transform.parent.GetComponent<LayoutElement>().preferredWidth = 44;
            var title = Label(bar, feature.Title, 19, Ink, bold: true);
            title.alignment = TextAnchor.MiddleLeft;
            title.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            var content = Scroll(_page, 8);
            Label(content, feature.About, 13, Muted);
            var card = Card(content, "Items");
            var page = _page;
            foreach (var item in feature.Items)
                Item(card, item, message => Log(page, message));

            _resultsCard = Card(content, "Results");
            Label(_resultsCard, "Results", 15, Ink, bold: true);
            _results = Label(_resultsCard, "", 12, Ink);
            _resultsCard.gameObject.SetActive(false);

            if (feature.File != null)
                Label(content, $"Code: Assets/BeeAppieSample/{feature.File}", 12, Muted);

            // The screen goes into the trail sent with errors.
            BeeAppieSdk.Screen(feature.Title);
            return _page;
        }

        /// <summary>Closes an open question, else the page. False when there was nothing to close (the home page).</summary>
        private bool Back()
        {
            if (_closeConfirm is { } close)
            {
                close();
                return true;
            }
            if (_page == null)
                return false;
            Close();
            _home.gameObject.SetActive(true);
            BeeAppieSdk.Screen("Home");
            return true;
        }

        private void Close()
        {
            if (_page == null)
                return;
            _pageUpdates.Clear();
            if (_pageLogListener != null)
                SampleLog.Added -= _pageLogListener;
            _pageLogListener = null;
            Destroy(_page.gameObject);
            (_page, _results, _resultsCard) = (null, null, null);
        }

        /// <summary>A result on <paramref name="page"/>, if still open (newest first), and in the session's log.</summary>
        private void Log(RectTransform? page, string message)
        {
            var line = SampleLog.Add(message);
            if (line.Length == 0 || page != _page || _results == null || _resultsCard == null)
                return;
            _results.text = string.IsNullOrEmpty(_results.text) ? line : $"{line}\n{_results.text}";
            _resultsCard.gameObject.SetActive(true);
        }

        private void Item(RectTransform card, SampleItem item, Action<string> log)
        {
            switch (item)
            {
                case SampleAction action:
                    Button(card, action.Title, action.Kind, async () =>
                    {
                        log(await SampleCatalog.RunAsync(action));
                        ShowStatus();
                    });
                    break;
                case SampleLiveAction live:
                    Button(card, live.Title, live.Kind, async () =>
                    {
                        await live.Run(log);
                        ShowStatus();
                    });
                    break;
                // Not through RunAsync: its catch would report the exception as a failed button.
                case SampleUnguarded unguarded:
                    Button(card, unguarded.Title, SampleKind.Danger, unguarded.Run);
                    break;
                case SampleViewItem view:
                    View(card, view.View, log);
                    break;
            }
        }

        private void View(RectTransform card, SampleView view, Action<string> log)
        {
            switch (view)
            {
                case SampleView.Status:
                    var status = Label(card, SampleFeatures.Status(), 13, Ink);
                    _pageUpdates.Add(() => status.text = SampleFeatures.Status());
                    break;
                case SampleView.PlayerName:
                    var player = Input(card, _playerName, "Player name, e.g. alice");
                    player.onValueChanged.AddListener(text => _playerName = text);
                    break;
                case SampleView.Config:
                    var config = Label(card, SampleFeatures.ConfigSummary(BeeAppieSdk.Config), 13, Ink);
                    _pageUpdates.Add(() => config.text = SampleFeatures.ConfigSummary(BeeAppieSdk.Config));
                    break;
                case SampleView.PromoCard:
                    // Promos of the company's other apps: the card takes no space when there is nothing to show.
                    var holder = Child(card, "PromoCardHolder");
                    var holderLayout = holder.gameObject.AddComponent<HorizontalLayoutGroup>();
                    (holderLayout.childAlignment, holderLayout.childControlWidth, holderLayout.childControlHeight, holderLayout.childForceExpandWidth) =
                        (TextAnchor.MiddleCenter, true, true, false);
                    var promo = Child(holder, "PromoCard").gameObject.AddComponent<PromoCardView>();
                    promo.NoPromo += () => log("No promo to show (no other app with an approved promo?)");
                    break;
                case SampleView.Activity:
                    var lines = Label(card, "", 12, Ink);
                    void Show() => lines.text = SampleLog.All.Count == 0
                        ? "Nothing yet: what the feature pages do shows up here."
                        : string.Join("\n", SampleLog.All.Take(100));
                    Show();
                    _pageLogListener = _ => Show();
                    SampleLog.Added += _pageLogListener;
                    break;
            }
        }

        // ---- What only the sample's UI can do ----

        string ISampleUi.Player => string.IsNullOrWhiteSpace(_playerName) ? "alice" : _playerName.Trim();

        string? ISampleUi.SignInSecret => settings.SignInSecret;

        /// <summary>The game as it looks now, as a JPEG, to attach to a support message.</summary>
        public Task<byte[]?> ScreenshotAsync()
        {
            var done = new TaskCompletionSource<byte[]?>();
            StartCoroutine(Capture());
            return done.Task;

            IEnumerator Capture()
            {
                yield return new WaitForEndOfFrame();
                var texture = ScreenCapture.CaptureScreenshotAsTexture();
                try
                {
                    done.TrySetResult(texture.EncodeToJPG(80));
                }
                finally
                {
                    Destroy(texture);
                }
            }
        }

        /// <summary>A card over the page with the question and two buttons, as a real game must ask before deleting.</summary>
        public Task<bool> ConfirmAsync(string title, string message, string confirm)
        {
            var answer = new TaskCompletionSource<bool>();
            var overlay = Child(_canvas, "Confirm");
            Stretch(overlay);
            overlay.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.4f);
            var layout = overlay.gameObject.AddComponent<VerticalLayoutGroup>();
            (layout.childAlignment, layout.childControlWidth, layout.childControlHeight, layout.childForceExpandWidth, layout.childForceExpandHeight) =
                (TextAnchor.MiddleCenter, true, true, false, false);
            layout.padding = new RectOffset(24, 24, 24, 24);
            var card = Card(overlay, "Question");
            card.gameObject.AddComponent<LayoutElement>().preferredWidth = Mathf.Min(400, _canvas.rect.width - 48);
            Label(card, title, 17, Ink, bold: true);
            Label(card, message, 14, Ink);
            void Answer(bool yes)
            {
                Destroy(overlay.gameObject);
                _closeConfirm = null;
                answer.TrySetResult(yes);
            }
            _closeConfirm = () => Answer(false);
            Button(card, confirm, SampleKind.Danger, () => Answer(true));
            Button(card, "Cancel", SampleKind.Plain, () => Answer(false));
            return answer.Task;
        }

        /// <summary>-selfTest: the Self test page, running, then (if asked) a screenshot of it and quitting.</summary>
        private async Task RunSelfTestAtLaunchAsync()
        {
            var page = Open(_features.First(f => f.Items.OfType<SampleLiveAction>().Any()));
            await SampleFeatures.SelfTestAsync(settings.SignInSecret, message => Log(page, message));
            ShowStatus();
            if (settings.screenshot != null)
            {
                await Task.Delay(500);
                ScreenCapture.CaptureScreenshot(settings.screenshot);
                await Task.Delay(1000);
            }
            if (settings.quitAfterSelfTest)
            {
                await BeeAppieSdk.FlushAsync();
                Application.Quit();
            }
        }

        /// <summary>-feature: that page (by title, e.g. "Privacy"); -screenshot: then a screenshot of it (or of the home page), and quitting.</summary>
        private async Task OpenAtLaunchAsync()
        {
            if (settings.feature is { } name)
            {
                var feature = _features.FirstOrDefault(f => f.Title.StartsWith(name, StringComparison.OrdinalIgnoreCase));
                if (feature != null)
                    Open(feature);
                else
                    SampleLog.Add($"No page called \"{name}\"");
            }
            if (settings.screenshot == null)
                return;
            await Task.Delay(2000);
            ScreenCapture.CaptureScreenshot(settings.screenshot);
            await Task.Delay(1000);
            Application.Quit();
        }

        // ---- Building blocks ----

        /// <summary>A full-screen cream column: the home page, or a feature's page over it.</summary>
        private RectTransform FullPage(RectTransform parent, string name)
        {
            var screen = Child(parent, name);
            Stretch(screen);
            screen.gameObject.AddComponent<Image>().color = Cream;
            var layout = screen.gameObject.AddComponent<VerticalLayoutGroup>();
            (layout.childControlWidth, layout.childControlHeight, layout.childForceExpandWidth, layout.childForceExpandHeight) = (true, true, true, false);
            return screen;
        }

        /// <summary>A vertical scroll filling the rest of <paramref name="parent"/>: a centred column on wide screens.</summary>
        private RectTransform Scroll(RectTransform parent, int top)
        {
            var scroll = Child(parent, "Scroll");
            scroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;
            var scrollRect = scroll.gameObject.AddComponent<ScrollRect>();
            var viewport = Child(scroll, "Viewport");
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = Child(viewport, "Content");
            (content.anchorMin, content.anchorMax, content.pivot) = (new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1));
            content.sizeDelta = Vector2.zero;
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(16, 16, top, 24);
            layout.spacing = 12;
            (layout.childControlWidth, layout.childControlHeight, layout.childForceExpandWidth, layout.childForceExpandHeight) = (true, true, true, false);
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            (scrollRect.viewport, scrollRect.content, scrollRect.horizontal, scrollRect.movementType, scrollRect.scrollSensitivity) =
                (viewport, content, false, ScrollRect.MovementType.Clamped, 40);
            _columns.Add((viewport, layout));
            return content;
        }

        private RectTransform Card(RectTransform parent, string name, int padding = 16, int spacing = 8)
        {
            var card = Child(parent, name);
            var image = card.gameObject.AddComponent<Image>();
            (image.sprite, image.type) = (_outlined, Image.Type.Sliced);
            var layout = card.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(padding, padding, padding, padding);
            layout.spacing = spacing;
            (layout.childControlWidth, layout.childControlHeight, layout.childForceExpandWidth, layout.childForceExpandHeight) = (true, true, true, false);
            return card;
        }

        private Text Label(RectTransform parent, string text, int size, Color color, bool bold = false)
        {
            var label = Child(parent, "Text").gameObject.AddComponent<Text>();
            (label.font, label.text, label.fontSize, label.color, label.fontStyle) = (_font, text, size, color, bold ? FontStyle.Bold : FontStyle.Normal);
            (label.horizontalOverflow, label.verticalOverflow, label.lineSpacing) = (HorizontalWrapMode.Wrap, VerticalWrapMode.Overflow, 1.1f);
            return label;
        }

        private Text Banner(RectTransform parent, Color background, Color color)
        {
            var banner = Child(parent, "Banner");
            var image = banner.gameObject.AddComponent<Image>();
            (image.sprite, image.type, image.color) = (_rounded, Image.Type.Sliced, background);
            var layout = banner.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(12, 12, 12, 12);
            (layout.childControlWidth, layout.childControlHeight, layout.childForceExpandWidth) = (true, true, true);
            var text = Label(banner, "", 14, color);
            banner.gameObject.SetActive(false);
            return text;
        }

        private static void SetBanner(Text banner, string? text)
        {
            banner.text = text ?? "";
            banner.transform.parent.gameObject.SetActive(text != null);
        }

        private InputField Input(RectTransform parent, string value, string placeholder)
        {
            var box = Child(parent, "Input");
            var image = box.gameObject.AddComponent<Image>();
            (image.sprite, image.type) = (_outlined, Image.Type.Sliced);
            box.gameObject.AddComponent<LayoutElement>().minHeight = 44;
            var field = box.gameObject.AddComponent<InputField>();
            var text = Label(box, "", 15, Ink);
            Inset(text.rectTransform);
            (text.horizontalOverflow, text.alignment, text.supportRichText) = (HorizontalWrapMode.Overflow, TextAnchor.MiddleLeft, false);
            var hint = Label(box, placeholder, 15, Muted);
            Inset(hint.rectTransform);
            (hint.alignment, hint.fontStyle) = (TextAnchor.MiddleLeft, FontStyle.Italic);
            (field.textComponent, field.placeholder, field.text) = (text, hint, value);
            return field;
        }

        private Text Button(RectTransform parent, string label, SampleKind kind, Action onClick) => kind switch
        {
            SampleKind.Primary => Button(parent, label, Honey, Ink, onClick),
            SampleKind.Danger => Button(parent, label, DangerLight, Danger, onClick),
            _ => Button(parent, label, Sand, Ink, onClick)
        };

        private Text Button(RectTransform parent, string label, Color background, Color color, Action onClick)
        {
            var box = Child(parent, "Button");
            var image = box.gameObject.AddComponent<Image>();
            (image.sprite, image.type, image.color) = (_rounded, Image.Type.Sliced, background);
            box.gameObject.AddComponent<LayoutElement>().minHeight = 44;
            var button = box.gameObject.AddComponent<UnityEngine.UI.Button>();
            var colors = button.colors;
            (colors.highlightedColor, colors.pressedColor, colors.selectedColor) = (new Color(0.95f, 0.95f, 0.95f), new Color(0.85f, 0.85f, 0.85f), Color.white);
            button.colors = colors;
            button.onClick.AddListener(() => onClick());
            var text = Label(box, label, 15, color);
            Inset(text.rectTransform);
            text.alignment = TextAnchor.MiddleCenter;
            return text;
        }

        private static RectTransform Child(Transform parent, string name)
        {
            var child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            return (RectTransform)child.transform;
        }

        private static void Stretch(RectTransform rect)
        {
            (rect.anchorMin, rect.anchorMax, rect.offsetMin, rect.offsetMax) = (Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        private static void Inset(RectTransform rect)
        {
            (rect.anchorMin, rect.anchorMax, rect.offsetMin, rect.offsetMax) = (Vector2.zero, Vector2.one, new Vector2(12, 6), new Vector2(-12, -6));
        }

        /// <summary>A white rounded rectangle to 9-slice and tint, with an optional 1-unit border baked in.</summary>
        private static Sprite RoundedSprite(int radius, Color fill, Color? border)
        {
            var size = radius * 2 + 2;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                // Distance outside the rounded corner's circle, for anti-aliased edges.
                var dx = Mathf.Max(0, Mathf.Abs(x + 0.5f - size / 2f) - (size / 2f - radius));
                var dy = Mathf.Max(0, Mathf.Abs(y + 0.5f - size / 2f) - (size / 2f - radius));
                var distance = Mathf.Sqrt(dx * dx + dy * dy) - radius;
                var alpha = Mathf.Clamp01(0.5f - distance);
                var color = border is { } b && distance > -1.5f ? b : fill;
                texture.SetPixel(x, y, new Color(color.r, color.g, color.b, color.a * alpha));
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect,
                new Vector4(radius, radius, radius, radius));
        }

        private static Color Hex(int rgb) => new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f);
    }
}
