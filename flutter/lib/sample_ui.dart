// Not part of BeeAppie: the sample's look and frame, shared by the home page and the feature pages (features/).
import 'package:beeappie_flutter/beeappie_flutter.dart';
import 'package:flutter/material.dart';

// BeeAppie's colors, as on the website.
const honey = Color(0xFFF5B301);
const ink = Color(0xFF1F1B16);
const muted = Color(0xFF6E6758);
const cream = Color(0xFFFAF8F3);
const sand = Color(0xFFF3EFE6);
const cardBorder = Color(0xFFECE6D9);
const danger = Color(0xFFB42318);
const dangerLight = Color(0xFFFDE2E1);

/// Every result of the session, newest first, for the Activity page.
final lines = ValueNotifier<List<String>>([]);

/// What the sample did, on screen and in the console (`[BeeAppieSample]`, to check runs from the command line).
String log(String message) {
  if (message.isEmpty) return '';
  debugPrint('[BeeAppieSample] $message');
  final now = DateTime.now();
  String two(int value) => value.toString().padLeft(2, '0');
  final line = '${two(now.hour)}:${two(now.minute)}:${two(now.second)} $message';
  lines.value = [line, ...lines.value];
  return line;
}

/// Who the user is, and the remote config: the home page's status card and a few pages show them.
final status = ValueNotifier('Connecting…');
final config = ValueNotifier<RemoteConfig?>(null);

Future<void> refreshStatus() async {
  // No user until one is needed (consent, sign-in, chat…): not a connection problem by itself.
  final user = await BeeAppie.currentUser();
  final consent = await BeeAppie.consent();
  String onOff(bool value) => value ? 'on' : 'off';
  status.value = user == null
      ? 'No user yet: allow analytics, sign in or open a screen'
      : '${user.username} · ${user.isAnonymous ? 'anonymous' : 'signed in as ${user.identities.map((i) => i.subject).join(', ')}'}\n'
          'Analytics ${onOff(consent.eventPermission)} · Sessions ${onOff(consent.sessionPermission)} · '
          'Crash reports ${onOff(consent.issuesPermission)}';
}

enum Kind { primary, plain, danger }

/// A button: what it says, what it does (its result shows under the buttons), and how it looks.
typedef SampleAction = (String, Future<String> Function(), Kind);

/// Opens one of BeeAppie's ready-made screens.
SampleAction screen(String label, BeeAppieScreen screen, [Kind kind = Kind.plain]) => (label, () async {
      await BeeAppie.openScreen(screen);
      return '';
    }, kind);

/// A feature of the home page, with its page.
class Feature {
  const Feature(this.group, this.icon, this.title, this.line, this.about, this.file, this.content);
  final String group;
  final String icon;
  final String title;

  /// The line under the title on the home page.
  final String line;

  /// What the feature does, at the top of its page.
  final String about;

  /// The page's file, under example/lib/ (none for Activity).
  final String? file;

  /// What the page's card holds.
  final List<Widget> Function(FeatureContext) content;
}

/// What a feature page's widgets use: run an action and show its result under the buttons (and in Activity).
class FeatureContext {
  FeatureContext(this.context, this._add);
  final BuildContext context;
  final void Function(String) _add;

  void log(String message) => _add(message);

  Future<void> run(SampleAction action) async {
    try {
      log(await action.$2());
    } catch (error) {
      log('${action.$1} failed: $error');
    }
    await refreshStatus();
  }

  Widget button(SampleAction action) => SampleButton(action.$1, action.$3, () => run(action));
}

/// A feature's page: what it does, a card with its buttons, their results, and its code's file.
class FeaturePage extends StatefulWidget {
  const FeaturePage(this.feature, {super.key});
  final Feature feature;

  @override
  State<FeaturePage> createState() => _FeaturePageState();
}

class _FeaturePageState extends State<FeaturePage> {
  final _results = <String>[];

  @override
  void initState() {
    super.initState();
    // The screen goes into the trail sent with errors and crashes.
    BeeAppie.screen(widget.feature.title);
  }

