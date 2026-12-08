/**
 * The iOS app (Capacitor) loads this same site. Everything here is a no-op in
 * a browser; inside the app it makes the site behave like an app:
 *  - status bar text matches the light UI, splash hides once React has drawn
 *  - links that would open a new tab open in an in-app Safari sheet instead
 *    (a WebView has no tabs, so window.open would otherwise do nothing)
 *  - light haptic tick on tab bar and segmented controls
 *  - no pinch zoom (swipe-back is enabled natively, ios/App/App/CapacitorView.swift)
 */
import { Capacitor } from '@capacitor/core';

export const isNativeApp = Capacitor.isNativePlatform();

function absolute(url: string | URL): string {
  return new URL(String(url), window.location.href).toString();
}

async function openSheet(url: string) {
  const { Browser } = await import('@capacitor/browser');
  await Browser.open({ url, presentationStyle: 'popover', toolbarColor: '#F4F4F6' });
}

/** Light status-bar text over a dark screen (the welcome screen), dark text otherwise. */
export function setStatusBarDark(onDark: boolean) {
  if (!isNativeApp) return;
  void import('@capacitor/status-bar').then(({ StatusBar, Style }) =>
    StatusBar.setStyle({ style: onDark ? Style.Dark : Style.Light }).catch(() => {}));
}

export function initNativeApp() {
  if (!isNativeApp) return;
  document.documentElement.classList.add('is-native-app');

  // An app does not pinch-zoom; inputs are 16px so iOS has no reason to zoom on focus.
  document.querySelector('meta[name="viewport"]')?.setAttribute(
    'content', 'width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no, viewport-fit=cover');

  void (async () => {
    const [{ StatusBar, Style }, { SplashScreen }] = await Promise.all([
      import('@capacitor/status-bar'),
      import('@capacitor/splash-screen'),
    ]);
    try { await StatusBar.setStyle({ style: Style.Light }); } catch { /* not available */ }
    // Let the first screen paint before the splash fades, so there is no white flash.
    requestAnimationFrame(() => setTimeout(() => { void SplashScreen.hide({ fadeOutDuration: 200 }); }, 60));
  })();

  // New tabs → in-app Safari sheet. Returns null like a blocked popup would.
  window.open = ((url?: string | URL) => {
    if (url) void openSheet(absolute(url));
    return null;
  }) as typeof window.open;

  // <a target="_blank"> and links to other sites go the same way.
  document.addEventListener('click', (e) => {
    const a = (e.target as Element | null)?.closest?.('a[href]') as HTMLAnchorElement | null;
    if (!a || e.defaultPrevented) return;
    const href = a.getAttribute('href') || '';
    if (/^(mailto:|tel:|sms:)/i.test(href)) return; // iOS handles these itself
    const url = new URL(a.href);
    const external = url.origin !== window.location.origin;
    if (a.target === '_blank' || external) {
      e.preventDefault();
      void openSheet(url.toString());
    }
  }, true);

  // Haptic tick on navigation-like controls.
  void import('@capacitor/haptics').then(({ Haptics, ImpactStyle }) => {
    document.addEventListener('click', (e) => {
      const el = (e.target as Element | null)?.closest?.('.ds-tab, [role="tab"], [role="switch"], [role="radio"]');
      if (el) void Haptics.impact({ style: ImpactStyle.Light }).catch(() => {});
    }, true);
  });

}
