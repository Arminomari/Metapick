import type { CapacitorConfig } from '@capacitor/cli';

/**
 * Vyrle iOS app.
 *
 * The app loads the live site (server.url) instead of a bundled copy. Same
 * origin as the web, so the API, auth, TikTok/Stripe/Gigapay redirects and
 * every deploy reach the app at once, with no CORS change and no new build.
 * native-shell/ holds only the offline page the WebView falls back to.
 *
 * Hosts in allowNavigation stay inside the app (OAuth and payment flows that
 * redirect back to vyrle.co). Anything else, and custom schemes like
 * bankid://, is handed to iOS.
 */
const config: CapacitorConfig = {
  appId: 'co.vyrle.app',
  appName: 'Vyrle',
  webDir: 'native-shell',
  backgroundColor: '#F4F4F6',
  appendUserAgent: 'VyrleApp',
  server: {
    url: 'https://www.vyrle.co',
    errorPath: 'offline.html',
    allowNavigation: [
      'vyrle.co',
      '*.vyrle.co',
      'tiktok.com',
      '*.tiktok.com',
      '*.stripe.com',
      '*.gigapay.se',
    ],
  },
  ios: {
    contentInset: 'never',
    scrollEnabled: true,
    allowsLinkPreview: false,
  },
  plugins: {
    SplashScreen: {
      // The site hides it as soon as it has drawn (lib/native.ts); this is only a
      // safety net so a page that never loads cannot leave the splash up.
      launchAutoHide: true,
      launchShowDuration: 6000,
      backgroundColor: '#090C12',
      showSpinner: false,
    },
    StatusBar: {
      style: 'LIGHT',
    },
    Keyboard: {
      resize: 'native',
      resizeOnFullScreen: true,
    },
  },
};

export default config;
