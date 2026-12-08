import { useEffect } from 'react';
import { Link } from 'react-router-dom';
import { LangSwitcher, t } from '@/lib/i18n';
import { setStatusBarDark } from '@/lib/native';
import { Check } from './AuthPages';

/**
 * First screen of the iOS app for a signed-out user: the brand panel from the
 * web sign-in page, full screen, with the two ways in at thumb height. The web
 * keeps its marketing page at "/"; this screen exists only in the app.
 */
export function WelcomePage() {
  useEffect(() => {
    setStatusBarDark(true);
    return () => setStatusBarDark(false);
  }, []);

  return (
    <div className="vy-welcome">
      <div className="vy-welcome-glow" aria-hidden="true" />
      <header className="vy-welcome-top">
        <span className="vy-welcome-lockup">
          <svg width="22" height="22" viewBox="0 0 24 24" fill="#FFF4EC" aria-hidden="true"><path d="M12 1.5c.7 5.6 2.9 7.8 8.5 8.5 .9.1 .9 1.4 0 1.5-5.6.7-7.8 2.9-8.5 8.5-.1.9-1.4.9-1.5 0-.7-5.6-2.9-7.8-8.5-8.5-.9-.1-.9-1.4 0-1.5 5.6-.7 7.8-2.9 8.5-8.5.1-.9 1.4-.9 1.5 0z" /></svg>
          VYRLE
        </span>
        <LangSwitcher />
      </header>

      <svg className="vy-welcome-star" viewBox="0 0 220 220" fill="none" aria-hidden="true">
        <defs>
          <radialGradient id="welGlow" cx="50%" cy="50%" r="50%"><stop offset="0%" stopColor="#FFF4EC" /><stop offset="30%" stopColor="#FFD8C7" stopOpacity=".9" /><stop offset="100%" stopColor="#F1A88F" stopOpacity="0" /></radialGradient>
          <linearGradient id="welCore" x1="0" y1="0" x2="1" y2="1"><stop offset="0%" stopColor="#FFFFFF" /><stop offset="60%" stopColor="#FBEEF6" /><stop offset="100%" stopColor="#EDE1FF" /></linearGradient>
        </defs>
        <circle cx="110" cy="110" r="104" fill="url(#welGlow)" />
        <path d="M110 20 C118 78 142 102 200 110 C142 118 118 142 110 200 C102 142 78 118 20 110 C78 102 102 78 110 20Z" fill="url(#welCore)" />
        <path d="M110 58 C115 95 125 105 162 110 C125 115 115 125 110 162 C105 125 95 115 58 110 C95 105 105 95 110 58Z" fill="#fff" opacity=".96" />
      </svg>

      <main className="vy-welcome-mid">
        <h1>{t('Där creators och varumärken faktiskt')} <em>{t('möts')}</em>.</h1>
        <ul className="vy-welcome-props">
          <li><Check /> {t('Briefs matchade mot din publik, inte ditt följarantal')}</li>
          <li><Check /> {t('Transparent ersättning innan du postar')}</li>
          <li><Check /> {t('Direkta utbetalningar, inga mellanhänder')}</li>
        </ul>
      </main>

      <footer className="vy-welcome-actions">
        <Link to="/register" className="vy-welcome-btn vy-welcome-btn--primary">{t('Skapa konto')}</Link>
        <Link to="/login" className="vy-welcome-btn vy-welcome-btn--ghost">{t('Logga in')}</Link>
      </footer>
    </div>
  );
}
