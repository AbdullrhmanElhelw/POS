// Original Egyptian illustration collection for AYA; transparent 240 x 210 fragments.
const E_INK = '#84334b';
const E_CREAM = '#fff3df';
const E_PINK = '#f4b9ca';
const E_ROSE = '#c87790';
const E_SAGE = '#9da58a';
const E_WATER = '#a9bec5';
const ep = (d,fill='none',extra='') => `<path d="${d}" fill="${fill}" ${extra}/>`;
const ee = (x,y,rx,ry,fill,extra='') => `<ellipse cx="${x}" cy="${y}" rx="${rx}" ry="${ry}" fill="${fill}" ${extra}/>`;
const ec = (x,y,r,fill,extra='') => `<circle cx="${x}" cy="${y}" r="${r}" fill="${fill}" ${extra}/>`;
const eh = (x,y,s=1,fill=E_ROSE,extra='') => `<g transform="translate(${x} ${y}) scale(${s})">${ep('M0 4C-1-6-16-8-18 3C-20 14-5 24 0 28C5 24 20 14 18 3C16-8 1-6 0 4Z',fill,extra)}</g>`;
const es = (x,y,s=1) => `<g transform="translate(${x} ${y}) scale(${s})">${ep('M0-7Q1-1 6 0Q1 1 0 7Q-1 1-6 0Q-1-1 0-7Z',E_CREAM,'stroke-width="1.6"')}</g>`;
const leaf = (x,y,s=1,rot=0) => `<g transform="translate(${x} ${y}) rotate(${rot}) scale(${s})">${ep('M0 0C-14-17-9-28 0-34C12-25 13-13 0 0Z',E_SAGE,'stroke-width="1.4"')}${ep('M0-2V-29M0-8L-6-13M0-14L6-20M0-21L-4-25','none','stroke="#6f806b" stroke-width=".9"')}</g>`;
const wrap = body => `<g stroke="${E_INK}" stroke-width="2.35" stroke-linecap="round" stroke-linejoin="round">${body}</g>`;

