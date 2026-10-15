"""Download the Google Fonts the app and landing use and write a local stylesheet.

Usage: python selfhost_fonts.py <frontend/public dir>
Keeps only the latin and latin-ext subsets (Swedish needs nothing else).
"""
import os, re, sys, urllib.request, hashlib

PUBLIC = sys.argv[1]
OUT = os.path.join(PUBLIC, 'fonts')
os.makedirs(OUT, exist_ok=True)
UA = 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0 Safari/537.36'

SHEETS = {
    'app.css': 'https://fonts.googleapis.com/css2?family=Inter+Tight:ital,wght@0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,400;1,600&family=Inter:wght@400;500;600;700;800&family=Fraunces:opsz,wght@9..144,400;9..144,500;9..144,600&family=JetBrains+Mono:wght@400;500&display=swap',
    'landing.css': 'https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&family=Manrope:wght@400;500;600;700;800&display=swap',
}

def get(url):
    req = urllib.request.Request(url, headers={'User-Agent': UA})
    with urllib.request.urlopen(req, timeout=30) as r:
        return r.read()

for name, url in SHEETS.items():
    css = get(url).decode('utf-8')
    blocks = re.findall(r'/\* ([a-z-]+) \*/\s*(@font-face \{.*?\})', css, re.S)
    kept = []
    for subset, block in blocks:
        if subset not in ('latin', 'latin-ext'):
            continue
        src = re.search(r'url\((https://fonts\.gstatic\.com/[^)]+)\)', block).group(1)
        fname = hashlib.sha1(src.encode()).hexdigest()[:16] + '.woff2'
        path = os.path.join(OUT, fname)
        if not os.path.exists(path):
            open(path, 'wb').write(get(src))
        kept.append(f'/* {subset} */\n' + block.replace(src, '/fonts/' + fname))
    open(os.path.join(OUT, name), 'w', encoding='utf-8').write(
        '/* Self-hosted copy of Google Fonts (no third-party requests). Regenerate with scripts/selfhost_fonts.py. */\n'
        + '\n'.join(kept) + '\n')
    print(name, len(kept), 'faces')

total = sum(os.path.getsize(os.path.join(OUT, f)) for f in os.listdir(OUT))
print('fonts dir', round(total / 1024), 'KB')
