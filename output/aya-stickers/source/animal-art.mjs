// Original artwork for the AYA romantic sticker collection.
// Each fragment occupies the same 240 x 190 coordinate system.
const ink = '#875064';
const rose = '#922b46';
const cream = '#fff4df';
const blush = '#fbe0e8';
const pink = '#f4afc1';
const tan = '#dbad88';
const path = (d, fill, more = '') => `<path d="${d}" fill="${fill}" ${more}/>`;
const ellipse = (cx, cy, rx, ry, fill, more = '') => `<ellipse cx="${cx}" cy="${cy}" rx="${rx}" ry="${ry}" fill="${fill}" ${more}/>`;
const dot = (cx, cy, r, fill, more = '') => `<circle cx="${cx}" cy="${cy}" r="${r}" fill="${fill}" ${more}/>`;
const heart = (x, y, s = 1, fill = rose, more = '') => `<g transform="translate(${x} ${y}) scale(${s})">${path('M0 5C-1-7-18-9-20 3C-22 15-5 25 0 29C5 25 22 15 20 3C18-9 1-7 0 5Z', fill, more)}</g>`;
const sparkle = (x,y,s=1) => `<g transform="translate(${x} ${y}) scale(${s})" stroke="#bf778d" stroke-width="1.8" fill="#fff0d9">${path('M0-9Q1-1 7 0Q1 1 0 9Q-1 1-7 0Q-1-1 0-9Z','#fff0d9')}</g>`;
const stitches = d => path(d, 'none', 'stroke="#b28083" stroke-width="1.3" stroke-dasharray="2.6 3.6"');
const bearFace = (x, y, scale = 1, sleepy = false) => `<g transform="translate(${x} ${y}) scale(${scale})" stroke-width="1.9">
  ${ellipse(-21,9,10,5.2,'#efacb7','stroke="none"')}${ellipse(21,9,10,5.2,'#efacb7','stroke="none"')}
  ${sleepy ? path('M-19-3Q-14-8-9-3M9-3Q14-8 19-3','none') : dot(-14,-3,3.6,'#603a3c','stroke="none"')+dot(14,-3,3.6,'#603a3c','stroke="none"')+dot(-15.1,-4.2,1.15,'white','stroke="none"')+dot(12.9,-4.2,1.15,'white','stroke="none"')}
  ${ellipse(0,8,13,10,'#fff7e9','stroke="none"')}
  ${path('M-5 4Q0 1 5 4Q5 8 0 10Q-5 8-5 4Z','#704146','stroke-width="1"')}
  ${path('M0 10V13M0 13Q-5 18-9 13M0 13Q5 18 9 13','none','stroke-width="1.5"')}
</g>`;
const bow = (x,y,s=1,angle=0) => `<g transform="translate(${x} ${y}) rotate(${angle}) scale(${s})" stroke-width="1.7">
${path('M-3 0C-24-17-24 10-8 8L0 4L8 8C24 10 24-17 3 0Z',pink)}
${path('M-3 3L-11 20L-2 16L2 20L6 5','#f8c5d4')}
${path('M-7 1L-15-3M7 1L15-3','none','stroke="#ca738f" stroke-width="1.1"')}
${ellipse(0,2,5,5,'#f8b9cb')}
${path('M-16-5Q-20-5-19-1','none','stroke="#fff7f7" stroke-width="2"')}
</g>`;

