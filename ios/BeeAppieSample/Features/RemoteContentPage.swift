import BeeAppie
import SwiftUI

extension SampleActions {
    /// The "tips" collection you publish under Remote content in the dashboard (or the device copy, offline or within 5 minutes of the last check).
    static let tips = SampleAction(title: "Get the tips", kind: .primary) { await tipsText(forceRefresh: false) }
    static let tipsRefresh = SampleAction(title: "Check again now") { await tipsText(forceRefresh: true) }

    private static func tipsText(forceRefresh: Bool) async -> String {
        // Raw JSON here; an app passes its own Decodable type: BeeAppieSDK.content.get(Tip.self, from: "tips").
        let tips = await BeeAppieSDK.content.get(JSONValue.self, from: "tips", timeout: 5, forceRefresh: forceRefresh)
        if tips.items.isEmpty {
            return tips.isUpToDate ? "\"tips\" has no items: add some under Remote content, then publish"
                : "No tips on the device yet (offline, or \"tips\" not published in the dashboard)"
        }
        let texts = tips.items.map { item -> String in
            switch item.value {
            case .string(let text): return text
            case .object(let object): if case .string(let text)? = object["text"] { return text }
            default: break
            }
            return String(decoding: item.value.data, as: UTF8.self)
        }
        return "\(tips.items.count) tips, version \(tips.version) (\(tips.isUpToDate ? "checked with BeeAppie" : "the copy on the device")): "
            + texts.joined(separator: " · ")
            // nextAt: an item scheduled in the dashboard (Available from) arrives then; BeeAppie doesn't send it, or say what it is, before.
            + (tips.nextAt.map { " Next tip due \($0.formatted(date: .abbreviated, time: .shortened))." } ?? "")
    }
}

struct RemoteContentPage: View {
    var body: some View {
        FeaturePage(.remoteContent) { context in
            ActionButtons(context, SampleActions.tips, SampleActions.tipsRefresh)
        }
    }
}
