// Original AYA character illustrations, drawn for the refined gift collection.
// Transparent artwork; coordinates 0 0 240 210. No lettering or external assets.
const C = { ink:'#84334b', rose:'#c87790', pink:'#f4b9ca', cream:'#fff3df', sage:'#9da58a', skin:'#fce1cf', hair:'#65423e', hairLight:'#a57966', gold:'#c69b62' };
const path=(d,fill='none',a='')=>`<path d="${d}" fill="${fill}" ${a}/>`;
const oval=(x,y,rx,ry,fill,a='')=>`<ellipse cx="${x}" cy="${y}" rx="${rx}" ry="${ry}" fill="${fill}" ${a}/>`;
const dot=(x,y,r,fill,a='')=>`<circle cx="${x}" cy="${y}" r="${r}" fill="${fill}" ${a}/>`;
const group=(art)=>`<g stroke="${C.ink}" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">${art}</g>`;
function heart(x,y,s=1,fill=C.rose,rot=0) {
  return `<g transform="translate(${x} ${y}) rotate(${rot}) scale(${s})">${path('M0-8 C-5-18-21-16-21-3 C-21 8-7 19 0 24 C7 19 21 8 21-3 C21-16 5-18 0-8Z',fill)}${path('M-15-5 Q-15-10-10-10','none','stroke="#fff6f0" stroke-width="2.5"')}</g>`;
}
function spark(x,y,s=1) {
  return `<g transform="translate(${x} ${y}) scale(${s})" stroke-width="1.25" stroke="${C.gold}">${path('M0-9 Q1-1 7 0 Q1 1 0 9 Q-1 1-7 0 Q-1-1 0-9Z','#faecd4')}</g>`;
}
function bow(x,y,s=1,rot=0,fill=C.pink) {
  return `<g transform="translate(${x} ${y}) rotate(${rot}) scale(${s})" stroke-width="2">${path('M-2 0 C-23-18-29-7-23 4 C-19 12-7 6-2 3Z',fill)}${path('M2 0 C23-18 29-7 23 4 C19 12 7 6 2 3Z',fill)}${path('M-4 4 L-15 25 L-6 21 L-2 28 L3 5 M5 4 L11 25 L17 19 L25 20 L12 3',fill)}${path('M-6-4 Q0-8 6-4 L7 5 Q0 9-7 5Z',fill)}${path('M-19-4 L-9 1 M19-4 L9 1','none','stroke-width="1.25"')}${path('M-20-6 Q-24-7-23-2','none','stroke="#fff3eb" stroke-width="2"')}</g>`;
}
function leaf(x,y,s=1,rot=0) {
  return `<g transform="translate(${x} ${y}) rotate(${rot}) scale(${s})" stroke-width="1.35">${path('M0 0 Q-18-18-7-31 Q7-20 0 0Z',C.sage)}${path('M0-2 L-5-23')}</g>`;
}
function rose(x,y,s=1,fill=C.ink) {
  return `<g transform="translate(${x} ${y}) scale(${s})" stroke-width="1.6">${path('M-12 4 C-19-2-15-10-8-11 C-7-19 2-18 6-13 C15-16 19-8 14-2 C20 7 11 14 5 11 C-1 18-9 14-10 8 Q-14 10-12 4Z',fill)}${path('M-12-4 Q-9-12-1-8 Q9-13 11-4 Q15 4 6 8 Q-3 14-9 5 Q-15-3-6-5 Q0-11 6-4 Q11 2 3 4 Q-3 6-3 0 Q-1-4 2-2','none','stroke="#efbdcb" stroke-width="1.2"')}${path('M-7-11 Q-3-15 2-12','none','stroke="#fff3df" stroke-width="1.05"')}</g>`;
}
function humanFace(x,y,rot=0,happy=true) {
  const eyes=happy?path('M-15-1 Q-11-6-7-1 M7-1 Q11-6 15-1','none','stroke-width="1.8"'):`${oval(-10,-2,1.8,2.8,C.ink,'stroke="none"')}${oval(10,-2,1.8,2.8,C.ink,'stroke="none"')}${dot(-10.3,-2.8,.65,'white','stroke="none"')}${dot(9.7,-2.8,.65,'white','stroke="none"')}`;
  return `<g transform="translate(${x} ${y}) rotate(${rot})">${oval(-21,2,4.3,5.7,C.skin)}${oval(21,2,4.3,5.7,C.skin)}${path('M-23-7 C-24-25-14-31 0-31 C16-31 25-20 23-6 L21 9 C18 22 9 28 0 28 C-10 28-19 21-22 9Z',C.skin)}${oval(-15,7,4.7,2.6,'#eaa2ac','stroke="none" opacity=".8"')}${oval(15,7,4.7,2.6,'#eaa2ac','stroke="none" opacity=".8"')}${eyes}${path('M-3 12 Q1 15 5 10','none','stroke-width="1.5"')}${path('M1 3 L0 6 L2 7','none','stroke-width=".9" opacity=".55"')}</g>`;
}
function boyHead(x,y,rot=0,happy=true) {
  return `<g transform="translate(${x} ${y}) rotate(${rot})">${humanFace(0,0,0,happy)}${path('M-24-5 C-28-19-21-31-12-31 Q-11-37-4-35 C5-42 20-31 23-24 Q30-18 24-5 L18-15 Q10-13 5-20 Q-1-12-9-16 Q-14-5-24-5Z',C.hair)}${path('M-18-23 Q-13-29-7-28 M-2-31 Q9-34 17-23','none','stroke="#a67b68" stroke-width="1.7"')}${path('M-17-18 L-13-21 M10-26 L14-22','none','stroke="#bd9578" stroke-width="1"')}</g>`;
}
function girlHairBack(x,y,rot=0) {
  return `<g transform="translate(${x} ${y}) rotate(${rot})">${path('M-26-6 C-31-27-17-39 1-37 C24-41 34-18 28 2 C29 22 38 40 29 57 Q23 65 16 60 Q7 70-2 62 Q-14 69-22 60 Q-36 64-34 49 Q-37 32-28 17Z',C.hair)}${path('M-27 11 C-31 24-20 27-26 40 Q-31 49-25 54 M26 12 Q21 25 29 36 Q34 46 28 53','none','stroke="#a67b68" stroke-width="1.9"')}${path('M-18 24 Q-22 37-16 48 M19 27 Q24 39 18 52','none','stroke="#8b5d53" stroke-width="1.25"')}</g>`;
}
function girlHead(x,y,rot=0,happy=true) {
  return `<g transform="translate(${x} ${y}) rotate(${rot})">${humanFace(0,0,0,happy)}${path('M-24-4 C-28-23-10-36 8-31 Q26-28 25-5 Q13-7 8-23 Q0-11-10-15 Q-16-5-24-4Z',C.hair)}${path('M-18-22 Q-9-31 2-27 M10-27 Q18-23 20-16','none','stroke="#a67b68" stroke-width="1.8"')}${bow(23,-16,.39,23)}${dot(-22,12,1.55,C.gold,'stroke-width=".8"')}${dot(22,12,1.55,C.gold,'stroke-width=".8"')}${path('M-16-7 L-18-10 M17-7 L19-10','none','stroke-width=".9"')}</g>`;
}
function teaGlass(x,y,rot=0) {
  // A straight transparent Egyptian tea tumbler, deliberately without a handle.
  return `<g transform="translate(${x} ${y}) rotate(${rot})" stroke-width="1.5">${path('M-8-12 L-7 12 Q0 15 7 12 L8-12Z','#fff8ee','fill-opacity=".48"')}${path('M-7-4 L-6.4 10 Q0 12.8 6.4 10 L7-4Z','#a34c35','stroke="none" fill-opacity=".94"')}${oval(0,-4,7,2.3,'#b7653e','stroke="#873c31" stroke-width="1"')}${oval(0,-12,8,2.35,'#fff9f0','fill-opacity=".6"')}${path('M-7 12 Q0 15 7 12','none','stroke-width="1.5"')}${path('M-4-8 L-3.7 7','none','stroke="#fff8ee" stroke-width="1.5" opacity=".9"')}${path('M4 1 L4 8','none','stroke="#efb886" stroke-width=".9" opacity=".7"')}</g>`;
}
function teaCouple() {
  let a='';
  a+=heart(120,29,.36,C.rose,-5)+spark(193,31,.62)+spark(31,62,.6);
  // Curved café chairs, with fitted seats and slender legs.
  a+=path('M35 111 Q22 104 28 90 Q35 83 43 92 L54 143 L40 147Z',C.cream);
  a+=path('M40 144 L35 183 M55 144 L60 183','none','stroke-width="3"');
  a+=path('M206 112 Q219 103 213 91 Q207 84 199 94 L188 145 L201 147Z',C.cream);
  a+=path('M201 144 L206 183 M186 144 L181 183','none','stroke-width="3"');
  // Seated legs, loafers, and the long draped skirt.
  a+=path('M56 131 Q64 136 78 137 L88 176 L76 180 L64 151 L55 149Z','#bc8190');
  a+=path('M75 176 Q72 184 83 188 L100 188 Q103 181 87 175Z',C.ink);
  a+=path('M82 185 L96 185','none','stroke="#eab1c0" stroke-width="1.1"');
  a+=path('M149 130 Q167 128 184 140 Q191 159 182 179 Q169 186 151 176 L138 146Z',C.pink);
  a+=path('M149 147 Q164 157 156 174 M171 143 Q184 160 178 176','none','stroke="#b46a84" stroke-width="1.35"');
  a+=path('M156 175 L154 184 Q158 190 170 188 Q175 183 164 178Z',C.ink);
  // Bodies and necklines.
  a+=path('M50 87 Q64 83 80 91 Q91 111 86 139 Q65 147 45 138 Q43 114 50 87Z',C.cream);
  a+=path('M57 88 L66 101 L76 89 M65 101 L69 137 M50 130 Q62 134 68 130 M75 129 L82 127','none','stroke="#ba7f86" stroke-width="1.35"');
  a+=dot(72,111,1.1,C.ink,'stroke="none"')+dot(73,122,1.1,C.ink,'stroke="none"');
  a+=girlHairBack(173,65,7);
  a+=path('M151 91 Q166 84 181 92 Q191 105 194 133 L177 141 L151 131 Q143 110 151 91Z',C.rose);
  a+=path('M158 92 Q166 102 179 94 M159 113 L161 128 M181 111 L185 131','none','stroke-width="1.3"');
  a+=path('M157 92 Q168 105 180 94 L176 103 Q168 109 159 102Z',C.cream,'stroke-width="1.25"');
  // The tabletop sits over their laps, with a small central inlaid heart.
  a+=path('M114 147 L110 188 M126 147 L132 188 M104 188 L137 188','none','stroke-width="3.2"');
  a+=oval(120,141,74,12,C.cream);
  a+=path('M47 141 L47 147 Q119 170 193 147 L193 141 Q123 162 47 141Z','#f6d7d8');
  a+=path('M53 147 Q121 165 187 147','none','stroke="#ca9b9f" stroke-width="1.05"');
  a+=heart(119,143,.18,C.rose,0);
  a+=oval(94,134,17,4.1,'#fff8ec','stroke-width="1.2"')+oval(148,134,17,4.1,'#fff8ec','stroke-width="1.2"');
  // Raised sleeves hold each little glass up towards the smiling faces.
  a+=path('M79 99 Q88 104 95 113 L89 121 Q74 116 70 108',C.cream);
  a+=path('M86 111 Q91 109 95 114 L97 116 Q99 109 103 112 Q109 122 98 126 Q92 127 88 121Z',C.skin);
  a+=path('M89 113 L85 119 M92 117 L95 120','none','stroke-width="1"');
  a+=path('M155 101 Q148 106 142 115 L149 123 Q164 116 166 108',C.rose);
  a+=path('M148 114 Q143 110 139 115 L136 117 Q133 111 130 114 Q125 125 137 128 Q144 128 149 122Z',C.skin);
  a+=path('M143 116 L139 122 M147 115 L151 121','none','stroke-width="1"');
  a+=boyHead(65,61,-7,true)+girlHead(173,65,7,true);
  a+=teaGlass(98,105,-8)+teaGlass(138,108,8);
  // Fine steam curls read as hot tea while preserving a clear silhouette.
  a+=path('M96 86 Q92 82 97 78 Q101 75 97 71 M138 89 Q143 84 139 80 Q136 77 141 73','none','stroke="#bf8490" stroke-width="1.2"');
  a+=dot(211,151,1.6,C.gold,'stroke="none"')+dot(35,166,1.4,C.gold,'stroke="none"');
  return group(a);
}
function bouquetCouple() {
  let a='';
  a+=heart(122,31,.38,C.rose,-9)+spark(35,40,.65)+spark(205,107,.66)+heart(202,42,.23,C.pink,16);
  // Slim trousers and little loafers make the proportions slightly more grown up.
  a+=path('M49 138 L50 185 L62 186 L67 151 L71 185 L83 184 L82 138Z','#bd8491');
  a+=path('M66 149 L66 167 M54 159 L53 177 M78 160 L80 177','none','stroke="#94556b" stroke-width="1.1"');
  a+=path('M50 182 Q41 184 42 191 Q47 196 64 192 L64 184Z',C.ink);
  a+=path('M72 182 L72 191 Q83 197 93 191 Q95 186 82 181Z',C.ink);
  a+=path('M47 190 L59 190 M77 190 L89 190','none','stroke="#efbcc9" stroke-width="1.1"');
  // Cream cardigan, pink knitted collar, and subtle fabric seams.
  a+=path('M47 96 Q60 88 77 96 Q88 111 87 142 Q70 151 44 142 L43 111 Q35 119 37 135 L45 136',C.cream);
  a+=path('M50 97 L61 108 L72 95 M62 108 L65 142 M48 134 Q55 137 63 134 M70 135 Q76 137 83 132','none','stroke="#b47784" stroke-width="1.45"');
  a+=path('M52 95 Q62 103 72 95 L72 101 L63 110 L54 103Z',C.pink,'stroke-width="1.3"');
  a+=dot(68,117,1.25,C.ink,'stroke="none"')+dot(69,129,1.25,C.ink,'stroke="none"');
  a+=path('M40 129 L44 128 M42 133 L45 132','none','stroke-width="1.1"');
  a+=path('M76 100 Q85 107 101 114 L102 124 Q85 127 72 115',C.cream);
  a+=path('M99 115 Q106 111 110 115 Q115 112 118 117 Q122 125 108 128 L101 125Z',C.skin);
  a+=path('M108 118 L111 122 M113 117 L116 122','none','stroke-width=".9"');
  // Wavy hair falls behind the longer feminine dress.
  a+=girlHairBack(174,67,6);
  a+=path('M159 159 L159 185 L170 186 L174 158 M181 157 L181 185 L191 184 L190 156',C.skin);
  a+=path('M158 178 L169 179 L170 185 L158 186Z M181 177 L190 177 L191 184 L181 185Z',C.cream,'stroke-width="1.4"');
  a+=path('M158 183 Q151 188 156 193 Q166 198 173 191 L171 184 L167 187 L162 185Z M181 183 L180 191 Q189 197 198 192 Q200 186 190 182 L186 185Z',C.ink);
  a+=path('M156 96 Q171 89 187 98 Q194 107 196 122 L185 127 Q186 144 200 166 Q192 177 180 172 Q167 179 154 173 Q147 177 140 169 Q153 148 155 127 L146 119Z',C.pink);
  a+=path('M153 166 Q166 173 179 167 Q187 172 196 166 L200 170 Q190 179 179 175 Q167 182 154 177 Q147 181 139 173Z',C.cream,'stroke-width="1.45"');
  a+=path('M161 98 Q174 110 185 99 M157 129 Q169 135 185 129 M163 137 Q160 151 153 162 M176 138 Q176 153 172 165 M184 138 Q188 150 191 158','none','stroke="#b16a82" stroke-width="1.25"');
  a+=bow(174,129,.31,-3,C.rose);
  a+=path('M155 101 Q147 105 138 115 L141 124 Q152 124 163 113',C.pink);
  a+=path('M140 115 Q132 111 129 116 Q124 113 122 118 Q121 125 133 128 L141 125Z',C.skin);
  a+=path('M129 119 L131 123 M134 118 L136 122','none','stroke-width=".9"');
  a+=boyHead(65,66,-7,true)+girlHead(174,67,6,true);
  // Rose bouquet: layered wrapping, five burgundy roses, visible sage stems.
  a+=path('M106 113 L126 149 L147 113Z',C.cream);
  a+=path('M106 111 L126 129 L127 149 L117 134Z','#f6ccd6');
  a+=path('M146 112 L128 148 L129 128Z',C.rose);
  a+=path('M111 101 L128 144 M126 95 L128 142 M142 104 L129 142','none','stroke="#879274" stroke-width="2"');
  a+=leaf(119,118,.55,-42)+leaf(136,119,.49,50)+leaf(110,115,.42,-60);
  a+=rose(111,107,.55,'#a24761')+rose(117,95,.6,C.ink)+rose(131,93,.64,'#a04560')+rose(143,104,.61,C.ink)+rose(127,108,.64,'#b75973');
  a+=bow(128,137,.38,-7,C.ink);
  a+=dot(32,146,1.45,C.gold,'stroke="none"')+dot(207,166,1.7,C.gold,'stroke="none"');
  return group(a);
}
function bearFace(x,y,s=1,rot=0) {
  return `<g transform="translate(${x} ${y}) rotate(${rot}) scale(${s})" stroke-width="1.8">${oval(-20,9,7,3.7,'#e6a1ae','stroke="none" opacity=".82"')}${oval(20,9,7,3.7,'#e6a1ae','stroke="none" opacity=".82"')}${path('M-18-2 Q-13-8-8-2 M8-2 Q13-8 18-2','none','stroke-width="2"')}${oval(0,9,13,11,'#fff6e8','stroke="none"')}${path('M-5 5 Q0 1 5 5 Q5 9 0 11 Q-5 9-5 5Z',C.ink,'stroke-width="1"')}${path('M0 11 V15 M0 14 Q-5 19-9 14 M0 14 Q5 19 9 14','none','stroke-width="1.4"')}</g>`;
}
function huggingBears() {
  let a=`<defs><linearGradient id="ayaV2CharactersTan" x1="0" y1="0" x2=".7" y2="1"><stop stop-color="#ebcfaa"/><stop offset="1" stop-color="#d5a984"/></linearGradient><linearGradient id="ayaV2CharactersCream" x1="0" y1="0" x2=".7" y2="1"><stop stop-color="#fff7e7"/><stop offset="1" stop-color="#e9d4b5"/></linearGradient><linearGradient id="ayaV2CharactersHeart" x1="0" y1="0" x2="1" y2="1"><stop stop-color="#b95e7b"/><stop offset="1" stop-color="#84334b"/></linearGradient></defs>`;
  const tan='url(#ayaV2CharactersTan)',cream='url(#ayaV2CharactersCream)';
  a+=heart(123,26,.28,C.rose,-9)+spark(38,85,.72)+spark(208,134,.65);
  // Soft seated bodies with proper stitched paws.
  a+=path('M70 112 Q49 124 53 153 Q56 179 85 181 Q110 184 121 163 Q129 140 107 116Z',tan);
  a+=path('M141 115 Q119 127 122 154 Q125 180 155 182 Q185 185 190 160 Q197 137 173 117Z',cream);
  a+=oval(85,149,24,27,'#f5dfc0','stroke="none"')+oval(156,150,24,27,'#fff8ec','stroke="none"');
  a+=oval(66,177,20,13,tan)+oval(104,180,18,12,tan)+oval(141,180,18,12,cream)+oval(178,177,20,13,cream);
  a+=oval(66,177,10,6,'#e8b7b3','stroke-width="1.1"')+oval(178,177,10,6,'#edc2bf','stroke-width="1.1"');
  a+=dot(57,166,1.7,'#f4d8ca','stroke="none"')+dot(65,164,1.7,'#f4d8ca','stroke="none"')+dot(73,166,1.7,'#f4d8ca','stroke="none"');
  a+=dot(170,166,1.7,'#fff7e9','stroke="none"')+dot(178,164,1.7,'#fff7e9','stroke="none"')+dot(186,166,1.7,'#fff7e9','stroke="none"');
  // Touching heads; little plush ears are intentionally visible behind them.
  a+=oval(57,46,17,18,tan)+oval(109,42,16,17,tan)+oval(137,44,16,17,cream)+oval(188,49,17,18,cream);
  a+=oval(57,46,9,10,'#eab8b3','stroke="none"')+oval(109,42,8,9,'#eab8b3','stroke="none"')+oval(137,44,8,9,'#efc7bd','stroke="none"')+oval(188,49,9,10,'#efc7bd','stroke="none"');
  a+=path('M85 38 C63 37 45 51 45 77 C45 102 64 119 89 118 C114 117 130 99 128 75 C126 52 111 39 85 38Z',tan);
  a+=path('M159 41 C134 40 117 55 117 81 C117 106 136 121 162 120 C189 119 205 102 201 78 C199 54 182 42 159 41Z',cream);
  a+=path('M58 63 Q62 50 76 48 M176 51 Q188 54 192 66','none','stroke="#fff3dd" stroke-width="3.6"');
  a+=bearFace(86,79,.81,-8)+bearFace(160,82,.81,8);
  a+=path('M84 42 L85 49 M160 46 L160 52 M83 109 L84 115','none','stroke="#b5847b" stroke-width="1.1" stroke-dasharray="2 3"');
  a+=bow(187,42,.62,18,C.pink);
  // Cozy scarf and ribbon collar hint at a coordinated couple.
  a+=path('M64 114 Q85 127 109 115 L113 124 Q89 137 65 123Z',C.rose,'stroke-width="1.7"');
  a+=path('M101 124 L107 148 L116 141 L110 122Z',C.rose,'stroke-width="1.5"');
  a+=path('M105 134 L111 132 M107 139 L113 137','none','stroke="#f1c8d2" stroke-width="1.1"');
  a+=path('M133 121 Q158 133 181 120 L183 128 Q160 140 131 130Z',C.pink,'stroke-width="1.7"');
  a+=bow(159,133,.30,0,C.rose);
  // Large shared glossy burgundy heart, with both sets of hugging forepaws.
  a+=heart(123,139,1.18,'url(#ayaV2CharactersHeart)',-3);
  a+=path('M133 157 Q138 155 142 150','none','stroke="#dd9ab0" stroke-width="1.2"');
  a+=path('M73 127 C64 120 56 125 61 139 Q68 153 82 151 Q90 149 90 141 Q89 135 73 127Z',tan);
  a+=path('M174 129 C183 122 192 128 186 141 Q180 155 166 153 Q157 151 158 143 Q159 137 174 129Z',cream);
  a+=path('M69 135 L73 141 M73 132 L77 138 M178 137 L174 143 M175 134 L171 140','none','stroke="#b98980" stroke-width="1.1"');
  a+=heart(31,134,.18,C.pink,-16)+dot(208,87,1.7,C.gold,'stroke="none"');
  return group(a);
}
export function characterArt(name) {
  if(name==='tea-couple')return teaCouple();
  if(name==='bouquet-couple')return bouquetCouple();
  if(name==='hugging-bears')return huggingBears();
  throw new Error(`Unknown AYA character illustration: ${name}`);
}