function teaGlass(x,y,s=1,id='tea',heart=true) {
  return `<g transform="translate(${x} ${y}) scale(${s})">
    <defs><linearGradient id="${id}Liquid" x1="0" y1="0" x2=".75" y2="1"><stop stop-color="#e4a260"/><stop offset=".45" stop-color="#be653e"/><stop offset="1" stop-color="#9d3f35"/></linearGradient><linearGradient id="${id}Saucer" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#fffafa"/><stop offset=".45" stop-color="#e7dddc"/><stop offset="1" stop-color="#d3c6c9"/></linearGradient></defs>
    ${ee(0,87,43,10,`url(#${id}Saucer)`,'stroke-width="1.7"')}
    ${ee(0,86,31,5.4,'#efdfdc','stroke="#b7969e" stroke-width="1"')}
    ${ep('M-30 87Q-15 93 3 92','none','stroke="white" stroke-width="2"')}
    ${ep('M-25 7L-21 77Q-20 84 0 84Q20 84 21 77L25 7Z','#fff9ef','fill-opacity=".8" stroke-width="1.85"')}
    ${ep('M-23 28L-20 75Q-19 80 0 80Q19 80 20 75L23 28Z',`url(#${id}Liquid)`,'stroke="none"')}
    ${ee(0,28,23,5.2,'#c37b49','stroke="#a65b42" stroke-width="1.1"')}
    ${ep('M-20 29Q-7 24 9 27','none','stroke="#edb776" stroke-width="1.2"')}
    ${ep('M-25 7L-21 77Q-20 84 0 84Q20 84 21 77L25 7','none','stroke-width="1.85"')}
    ${ee(0,7,25,5.8,'#fff9ee','fill-opacity=".7" stroke-width="1.8"')}
    ${ep('M-19 6Q-5 2 12 5','none','stroke="white" stroke-width="2"')}
    ${ep('M-17 18L-15 60M-14 68L-14 72M17 34L15 68','none','stroke="#fff6e8" stroke-width="2.7" opacity=".84"')}
    ${ep('M-16 78Q0 83 16 78','none','stroke="#f5e4d3" stroke-width="1.25"')}
    ${heart?eh(2,47,.25,'#f7bec7','stroke-width="3"'):''}
  </g>`;
}

function teaPair() {
  return wrap(`
    ${es(36,66,.7)}${es(202,107,.65)}
    ${ep('M65 50C52 40 74 33 63 20M164 49C151 39 172 33 163 21','none','stroke="#d5a2b2" stroke-width="2"')}
    ${ep('M81 49C72 41 87 35 82 29M180 50C171 42 185 35 181 28','none','stroke="#ead0d7" stroke-width="1.5"')}
    ${teaGlass(73,68,1,'ayaTeaLeft',true)}
    ${teaGlass(164,73,1,'ayaTeaRight',true)}
    ${eh(120,64,.45,'#c76a86','stroke-width="3.3"')}
    ${ep('M114 64Q115 60 118 61','none','stroke="#ffe7ed" stroke-width="1.7"')}
    <g transform="rotate(-21 191 169)">${ep('M188 171L208 178','none','stroke="#9e7b88" stroke-width="4"')}${ep('M188 171L208 178','none','stroke="#eee6e7" stroke-width="2"')}${ee(183,169,8,4.2,'#e9dfe0','stroke="#9e7b88" stroke-width="1.3"')}${ep('M178 168Q181 166 185 168','none','stroke="white" stroke-width="1.2"')}</g>
    ${ep('M35 181Q58 175 80 182','none','stroke="#9da58a" stroke-width="1.5"')}
    ${leaf(51,179,.43,-45)}${leaf(56,180,.43,38)}
    ${ec(207,54,1.8,'#d29bad','stroke="none"')}${ec(27,117,1.7,'#d29bad','stroke="none"')}
  `);
}

function felucca() {
  return wrap(`
    <defs><linearGradient id="ayaEgyptSail" x1="0" y1="0" x2="1" y2="1"><stop stop-color="#fff9ee"/><stop offset=".6" stop-color="#fff0de"/><stop offset="1" stop-color="#f3c9d1"/></linearGradient><linearGradient id="ayaEgyptHull" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#c58a78"/><stop offset="1" stop-color="#9f615b"/></linearGradient></defs>
    ${es(44,59,.8)}${es(207,87,.6)}
    ${ep('M145 135L150 34','none','stroke="#81524e" stroke-width="4.4"')}
    ${ep('M74 52L176 19L143 134Z','url(#ayaEgyptSail)','stroke-width="2"')}
    ${ep('M77 54L142 130L172 24','none','stroke="#e4b6bc" stroke-width="1.1"')}
    ${ep('M94 48L145 112M111 43L151 91M128 37L158 71','none','stroke="#ecd0ca" stroke-width=".9"')}
    ${ep('M77 54Q106 58 143 134Q139 95 132 33Z','#f4ced4','fill-opacity=".55" stroke="none"')}
    ${ep('M79 52Q104 55 125 85','none','stroke="#fffefa" stroke-width="3"')}
    ${ep('M70 52L179 17','none','stroke="#81524e" stroke-width="3.4"')}
    ${ep('M71 51L49 145M176 22L196 141','none','stroke="#ab8d86" stroke-width="1"')}
    ${eh(127,58,.43,'#c66f8c','stroke-width="2.7"')}${ep('M121 58Q122 55 124 56','none','stroke="#ffe9ed" stroke-width="1.5"')}
    ${ep('M42 140Q107 151 206 137Q196 160 174 166L76 165Q54 157 42 140Z','url(#ayaEgyptHull)')}
    ${ep('M43 140Q123 146 206 137','none','stroke="#f3c0aa" stroke-width="4"')}
    ${ep('M56 148Q126 157 195 145M66 157Q126 165 183 156','none','stroke="#e3b29b" stroke-width="1.2"')}
    ${ep('M85 145L81 161M117 148L117 163M151 147L154 161M179 143L185 154','none','stroke="#8a504f" stroke-width="1"')}
    ${ep('M46 143L38 164M39 160L32 165','none','stroke="#8c5c56" stroke-width="2.2"')}
    ${ep('M60 174Q77 170 95 173M105 177Q126 171 148 175M161 172Q180 168 198 172M38 183Q63 177 87 182M99 188Q125 182 151 186M170 183Q189 179 209 182','none','stroke="#a9bec5" stroke-width="2"')}
    ${ep('M79 177L87 177M140 181L149 181M177 176L183 176','none','stroke="#d8e2e3" stroke-width="1.4"')}
    ${ec(202,47,1.9,'#d6a3b2','stroke="none"')}
  `);
}

function palm(x,y,s=1,lean=0) {
  return `<g transform="translate(${x} ${y}) rotate(${lean}) scale(${s})">
    ${ep('M-3 0Q3-27 2-60L8-60Q13-28 5 0Z','#c39a86','stroke-width="1.5"')}
    ${ep('M0-9L6-12M2-21L8-24M3-33L9-36M3-45L9-48','none','stroke="#9e7c71" stroke-width="1"')}
    ${ep('M5-60C-11-78-27-79-39-65C-20-69-10-61 5-60Z',E_SAGE,'stroke-width="1.3"')}
    ${ep('M5-60C-16-64-30-54-29-40C-18-53-6-56 5-60Z',E_SAGE,'stroke-width="1.3"')}
    ${ep('M5-60C-2-83 9-94 21-94C12-81 13-71 5-60Z',E_SAGE,'stroke-width="1.3"')}
    ${ep('M5-60C15-82 34-83 46-72C30-72 18-64 5-60Z',E_SAGE,'stroke-width="1.3"')}
    ${ep('M5-60C27-65 42-54 41-41C28-54 18-57 5-60Z',E_SAGE,'stroke-width="1.3"')}
    ${ep('M5-60C19-57 24-46 19-35C17-46 11-52 5-60Z',E_SAGE,'stroke-width="1.3"')}
    ${ep('M4-62L-26-67M6-63L17-86M9-62L34-73M10-59L32-47','none','stroke="#78896f" stroke-width=".85"')}
    ${ec(2,-57,3.3,'#b78371','stroke-width="1"')}${ec(8,-55,3,'#b78371','stroke-width="1"')}
  </g>`;
}

function nileNight() {
  return wrap(`
    ${ep('M146 20C135 25 132 38 137 49C142 61 156 65 168 59C160 72 140 75 128 64C116 52 118 32 132 23Q139 20 146 20Z',E_CREAM,'stroke-width="2"')}
    ${ep('M127 38Q124 50 132 60','none','stroke="#fffdf8" stroke-width="3"')}
    ${eh(173,38,.24,E_PINK,'stroke-width="4"')}
    ${es(195,72,.72)}${es(99,33,.62)}${es(171,94,.48)}
    ${ec(76,49,1.6,'#d5a3b0','stroke="none"')}${ec(199,33,1.5,'#d5a3b0','stroke="none"')}${ec(110,79,1.5,'#d5a3b0','stroke="none"')}
    ${ep('M25 133Q47 119 69 126Q89 116 110 126Q125 130 140 128L151 136Q113 145 81 140Q51 143 25 133Z','#d9c7ba','stroke-width="1.65"')}
    ${palm(58,130,.78,-12)}${palm(93,129,.53,9)}
    ${ep('M35 131Q46 125 56 130M76 130Q91 123 104 129','none','stroke="#a1aa90" stroke-width="2.2"')}
    <g transform="translate(165 91) scale(.65)">
      ${ep('M0 65L3 0','none','stroke="#9e7278" stroke-width="2.7"')}
      ${ep('M-29 17L28-1L2 63Z','#f3d6d8','stroke-width="1.7"')}
      ${ep('M-27 18Q-9 25 2 61','none','stroke="#fff9ed" stroke-width="1.5"')}
      ${ep('M-31 17L30-2','none','stroke="#9e7278" stroke-width="2.6"')}
      ${ep('M-47 62Q0 69 47 60Q36 77 18 78L-22 78Q-36 75-47 62Z','#b27d7c','stroke-width="1.8"')}
      ${ep('M-39 65Q0 71 39 64','none','stroke="#e6b6a8" stroke-width="1.5"')}
    </g>
    ${ep('M27 148Q44 144 61 148M75 149Q94 144 114 149M127 148Q147 144 166 148M184 149L206 147M40 161Q63 154 87 160M101 162Q124 155 148 160M159 161Q183 155 207 160M27 174Q47 169 68 173M81 178Q104 171 126 176M140 175Q164 169 189 173M59 187Q81 182 104 186M119 190Q143 183 167 187','none','stroke="#a9bec5" stroke-width="2.1"')}
    ${ep('M126 140L136 140M120 152L142 152M126 166L141 166M128 180L138 180','none','stroke="#e5c9bc" stroke-width="2.4"')}
    ${ep('M177 153L191 152M175 167L185 166','none','stroke="#cad9dc" stroke-width="1.25"')}
  `);
}

function kettle() {
  return wrap(`
    <defs><linearGradient id="ayaEgyptEnamel" x1="0" y1="0" x2=".85" y2="1"><stop stop-color="#fffaf0"/><stop offset=".6" stop-color="#fff0de"/><stop offset="1" stop-color="#edc6c9"/></linearGradient><linearGradient id="ayaEgyptLid" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#f8cfdb"/><stop offset="1" stop-color="#e39db5"/></linearGradient></defs>
    ${es(33,51,.7)}${es(205,66,.65)}
    ${ep('M72 51C59 40 81 34 70 21M87 50C80 43 91 38 88 31','none','stroke="#d5a2b2" stroke-width="1.7"')}
    ${ep('M146 101C178 83 196 99 190 126C186 146 172 155 154 146L156 132C166 137 174 132 176 121C179 108 171 105 154 117Z','#9b6572','stroke-width="2.2"')}
    ${ep('M157 106Q176 96 182 107','none','stroke="#d8a9b5" stroke-width="2"')}
    ${ep('M74 111C58 112 61 88 34 87L27 98C47 102 41 133 68 143L80 137Z','url(#ayaEgyptEnamel)','stroke-width="2.2"')}
    ${ep('M29 97L35 87','none','stroke="#d0829d" stroke-width="4"')}
    ${ep('M39 97C52 102 48 120 63 130','none','stroke="white" stroke-width="2.4"')}
    ${ep('M81 87C69 101 61 116 65 138C69 163 87 173 115 173C144 173 162 162 165 139C169 117 159 100 148 87Z','url(#ayaEgyptEnamel)')}
    ${ep('M78 99C68 119 68 140 79 153','none','stroke="white" stroke-width="5"')}
    ${ep('M73 153Q112 171 158 152L154 162Q114 181 78 162Z','#ecb5c8','stroke-width="1.6"')}
    ${ep('M83 162Q111 173 149 161','none','stroke="#fff4ed" stroke-width="1.2"')}
    ${ee(115,88,37,8,'#edb2c7','stroke-width="2"')}
    ${ep('M79 86C81 70 96 63 115 63C134 63 148 70 152 86Q116 97 79 86Z','url(#ayaEgyptLid)','stroke-width="2"')}
    ${ep('M87 78Q96 68 108 70','none','stroke="#fff4f2" stroke-width="3"')}
    ${ep('M109 63L110 56L120 56L122 64Z','#9b6572','stroke-width="1.7"')}
    ${ee(115,55,9,5,'#ad7985','stroke-width="1.7"')}${ep('M111 54L117 53','none','stroke="#e7bfca" stroke-width="1.3"')}
    ${eh(116,111,.65,'#d27695','stroke-width="2.7"')}${ep('M107 111Q109 106 113 107','none','stroke="#fff0f3" stroke-width="2"')}
    ${ep('M95 144Q116 154 138 144','none','stroke="#ead2c4" stroke-width="1.4"')}
    ${teaGlass(184,119,.64,'ayaKettleTea',false)}
    ${ep('M147 183Q172 174 203 183','none','stroke="#8c9678" stroke-width="1.4"')}
    ${leaf(167,180,.52,-50)}${leaf(173,179,.48,36)}${leaf(191,181,.36,65)}
    ${eh(205,89,.22,E_PINK,'stroke-width="4.5"')}
  `);
}

export function egyptArt(name) {
  if(name==='tea-pair') return teaPair();
  if(name==='felucca') return felucca();
  if(name==='nile-night') return nileNight();
  if(name==='kettle') return kettle();
  throw new Error(`Unknown Egyptian artwork: ${name}`);
}