  void _add(String message) {
    final line = log(message);
    if (line.isNotEmpty && mounted) setState(() => _results.insert(0, line));
  }

  @override
  Widget build(BuildContext context) {
    final feature = widget.feature;
    return Scaffold(
      appBar: AppBar(
        title: Text(feature.title, style: const TextStyle(fontSize: 18, fontWeight: FontWeight.w600, color: ink)),
        backgroundColor: cream,
        surfaceTintColor: cream,
        foregroundColor: ink,
      ),
      body: ListView(
        padding: const EdgeInsets.fromLTRB(16, 4, 16, 24),
        children: [
          Text(feature.about, style: const TextStyle(fontSize: 13, color: muted)),
          const SizedBox(height: 16),
          SampleCard(feature.content(FeatureContext(context, _add))),
          if (_results.isNotEmpty)
            SampleCard([
              const Text('Results', style: TextStyle(fontSize: 15, fontWeight: FontWeight.w600, color: ink)),
              Text(_results.join('\n'), style: const TextStyle(fontSize: 12, color: ink)),
            ]),
          if (feature.file != null)
            Padding(
              padding: const EdgeInsets.symmetric(horizontal: 4),
              child: Text('Code: example/lib/${feature.file}', style: const TextStyle(fontSize: 12, color: muted)),
            ),
        ],
      ),
    );
  }
}

class SampleCard extends StatelessWidget {
  const SampleCard(this.children, {super.key, this.padding = const EdgeInsets.all(16), this.spacing = 8});
  final List<Widget> children;
  final EdgeInsets padding;
  final double spacing;

  @override
  Widget build(BuildContext context) => Container(
        margin: const EdgeInsets.only(bottom: 16),
        padding: padding,
        decoration: BoxDecoration(color: Colors.white, border: Border.all(color: cardBorder), borderRadius: BorderRadius.circular(12)),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            for (final (index, child) in children.indexed) Padding(padding: EdgeInsets.only(top: index == 0 ? 0 : spacing), child: child),
          ],
        ),
      );
}

class SampleButton extends StatelessWidget {
  const SampleButton(this.label, this.kind, this.onPressed, {super.key});
  final String label;
  final Kind kind;
  final VoidCallback onPressed;

  @override
  Widget build(BuildContext context) {
    final (background, color) = switch (kind) {
      Kind.primary => (honey, ink),
      Kind.plain => (sand, ink),
      Kind.danger => (dangerLight, danger),
    };
    return FilledButton(
      onPressed: onPressed,
      style: FilledButton.styleFrom(
        backgroundColor: background,
        foregroundColor: color,
        padding: const EdgeInsets.all(14),
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
      ),
      child: Text(label, textAlign: TextAlign.center),
    );
  }
}

Widget banner(String text, Color background, Color color) => Container(
      padding: const EdgeInsets.all(12),
      decoration: BoxDecoration(color: background, borderRadius: BorderRadius.circular(8)),
      child: Text(text, style: TextStyle(color: color)),
    );

/// BeeAppie's logo: a honey hexagon with three lines.
class Logo extends CustomPainter {
  const Logo();

  @override
  void paint(Canvas canvas, Size size) {
    canvas.scale(size.width / 28);
    final hexagon = Path()
      ..moveTo(14, 1.5)
      ..lineTo(25, 7.75)
      ..lineTo(25, 20.25)
      ..lineTo(14, 26.5)
      ..lineTo(3, 20.25)
      ..lineTo(3, 7.75)
      ..close();
    canvas.drawPath(hexagon, Paint()..color = honey);
    final line = Paint()
      ..color = ink
      ..strokeWidth = 2.2
      ..strokeCap = StrokeCap.round;
    canvas.drawLine(const Offset(9, 11.5), const Offset(19, 11.5), line);
    canvas.drawLine(const Offset(9, 15), const Offset(19, 15), line);
    canvas.drawLine(const Offset(10.5, 18.5), const Offset(17.5, 18.5), line);
  }

  @override
  bool shouldRepaint(Logo oldDelegate) => false;
}