function teddy() {
  return `<g stroke="${ink}" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round">
    <defs><linearGradient id="ayaTeddyFur" x1="0" y1="0" x2=".8" y2="1"><stop stop-color="#f1cfab"/><stop offset="1" stop-color="#dbad88"/></linearGradient><linearGradient id="ayaTeddyHeart" x1="0" y1="0" x2="1" y2="1"><stop stop-color="#cf5774"/><stop offset="1" stop-color="#922b46"/></linearGradient></defs>
    ${sparkle(45,67,.8)}${sparkle(194,107,.7)}
    ${heart(183,43,.35,pink,'stroke-width="3.5"')}
    ${path('M82 112C66 118 60 143 67 156C77 178 159 183 173 159C183 141 172 119 156 112Z','url(#ayaTeddyFur)')}
    ${ellipse(119,142,30,28,'#fff0da','stroke="none"')}
    ${path('M85 137C70 125 52 138 53 153C54 168 68 177 81 173C94 169 99 150 85 137Z','url(#ayaTeddyFur)')}
    ${path('M154 138C168 127 187 137 187 152C187 168 174 177 160 173C147 169 141 150 154 138Z','url(#ayaTeddyFur)')}
    ${ellipse(72,155,11,13,'#f4c6bf','stroke-width="1.4"')}${ellipse(168,155,11,13,'#f4c6bf','stroke-width="1.4"')}
    ${dot(65,144,2,'#f8dcd2','stroke="none"')}${dot(72,141,2,'#f8dcd2','stroke="none"')}${dot(79,145,2,'#f8dcd2','stroke="none"')}
    ${dot(161,145,2,'#f8dcd2','stroke="none"')}${dot(168,141,2,'#f8dcd2','stroke="none"')}${dot(175,144,2,'#f8dcd2','stroke="none"')}
    ${ellipse(76,43,20,21,'url(#ayaTeddyFur)')}${ellipse(164,43,20,21,'url(#ayaTeddyFur)')}
    ${ellipse(76,44,11,12,'#f2beb8','stroke="none"')}${ellipse(164,44,11,12,'#f2beb8','stroke="none"')}
    ${path('M120 29C91 29 70 43 70 74C69 106 91 119 120 119C149 119 171 106 170 74C170 43 149 29 120 29Z','url(#ayaTeddyFur)')}
    ${path('M84 51Q92 39 108 38','none','stroke="#fff1dd" stroke-width="5"')}
    ${bearFace(120,77,1)}
    ${stitches('M120 34V46M120 106V116')}
    ${bow(163,39,.73,22)}
    <g transform="translate(120 108) scale(1.68 1.5)">${heart(0,0,1,'url(#ayaTeddyHeart)','stroke-width="1.5"')}${path('M-15 1C-14-4-9-4-6-1','none','stroke="#f7c4ce" stroke-width="2.4"')}${path('M7 18L10 15','none','stroke="#f3a9bc" stroke-width="1.6"')}</g>
    ${path('M86 113C68 108 64 121 74 133C80 140 89 140 94 134C100 128 94 118 86 113Z','url(#ayaTeddyFur)')}
    ${path('M154 113C172 108 176 121 166 133C160 140 151 140 146 134C140 128 146 118 154 113Z','url(#ayaTeddyFur)')}
    ${path('M77 122L82 127M79 118L85 124M163 122L158 127M161 118L155 124','none','stroke="#b9857b" stroke-width="1.1"')}
    ${heart(43,123,.22,'#f2b6c8','stroke-width="4"')}
    ${dot(184,82,2.3,'#d99bac','stroke="none"')}${dot(52,98,1.9,'#d99bac','stroke="none"')}
  </g>`;
}

const catFace = (x,y,scale=1) => `<g transform="translate(${x} ${y}) scale(${scale})" stroke-width="1.8">
${ellipse(-18,7,8.5,5,'#f4a9b9','stroke="none"')}${ellipse(18,7,8.5,5,'#f4a9b9','stroke="none"')}
${path('M-19-2Q-14-9-8-2M8-2Q14-9 19-2','none')}
${path('M-3 5Q0 3 3 5L0 9Z','#9d5568','stroke-width="1"')}
${path('M0 9Q-4 15-8 10M0 9Q4 15 8 10','none','stroke-width="1.3"')}
${path('M-26 5L-36 2M-26 10L-35 12M26 5L36 2M26 10L35 12','none','stroke-width="1.2"')}
</g>`;

