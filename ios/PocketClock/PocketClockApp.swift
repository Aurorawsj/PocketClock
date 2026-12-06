import SwiftUI

@main
struct PocketClockApp: App {
    var body: some Scene {
        WindowGroup {
            ClockWebView()
                .ignoresSafeArea()
                .preferredColorScheme(.dark)
                .statusBar(hidden: true)
                .onAppear {
                    UIApplication.shared.isIdleTimerDisabled = true
                }
        }
    }
}
