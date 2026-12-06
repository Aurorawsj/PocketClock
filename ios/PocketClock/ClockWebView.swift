import SwiftUI
import UIKit
import WebKit

struct ClockWebView: UIViewRepresentable {
    func makeCoordinator() -> Coordinator {
        Coordinator()
    }

    func makeUIView(context: Context) -> WKWebView {
        let controller = WKUserContentController()
        controller.add(context.coordinator, name: "pocketClock")

        let config = WKWebViewConfiguration()
        config.userContentController = controller
        config.allowsInlineMediaPlayback = true
        config.mediaTypesRequiringUserActionForPlayback = []

        let webView = WKWebView(frame: .zero, configuration: config)
        webView.isOpaque = false
        webView.backgroundColor = UIColor(red: 0.086, green: 0.094, blue: 0.122, alpha: 1.0)
        webView.scrollView.isScrollEnabled = false
        webView.scrollView.bounces = false
        webView.scrollView.contentInsetAdjustmentBehavior = .never

        if let indexUrl = Bundle.main.url(forResource: "index", withExtension: "html", subdirectory: "www") {
            let folderUrl = indexUrl.deletingLastPathComponent()
            webView.loadFileURL(indexUrl, allowingReadAccessTo: folderUrl)
        }

        return webView
    }

    func updateUIView(_ uiView: WKWebView, context: Context) {}

    final class Coordinator: NSObject, WKScriptMessageHandler {
        func userContentController(_ userContentController: WKUserContentController, didReceive message: WKScriptMessage) {
            guard message.name == "pocketClock",
                  let body = message.body as? [String: Any],
                  let action = body["action"] as? String else {
                return
            }

            DispatchQueue.main.async {
                switch action {
                case "setKeepScreenOn":
                    if let keep = body["payload"] as? Bool {
                        UIApplication.shared.isIdleTimerDisabled = keep
                    }
                case "haptic":
                    let styleStr = body["payload"] as? String ?? "light"
                    let style: UIImpactFeedbackGenerator.FeedbackStyle = (styleStr == "heavy" || styleStr == "medium") ? .medium : .light
                    let generator = UIImpactFeedbackGenerator(style: style)
                    generator.prepare()
                    generator.impactOccurred()
                default:
                    break
                }
            }
        }
    }
}