function cats() {
  return `<g stroke="${ink}" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round">
    <defs><linearGradient id="ayaCatPink" x1="0" y1="0" x2=".5" y2="1"><stop stop-color="#fbe0e8"/><stop offset="1" stop-color="#efb5c7"/></linearGradient><linearGradient id="ayaCatCream" x1="0" y1="0" x2=".7" y2="1"><stop stop-color="#fff9ed"/><stop offset="1" stop-color="#f1dbbf"/></linearGradient></defs>
    ${heart(119,20,.4,'#c44e6e','stroke-width="3.5"')}${sparkle(34,91,.63)}${sparkle(207,51,.65)}
    ${path('M68 153C39 155 24 139 29 125C33 111 50 112 51 122C52 129 43 131 42 126','none','stroke="#875064" stroke-width="16"')}
    ${path('M68 153C39 155 24 139 29 125C33 111 50 112 51 122C52 129 43 131 42 126','none','stroke="#f4e0c8" stroke-width="11"')}
    ${path('M175 156C196 156 213 147 212 133C212 122 202 117 194 122C188 126 192 135 198 132','none','stroke="#875064" stroke-width="16"')}
    ${path('M175 156C196 156 213 147 212 133C212 122 202 117 194 122C188 126 192 135 198 132','none','stroke="#efb5c7" stroke-width="11"')}
    ${path('M73 100C54 116 52 143 62 158C73 176 112 174 124 157C132 142 124 115 110 103Z','url(#ayaCatCream)')}
    ${path('M139 104C122 115 115 142 125 157C136 174 176 174 186 158C196 142 187 115 171 103Z','url(#ayaCatPink)')}
    ${ellipse(91,140,20,23,'#fffaf0','stroke="none"')}${ellipse(155,141,20,23,'#fce8ef','stroke="none"')}
    ${path('M51 68L54 34Q55 28 61 32L83 48Q95 43 108 48L122 38Q127 34 128 42L130 75C136 95 122 112 96 115C70 117 48 101 51 78Z','url(#ayaCatCream)')}
    ${path('M57 59L59 39L75 51Z','#edb6b5','stroke="none"')}
    ${path('M115 52L123 44L125 63Z','#edb6b5','stroke="none"')}
    ${path('M120 73L127 43Q130 36 135 41L151 55Q165 49 178 52L195 38Q200 33 201 42L199 78C205 99 186 117 158 118C133 118 116 100 120 73Z','url(#ayaCatPink)')}
    ${path('M128 65L132 47L143 58Z','#e991ac','stroke="none"')}${path('M183 58L195 46L194 68Z','#e991ac','stroke="none"')}
    ${path('M78 49L82 59M89 47L92 58M100 49L101 58','none','stroke="#dabd9e" stroke-width="3.4"')}
    ${path('M148 55L151 64M158 52L161 62M169 54L171 62','none','stroke="#da93ae" stroke-width="3.1"')}
    <g transform="rotate(-7 91 81)">${catFace(91,81,.9)}</g>
    <g transform="rotate(8 160 84)">${catFace(160,84,.9)}</g>
    ${path('M60 70Q62 64 66 61M183 74Q181 67 177 65','none','stroke="#fffaf5" stroke-width="3.4"')}
    ${path('M72 120C81 114 93 122 103 130C110 136 121 136 128 129C137 119 146 115 154 121C161 127 151 142 138 147C122 154 108 150 94 142C82 135 70 130 72 120Z','url(#ayaCatCream)')}
    ${path('M165 121C158 114 148 121 138 129C130 136 121 138 114 131C105 122 99 120 94 126C90 132 99 144 110 149C128 159 144 153 157 143C165 136 172 128 165 121Z','url(#ayaCatPink)')}
    ${heart(121,119,.48,rose,'stroke-width="3"')}${path('M114 119Q115 115 118 116','none','stroke="#f6c1d2" stroke-width="1.8"')}
    ${ellipse(75,164,14,8,'#fff7e8')}${ellipse(105,164,14,8,'#fff7e8')}${ellipse(143,165,14,8,'#f7cad9')}${ellipse(172,165,14,8,'#f7cad9')}
    ${path('M71 162V165M77 162V165M102 162V165M108 162V165M139 163V166M145 163V166M169 163V166M175 163V166','none','stroke-width="1.1"')}
    ${bow(178,113,.55,-12)}
    ${dot(41,55,2,'#d2a2ae','stroke="none"')}${dot(207,91,2,'#d2a2ae','stroke="none"')}
  </g>`;
}

