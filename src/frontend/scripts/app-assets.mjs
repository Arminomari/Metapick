// Draws the iOS app icon and splash source images into assets/, in the look of
// the sign-in brand panel (dark gradient, peach glow, four-point star).
// Then: npx capacitor-assets generate --ios
// Run: node scripts/app-assets.mjs
import sharp from 'sharp';
import { mkdirSync } from 'node:fs';

mkdirSync('assets', { recursive: true });

const star = (cx, cy, r) => {
  const k = (v) => (v / 90) * r; // the auth star is drawn on a 90-unit radius
  const p = (dx, dy) => `${cx + k(dx)} ${cy + k(dy)}`;
  return {
    outer: `M${p(0, -90)} C${p(8, -32)} ${p(32, -8)} ${p(90, 0)} C${p(32, 8)} ${p(8, 32)} ${p(0, 90)} C${p(-8, 32)} ${p(-32, 8)} ${p(-90, 0)} C${p(-32, -8)} ${p(-8, -32)} ${p(0, -90)}Z`,
    inner: `M${p(0, -52)} C${p(5, -15)} ${p(15, -5)} ${p(52, 0)} C${p(15, 5)} ${p(5, 15)} ${p(0, 52)} C${p(-5, 15)} ${p(-15, 5)} ${p(-52, 0)} C${p(-15, -5)} ${p(-5, -15)} ${p(0, -52)}Z`,
  };
};

const defs = `
  <linearGradient id="bg" x1="0" y1="0" x2="1" y2="1">
    <stop offset="0%" stop-color="#090C12"/><stop offset="46%" stop-color="#141A25"/>
    <stop offset="78%" stop-color="#3a3540"/><stop offset="112%" stop-color="#B98A74"/>
  </linearGradient>
  <radialGradient id="peach" cx="82%" cy="14%" r="60%">
    <stop offset="0%" stop-color="#F1A88F" stop-opacity=".55"/><stop offset="100%" stop-color="#F1A88F" stop-opacity="0"/>
  </radialGradient>
  <radialGradient id="glow" cx="50%" cy="50%" r="50%">
    <stop offset="0%" stop-color="#FFF4EC"/><stop offset="30%" stop-color="#FFD8C7" stop-opacity=".9"/>
    <stop offset="100%" stop-color="#F1A88F" stop-opacity="0"/>
  </radialGradient>
  <linearGradient id="core" x1="0" y1="0" x2="1" y2="1">
    <stop offset="0%" stop-color="#FFFFFF"/><stop offset="60%" stop-color="#FBEEF6"/><stop offset="100%" stop-color="#EDE1FF"/>
  </linearGradient>`;

function icon(size) {
  const c = size / 2, s = star(c, c, size * 0.34);
  return `<svg xmlns="http://www.w3.org/2000/svg" width="${size}" height="${size}"><defs>${defs}</defs>
    <rect width="${size}" height="${size}" fill="url(#bg)"/>
    <rect width="${size}" height="${size}" fill="url(#peach)"/>
    <circle cx="${c}" cy="${c}" r="${size * 0.4}" fill="url(#glow)" opacity=".55"/>
    <path d="${s.outer}" fill="url(#core)"/>
    <path d="${s.inner}" fill="#fff" opacity=".96"/>
  </svg>`;
}

function splash(size) {
  const c = size / 2, s = star(c, c, size * 0.06);
  return `<svg xmlns="http://www.w3.org/2000/svg" width="${size}" height="${size}"><defs>${defs}</defs>
    <rect width="${size}" height="${size}" fill="url(#bg)"/>
    <circle cx="${c}" cy="${c}" r="${size * 0.09}" fill="url(#glow)" opacity=".6"/>
    <path d="${s.outer}" fill="url(#core)"/>
    <path d="${s.inner}" fill="#fff" opacity=".96"/>
  </svg>`;
}

// iOS icons must have no alpha channel.
await sharp(Buffer.from(icon(1024))).flatten({ background: '#090C12' }).png().toFile('assets/icon-only.png');
await sharp(Buffer.from(splash(2732))).flatten({ background: '#090C12' }).png().toFile('assets/splash.png');
await sharp(Buffer.from(splash(2732))).flatten({ background: '#090C12' }).png().toFile('assets/splash-dark.png');
console.log('assets/icon-only.png, assets/splash.png, assets/splash-dark.png');
