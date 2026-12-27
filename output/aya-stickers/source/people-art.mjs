// Original, reusable illustration fragments for the AYA gift sticker sheet.
// Each fragment is drawn in a transparent 240 x 190 viewBox.
const INK = '#6c3444';
const BERRY = '#922b46';
const PINK = '#f4afc1';
const BLUSH = '#fbe0e8';
const CREAM = '#fff4df';
const SKIN = '#ffe2cf';
const HAIR = '#673e3b';
const SAGE = '#9ba988';
const p = (d, fill = 'none', extra = '') => `<path d="${d}" fill="${fill}" ${extra}/>`;
const e = (cx, cy, rx, ry, fill, extra = '') => `<ellipse cx="${cx}" cy="${cy}" rx="${rx}" ry="${ry}" fill="${fill}" ${extra}/>`;
const c = (cx, cy, r, fill, extra = '') => `<circle cx="${cx}" cy="${cy}" r="${r}" fill="${fill}" ${extra}/>`;
const group = (s, extra = '') => `<g stroke="${INK}" stroke-width="2.1" stroke-linecap="round" stroke-linejoin="round" ${extra}>${s}</g>`;
function heart(x, y, scale = 1, fill = PINK, rot = 0) {
  return `<g transform="translate(${x} ${y}) rotate(${rot}) scale(${scale})">${p('M0 7 C-14-2-14-13-5-14 C-1-14 0-11 0-10 C2-15 10-16 13-11 C19-2 7 5 0 11 Z', fill)}${p('M-8-8 Q-6-11-3-9', 'none', 'stroke="#fff8f5" stroke-width="2.5"')}</g>`;
}
function sparkle(x, y, scale = 1) {
  return `<g transform="translate(${x} ${y}) scale(${scale})" stroke="${BERRY}" stroke-width="1.3">${p('M0-8 Q1-1 7 0 Q1 1 0 8 Q-1 1-7 0 Q-1-1 0-8Z', CREAM)}</g>`;
}
function bow(x, y, scale = 1, fill = PINK, rot = 0) {
  return `<g transform="translate(${x} ${y}) rotate(${rot}) scale(${scale})">${p('M-2-1 C-22-20-27-10-21 2 C-19 8-8 7-2 2 Z', fill)}${p('M2-1 C22-20 27-10 21 2 C19 8 8 7 2 2 Z', fill)}${p('M-4 3 L-12 21 L-4 18 L0 23 L5 4 M3 3 L11 20 L15 14 L21 15 L10 1', fill)}${p('M-6-3 Q0-8 6-3 L6 5 Q0 8-6 5Z', fill)}${p('M-18-4 L-8 0 M18-4 L8 0', 'none', 'stroke-width="1.1"')}</g>`;
}
function rose(x, y, scale = 1, fill = BERRY) {
  return `<g transform="translate(${x} ${y}) scale(${scale})">${p('M-10 4 Q-17-4-9-9 Q-8-17 0-13 Q8-19 12-10 Q20-4 11 4 Q9 15 0 11 Q-11 15-10 4Z', fill)}${p('M-10-5 Q-6-11 1-7 Q10-10 10-3 Q10 7 0 7 Q-8 7-7 0 Q-4-5 3-3 Q6 1 2 3 Q-2 5-2 0', 'none', 'stroke="#f6c0ca" stroke-width="1.3"')}${p('M-7-9 Q-2-13 3-11', 'none', 'stroke="#fff1df" stroke-width="1"')}</g>`;
}
function daisy(x, y, scale = 1, fill = CREAM, rot = 0) {
  let petals = '';
  for (let a = 0; a < 360; a += 60) petals += `<ellipse cx="0" cy="-7" rx="4.3" ry="7" transform="rotate(${a})" fill="${fill}"/>`;
  return `<g transform="translate(${x} ${y}) rotate(${rot}) scale(${scale})" stroke-width="1.4">${petals}${c(0, 0, 4.2, '#d9a24e')}</g>`;
}
function leaf(x, y, scale = 1, rot = 0, fill = SAGE) {
  return `<g transform="translate(${x} ${y}) rotate(${rot}) scale(${scale})" stroke-width="1.3">${p('M0 0 Q-16-19-5-29 Q8-18 0 0Z', fill)}${p('M0-2 L-4-22')}</g>`;
}
function face(cx, cy, rx = 25, ry = 27, style = 'smile') {
  let eyes = style === 'happy'
    ? p(`M${cx - 15} ${cy + 1} Q${cx - 10} ${cy - 5} ${cx - 5} ${cy + 1} M${cx + 6} ${cy + 1} Q${cx + 11} ${cy - 5} ${cx + 16} ${cy + 1}`, 'none', 'stroke-width="2"')
    : `${e(cx - 10, cy, 2.2, 3.1, INK, 'stroke="none"')}${e(cx + 10, cy, 2.2, 3.1, INK, 'stroke="none"')}${c(cx - 10.5, cy - 1, .7, '#fff', 'stroke="none"')}${c(cx + 9.4, cy - 1, .7, '#fff', 'stroke="none"')}`;
  return `${e(cx - rx + 1, cy + 1, 4.5, 6.5, SKIN)}${e(cx + rx - 1, cy + 1, 4.5, 6.5, SKIN)}${e(cx, cy, rx, ry, SKIN)}${e(cx - 16, cy + 7, 5.2, 3, '#f3a4b0', 'stroke="none" opacity=".8"')}${e(cx + 16, cy + 7, 5.2, 3, '#f3a4b0', 'stroke="none" opacity=".8"')}${eyes}${p(`M${cx - 4} ${cy + 10} Q${cx} ${cy + 15} ${cx + 5} ${cy + 10}`, 'none', 'stroke-width="1.5"')}`;
}
function boyHead(x, y, rot = 0, style = 'happy') {
  return `<g transform="translate(${x} ${y}) rotate(${rot})">${face(0, 0, 25, 26, style)}${p('M-26-4 C-32-22-20-32-9-32 C0-40 17-30 23-22 C29-18 29-9 24-3 L19-16 Q13-12 6-18 Q-1-7-12-13 Q-17-2-26-4Z', HAIR)}${p('M-20-23 Q-14-29-8-27 M-4-29 Q6-31 14-25', 'none', 'stroke="#a87969" stroke-width="2.2"')}${p('M-18-19 Q-15-22-11-22', 'none', 'stroke="#b78671" stroke-width="1.3"')}</g>`;
}
function girlHead(x, y, rot = 0, style = 'happy', large = false) {
  return `<g transform="translate(${x} ${y}) rotate(${rot})">${p('M-28-5 C-33-32-14-40 3-35 C27-39 35-16 29 4 L35 36 Q22 45 10 34 L-8 36 Q-25 45-35 34Z', HAIR)}${face(0, 0, 25, 27, style)}${p('M-26-2 Q-29-28-7-30 Q11-38 25-14 L25 1 Q13-4 9-20 Q1-9-9-12 Q-16-2-26-2Z', HAIR)}${p('M-20-21 Q-12-29-3-27 M4-29 Q14-27 19-19 M-29 13 Q-25 22-28 32 M28 13 Q24 23 29 32', 'none', 'stroke="#a87969" stroke-width="1.8"')}${bow(24, -17, .45, PINK, 18)}${c(-24, 9, 1.5, '#eac477', 'stroke-width="1"')}${c(24, 9, 1.5, '#eac477', 'stroke-width="1"')}</g>`;
}
function bouquetScene() {
  let s = '';
  // Floating notes of affection remain attached visually to the small scene.
  s += heart(122, 32, .60, '#d3617e', -10) + heart(197, 48, .36, PINK, 18) + sparkle(33, 48, .7) + sparkle(215, 123, .65);
  // Little shoes and trouser legs.
  s += p('M50 140 L48 163 Q53 168 62 163 L66 144 M69 145 L72 163 Q80 169 86 162 L81 141', CREAM);
  s += p('M49 160 Q38 163 43 170 Q52 174 63 169 L63 162Z M73 161 Q82 160 89 166 Q91 173 80 173 L71 169Z', BERRY);
  s += p('M46 168 L59 168 M76 169 L86 169', 'none', 'stroke="#f4bcc6" stroke-width="1.2"');
  // Boy's cardigan and curled sleeves.
  s += p('M48 101 Q63 94 78 103 Q88 118 84 146 Q66 154 45 145 L44 119 Q34 120 34 131 Q33 138 39 140 L43 135', '#f5c2ce');
  s += p('M50 102 L62 113 L72 100 M63 114 L64 146 M48 139 Q58 142 63 139 M68 140 Q75 143 81 138', 'none', 'stroke-width="1.5"');
  s += c(67, 120, 1.2, BERRY, 'stroke="none"') + c(67, 130, 1.2, BERRY, 'stroke="none"');
  s += p('M78 106 Q86 116 100 118 L104 127 Q85 131 73 118', '#f5c2ce');
  s += p('M98 118 Q107 114 110 119 Q115 117 118 121 Q117 128 104 127Z', SKIN);
  s += p('M79 117 Q87 123 97 122 M40 133 L44 133', 'none', 'stroke-width="1.2"');
  // Girl's stockings, Mary Janes and frothy little dress.
  s += p('M162 144 L161 166 Q165 171 171 166 L173 147 M180 146 L180 166 Q186 172 191 166 L190 144', SKIN);
  s += p('M161 158 L171 159 L171 166 L160 166Z M180 158 L190 158 L191 166 L180 166Z', CREAM);
  s += p('M159 165 Q155 173 166 174 Q177 173 174 166 L170 164 Q166 168 162 164Z M181 165 Q177 173 188 174 Q200 173 193 166 L190 164 Q186 167 183 164Z', BERRY);
  s += p('M157 105 Q171 97 186 103 Q194 110 197 123 L186 127 Q185 138 198 151 Q193 160 184 156 Q176 162 168 157 Q158 161 148 152 Q158 135 157 120 L148 119Z', PINK);
  s += p('M150 151 Q157 146 163 151 Q170 146 177 151 Q184 146 194 151 L198 154 Q191 165 182 159 Q174 165 166 160 Q157 164 147 155Z', CREAM, 'stroke-width="1.6"');
  s += p('M158 108 Q171 120 186 107 M164 124 Q163 134 158 143 M180 124 Q183 139 187 144', 'none', 'stroke-width="1.4"');
  s += heart(172, 125, .24, BERRY);
  s += p('M154 110 Q145 114 135 121 L138 129 Q152 130 161 119', PINK);
  s += p('M139 120 Q132 116 129 120 Q124 118 122 123 Q122 130 138 130Z', SKIN);
  // Two delighted faces.
  s += boyHead(65, 76, -7, 'happy') + girlHead(174, 78, 7, 'happy');
  // An actual wrapped bunch, with individual stems, leaves and rose spirals.
  s += p('M110 111 L128 145 L148 113Z', CREAM);
  s += p('M111 111 L126 127 L125 144 L117 132Z', '#f8ccd6');
  s += p('M143 110 L128 143 L129 126Z', '#e796ad');
  s += p('M115 107 L128 139 M128 101 L129 137 M140 110 L129 139', 'none', 'stroke="#7a9276" stroke-width="2"');
  s += leaf(121, 117, .5, -30) + leaf(135, 121, .46, 55);
  s += rose(113, 107, .62) + rose(128, 100, .72, '#a93651') + rose(141, 108, .64, '#b54160');
  s += bow(128, 133, .39, BERRY, -5);
  return group(s);
}
function hugScene() {
  let s = '';
  s += heart(52, 56, .55, PINK, -20) + heart(183, 30, .65, '#ce6a85', 18) + heart(204, 69, .32, PINK, 22) + sparkle(30, 111, .6) + sparkle(193, 142, .7);
  // Two pairs of feet tucked together under the embrace.
  s += p('M80 143 L79 164 L90 165 L94 147 M101 146 L103 166 L114 166 L114 145', CREAM);
  s += p('M78 161 Q67 165 72 172 L91 172 L93 166Z M104 162 Q113 161 119 167 Q122 174 112 174 L103 171Z', BERRY);
  s += p('M135 146 L134 166 L144 167 L147 147 M153 145 L156 166 L166 165 L164 143', SKIN);
  s += p('M135 160 L144 161 L144 168 L133 168Z M155 159 L165 159 L166 167 L156 168Z', CREAM);
  s += p('M134 165 Q127 169 131 174 L144 174 Q149 171 146 166 L141 165 L138 168Z M155 165 L155 172 Q164 177 173 172 Q175 167 165 163 L162 166Z', BERRY);
  // Back hair, then knitted sweater and dress.
  s += p('M131 69 Q163 61 174 90 L178 128 Q165 137 144 123 L124 105Z', HAIR);
  s += p('M78 99 Q96 91 114 104 Q126 116 122 149 Q101 156 78 148 L72 119Z', CREAM);
  s += p('M79 144 Q98 149 120 144 M86 104 Q100 117 113 104 M92 114 L94 145', 'none', 'stroke="#b78182" stroke-width="1.5"');
  s += p('M80 132 L88 133 M81 138 L89 139', 'none', 'stroke="#e9b4c1" stroke-width="1.5"');
  s += p('M133 106 Q148 101 160 110 L171 150 Q162 160 149 156 Q137 160 123 151 L126 122Z', '#e8a3b7');
  s += p('M132 109 Q143 119 159 111 M136 124 Q134 140 130 147 M156 124 Q159 139 164 149', 'none', 'stroke-width="1.4"');
  s += p('M125 150 Q132 146 138 151 Q145 147 152 151 Q159 146 169 150 L172 154 Q165 162 153 158 Q141 164 123 156Z', CREAM, 'stroke-width="1.5"');
  s += heart(148, 125, .22, BERRY);
  // Back arm loops protectively around her shoulders.
  s += p('M112 105 Q131 95 151 105 Q160 108 163 118 L153 124 Q149 116 132 118 L118 127', CREAM);
  s += p('M155 112 Q161 108 166 112 Q172 117 166 123 Q161 127 156 123Z', SKIN);
  s += p('M160 115 L166 118 M159 119 L164 122', 'none', 'stroke-width="1"');
  // The cheeks meet and their eyes smile.
  s += boyHead(100, 74, -13, 'happy');
  s += girlHead(145, 83, 14, 'happy');
  // The girl's sleeve and a hand wrapped across his waist.
  s += p('M138 114 Q133 129 117 134 L107 128 Q99 134 108 141 Q129 151 149 128 Q153 119 145 115Z', PINK);
  s += p('M110 129 Q100 122 95 127 Q92 124 89 127 Q85 134 97 140 L109 140 Q115 136 110 129Z', SKIN);
  s += p('M95 130 L103 135 M93 134 L101 138', 'none', 'stroke-width="1"');
  s += p('M137 125 Q129 138 118 139 M117 133 L114 140', 'none', 'stroke-width="1.2"');
  // A little heart brooch and stitched hems.
  s += heart(86, 122, .18, '#d96f88');
  s += p('M82 169 L89 169 M107 171 L115 171', 'none', 'stroke="#f1b6c3" stroke-width="1"');
  return group(s);
}
function flowergirlScene() {
  let s = '';
  // Leafy frame, each petal and stem drawn independently.
  s += p('M47 154 Q22 104 56 57 M192 151 Q219 106 187 58 M63 162 Q120 190 177 163', 'none', 'stroke="#81977b" stroke-width="2.3"');
  for (const [x,y,sc,rot] of [[43,128,.65,-30],[39,105,.63,-42],[45,80,.56,-54],[56,60,.55,-40],[196,129,.7,35],[202,102,.64,46],[193,79,.57,60],[183,61,.52,48],[65,162,.6,-55],[174,162,.6,60]]) s += leaf(x,y,sc,rot);
  // Flowing chocolate hair, soft scalloped tips.
  s += p('M84 76 C73 46 88 28 110 28 C143 13 167 41 159 75 Q170 108 166 145 Q162 160 149 155 Q140 167 124 158 Q108 167 95 157 Q80 162 76 150 Q72 111 84 76Z', HAIR);
  s += p('M85 88 Q80 121 88 146 M154 89 Q164 124 153 147', 'none', 'stroke="#a87969" stroke-width="2.5"');
  // Puff sleeves and a small dress.
  s += p('M96 115 Q119 106 143 115 Q154 123 150 137 L140 139 L149 166 Q126 177 92 166 L100 139 Q86 141 88 128 Q88 119 96 115Z', PINK);
  s += p('M104 116 Q118 129 137 117 M106 141 Q106 153 101 162 M134 141 Q134 154 139 162 M96 164 Q118 170 144 164', 'none', 'stroke-width="1.5"');
  s += p('M89 132 Q97 126 104 134 L104 141 Q95 145 89 138Z M139 132 Q147 126 152 133 L150 140 Q142 144 138 139Z', CREAM, 'stroke-width="1.4"');
  // Hands hold a tiny flower above her heart.
  s += p('M99 138 Q109 137 117 144 L114 151 Q104 152 99 145Z M142 139 Q131 138 122 145 L125 152 Q137 153 142 146Z', SKIN);
  s += p('M120 131 L120 153', 'none', 'stroke="#81977b" stroke-width="1.7"') + leaf(120, 146, .34, 54);
  s += daisy(120, 129, .75, CREAM);
  // Oval face and arced bangs.
  s += face(120, 79, 33, 35, 'smile');
  s += p('M87 78 Q82 51 103 41 Q130 26 153 48 Q158 57 154 80 Q140 78 132 56 Q121 75 108 69 Q99 80 87 78Z', HAIR);
  s += p('M94 56 Q107 40 123 45 M131 43 Q142 46 148 57', 'none', 'stroke="#ab7d6b" stroke-width="2.4"');
  s += p('M93 85 L94 96 M147 84 L146 96', 'none', 'stroke="#8c5e58" stroke-width="1.2"');
  s += bow(151, 48, .65, '#e795ad', 21);
  // Hair pins, little jewelry and glowing cheeks.
  s += c(89, 91, 2.3, '#e6ba67', 'stroke-width="1.1"') + c(151, 91, 2.3, '#e6ba67', 'stroke-width="1.1"');
  s += p('M96 64 L102 61 M97 68 L103 65', 'none', 'stroke="#f4ccd1" stroke-width="2.2"');
  // Rich rose clusters and daisies frame the portrait.
  s += rose(48, 59, .82, '#c76b86') + daisy(33, 91, .67, CREAM, 12) + rose(35, 125, .78, BERRY);
  s += daisy(53, 148, .8, '#fbe0e8', 12) + rose(78, 165, .64, '#c76b86');
  s += rose(193, 64, .75, BERRY) + daisy(210, 97, .72, CREAM, 22) + rose(205, 133, .8, '#cb718c');
  s += daisy(184, 154, .72, BLUSH, 5) + rose(161, 169, .65, BERRY);
  s += daisy(113, 171, .47, CREAM) + daisy(137, 172, .42, CREAM);
  s += sparkle(67, 24, .70) + heart(185, 25, .48, PINK, 16) + sparkle(25, 159, .48) + sparkle(219, 158, .5);
  return group(s);
}
export function peopleArt(name) {
  if (name === 'bouquet') return bouquetScene();
  if (name === 'hug') return hugScene();
  if (name === 'flowergirl') return flowergirlScene();
  throw new Error(`Unknown people illustration: ${name}`);
}
