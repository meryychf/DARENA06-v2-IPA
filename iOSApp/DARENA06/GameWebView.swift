import SwiftUI
import WebKit
import UIKit

struct GameWebView: UIViewRepresentable {
    func makeCoordinator() -> Coordinator {
        Coordinator()
    }

    func makeUIView(context: Context) -> WKWebView {
        let contentController = WKUserContentController()
        contentController.add(context.coordinator, name: "haptic")

        let config = WKWebViewConfiguration()
        config.userContentController = contentController
        config.allowsInlineMediaPlayback = true
        config.mediaTypesRequiringUserActionForPlayback = []
        config.preferences.javaScriptCanOpenWindowsAutomatically = false
        config.defaultWebpagePreferences.allowsContentJavaScript = true

        let webView = WKWebView(frame: .zero, configuration: config)
        webView.isOpaque = false
        webView.backgroundColor = UIColor(red: 8/255, green: 28/255, blue: 17/255, alpha: 1.0)
        webView.scrollView.backgroundColor = webView.backgroundColor
        webView.scrollView.bounces = false
        webView.scrollView.showsVerticalScrollIndicator = false
        webView.scrollView.showsHorizontalScrollIndicator = false
        webView.scrollView.contentInsetAdjustmentBehavior = .never
        webView.allowsBackForwardNavigationGestures = false
        webView.allowsLinkPreview = false

        if let indexURL = Bundle.main.url(forResource: "index", withExtension: "html", subdirectory: "WebGame") {
            let folderURL = indexURL.deletingLastPathComponent()
            webView.loadFileURL(indexURL, allowingReadAccessTo: folderURL)
        } else if let fallbackURL = Bundle.main.url(forResource: "index", withExtension: "html") {
            webView.loadFileURL(fallbackURL, allowingReadAccessTo: fallbackURL.deletingLastPathComponent())
        } else {
            let missingHtml = """
            <html dir="rtl"><body style="background:#081c11;color:#fff;font-family:-apple-system;padding:40px;text-align:center;">
            <h2>تعذر العثور على ملفات اللعبة</h2>
            <p>يرجى إعادة بناء التطبيق مع تضمين مجلد WebGame.</p>
            </body></html>
            """
            webView.loadHTMLString(missingHtml, baseURL: nil)
        }

        return webView
    }

    func updateUIView(_ uiView: WKWebView, context: Context) {}

    final class Coordinator: NSObject, WKScriptMessageHandler {
        private let lightGen = UIImpactFeedbackGenerator(style: .light)
        private let medGen = UIImpactFeedbackGenerator(style: .medium)
        private let notifGen = UINotificationFeedbackGenerator()

        func userContentController(_ userContentController: WKUserContentController, didReceive message: WKScriptMessage) {
            guard message.name == "haptic", let kind = message.body as? String else { return }
            DispatchQueue.main.async {
                switch kind {
                case "medium":
                    self.medGen.impactOccurred()
                case "success":
                    self.notifGen.notificationOccurred(.success)
                case "warning":
                    self.notifGen.notificationOccurred(.warning)
                case "error":
                    self.notifGen.notificationOccurred(.error)
                default:
                    self.lightGen.impactOccurred()
                }
            }
        }
    }
}