function bearcouple() {
  return `<g stroke="${ink}" stroke-width="2.35" stroke-linecap="round" stroke-linejoin="round">
    <defs><linearGradient id="ayaCoupleTan" x1="0" y1="0" x2=".6" y2="1"><stop stop-color="#f0cfaa"/><stop offset="1" stop-color="#d7a17d"/></linearGradient><linearGradient id="ayaCoupleCream" x1="0" y1="0" x2=".7" y2="1"><stop stop-color="#fff7e8"/><stop offset="1" stop-color="#eed6b6"/></linearGradient></defs>
    ${heart(120,15,.42,rose,'stroke-width="3.5"')}${heart(39,64,.24,pink,'stroke-width="5"')}${sparkle(204,101,.7)}
    ${path('M68 104C49 117 49 147 58 160C68 174 105 175 116 163C129 148 119 116 107 105Z','url(#ayaCoupleTan)')}
    ${path('M140 105C121 117 114 147 126 161C139 176 176 175 186 160C195 145 187 118 173 107Z','url(#ayaCoupleCream)')}
    ${ellipse(89,143,21,24,'#f7dfc0','stroke="none"')}${ellipse(156,144,21,24,'#fffaf0','stroke="none"')}
    ${ellipse(62,48,17,18,'url(#ayaCoupleTan)')}${ellipse(116,45,17,18,'url(#ayaCoupleTan)')}
    ${ellipse(62,48,9,10,'#eeb8b1','stroke="none"')}${ellipse(116,45,9,10,'#eeb8b1','stroke="none"')}
    ${path('M88 39C65 39 48 52 49 77C50 103 68 116 92 115C117 114 132 99 131 76C129 51 113 39 88 39Z','url(#ayaCoupleTan)')}
    <g transform="rotate(-7 89 79)">${bearFace(89,79,.78,true)}</g>
    ${path('M62 64Q66 53 79 50','none','stroke="#fff0d9" stroke-width="4"')}
    ${ellipse(137,47,17,18,'url(#ayaCoupleCream)')}${ellipse(188,51,17,18,'url(#ayaCoupleCream)')}
    ${ellipse(137,47,9,10,'#f1c0bd','stroke="none"')}${ellipse(188,51,9,10,'#f1c0bd','stroke="none"')}
    ${path('M161 41C137 40 120 54 120 79C119 104 137 117 161 116C187 115 204 100 202 78C200 54 185 42 161 41Z','url(#ayaCoupleCream)')}
    <g transform="rotate(7 161 80)">${bearFace(161,80,.78,true)}</g>
    ${path('M176 50Q187 53 190 62','none','stroke="#fffdfa" stroke-width="4"')}
    ${bow(185,42,.64,19)}
    ${path('M68 111Q86 121 107 109L111 119Q90 130 69 120Z','#c05c79','stroke-width="1.8"')}
    ${path('M99 118L106 143L115 136L110 116Z','#c05c79','stroke-width="1.7"')}
    ${path('M108 132L112 131M106 127L110 126','none','stroke="#e7a5ba" stroke-width="1.1"')}
    ${path('M128 116Q154 128 180 115L188 150Q158 164 125 151Z','#f2bacb','stroke-width="1.9"')}
    ${path('M138 124L133 150M151 128L151 156M166 125L171 153M179 125L184 147','none','stroke="#d28aa3" stroke-width="1.1"')}
    ${path('M72 119C77 110 88 114 99 123C109 132 119 135 132 128C141 123 149 126 149 133C149 143 132 151 120 150C103 150 90 141 80 134C73 129 69 124 72 119Z','url(#ayaCoupleTan)')}
    ${path('M173 121C169 113 159 116 149 124C139 132 128 135 117 129C108 123 101 127 102 134C103 145 119 153 132 151C147 149 159 142 168 135C175 130 177 125 173 121Z','url(#ayaCoupleCream)')}
    ${heart(124,119,.49,'#bd3d60','stroke-width="2.8"')}${path('M117 118Q119 114 121 116','none','stroke="#f3afc3" stroke-width="2"')}
    ${ellipse(72,164,17,10,'url(#ayaCoupleTan)')}${ellipse(106,165,16,9,'url(#ayaCoupleTan)')}${ellipse(141,166,16,9,'url(#ayaCoupleCream)')}${ellipse(177,164,17,10,'url(#ayaCoupleCream)')}
    ${ellipse(72,164,8,5,'#edbdb8','stroke="none"')}${ellipse(177,164,8,5,'#f0c8c6','stroke="none"')}
    ${stitches('M87 44L88 51M161 45V51M63 144L64 152')}
    ${dot(43,110,2,'#d1a0ad','stroke="none"')}${dot(202,71,2.2,'#d1a0ad','stroke="none"')}
  </g>`;
}

export function animalArt(name) {
  if (name === 'teddy') return teddy();
  if (name === 'cats') return cats();
  if (name === 'bearcouple') return bearcouple();
  throw new Error(`Unknown animal artwork: ${name}`);
}
