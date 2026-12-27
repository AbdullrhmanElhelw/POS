import fs from 'node:fs/promises';
import path from 'node:path';
import { animalArt } from './animal-art.mjs';
import { peopleArt } from './people-art.mjs';

// Original illustration and layout source. All coordinates are vector units.
const OUT = path.resolve(import.meta.dirname, '..');
const C = { ink:'#86344f', berry:'#982d4b', pink:'#f5b3c8', blush:'#fce5ed', cream:'#fff4df', rose:'#cf6484', green:'#99a58c', line:'#e8cdd7', white:'#ffffff' };
const p = (d,f=C.berry,attrs='') => `<path d="${d}" fill="${f}" ${attrs}/>`;
const el=(x,y,rx,ry,f,attrs='')=>`<ellipse cx="${x}" cy="${y}" rx="${rx}" ry="${ry}" fill="${f}" ${attrs}/>`;
const circle=(x,y,r,f,attrs='')=>`<circle cx="${x}" cy="${y}" r="${r}" fill="${f}" ${attrs}/>`;
const line=(d,col=C.ink,w=2,attrs='')=>p(d,'none',`stroke="${col}" stroke-width="${w}" ${attrs}`);
const heart=(x,y,s=1,col=C.berry,rot=0)=>`<g transform="translate(${x} ${y}) rotate(${rot}) scale(${s})">${p('M0 9C-19-14-44 1-40 22C-37 42-11 58 0 66C11 58 37 42 40 22C44 1 19-14 0 9Z',col)}${line('M-30 15Q-29 5-20 7','#fff5f8',3.5)}</g>`;
const star=(x,y,s=1,col=C.rose)=>`<g transform="translate(${x} ${y}) scale(${s})">${p('M0-14Q2-2 12 0Q2 2 0 14Q-2 2-12 0Q-2-2 0-14Z',col)}</g>`;
const twinkles=(seed=0)=> star(35,43,.45)+star(209,133,.38)+circle(205,44,1.8,C.pink)+circle(32,133,1.6,C.rose);
const bow=(x,y,s=1,rot=0)=>`<g transform="translate(${x} ${y}) rotate(${rot}) scale(${s})" stroke="${C.ink}" stroke-width="1.8">${p('M-4 1C-36-24-38 14-13 13L0 5L13 13C38 14 36-24 4 1Z',C.pink)}${p('M-8 8L-20 38L-6 32L1 38L7 10',C.pink)}${p('M6 8L14 34L22 27L32 29L15 8',C.blush)}${line('M-10 3L-25-3M10 3L25-3',C.rose,1.4)}${el(0,5,7,7,'#ef9eb9')}${line('M-30-5Q-33 0-28 6','#fff5f8',3)}</g>`;
const rose=(x,y,s=1,rot=0)=>`<g transform="translate(${x} ${y}) rotate(${rot}) scale(${s})" stroke="${C.ink}" stroke-width="1.6">${p('M0 8C-25 12-34-8-19-16C-18-32 3-34 12-21C32-25 37-2 23 8C21 25-2 29-10 15Z','#cb607f')}${p('M0-18C-15-25-23-9-11-1C-13 12 4 16 12 5C24 0 17-16 5-13Z','#ee9fb6')}${p('M-3-8C-13-8-11 5-2 7C8 10 15-2 6-7C1-11-5-5-2 0',C.berry)}${line('M-22-7Q-23 4-14 8','#f5b5c8',2.4)}${line('M10 16Q17 13 20 9','#e98da9',2)}</g>`;
const leaf=(x,y,s=1,r=0)=>`<g transform="translate(${x} ${y}) rotate(${r}) scale(${s})">${p('M0 0Q-24-28-28-8Q-23 9 0 0Z',C.green)}${line('M-2-1L-23-9','#72846b',1.4)}</g>`;
const flower=(x,y,s=1,rot=0)=>`<g transform="translate(${x} ${y}) rotate(${rot}) scale(${s})" stroke="#d58ba6" stroke-width="1.2">${[0,72,144,216,288].map(a=>`<ellipse cx="0" cy="-10" rx="7" ry="11" fill="#f8cedd" transform="rotate(${a})"/>`).join('')}${circle(0,0,6,C.cream)}${circle(-1,-1,1.5,'#d2a67a','stroke="none"')}</g>`;
const text=(str,x,y,size=26,attrs='')=>`<text x="${x}" y="${y}" text-anchor="middle" fill="${C.ink}" font-size="${size}" ${attrs}>${str.replaceAll('&','&amp;').replaceAll('<','&lt;')}</text>`;
const cut=(d,fill=C.blush)=>{
 const pigment=fill===C.blush?'url(#ayaBlushGlaze)':fill===C.cream?'url(#ayaCreamGlaze)':fill;
 return p(d,pigment,`stroke="${C.line}" stroke-width="14"`)+p(d,pigment,'stroke="white" stroke-width="12"');
};
const SHAPES={
 cloud:'M30 45Q24 24 49 23Q57 7 79 18Q97 4 120 18Q145 5 159 20Q184 9 193 30Q219 26 217 48Q235 62 221 81Q238 101 218 115Q226 141 200 145Q189 167 164 156Q143 173 121 159Q99 173 80 157Q55 168 44 146Q19 143 25 120Q6 106 21 87Q8 66 30 45Z',
 oval:'M22 90C22 40 57 18 120 18C183 18 218 40 218 90C218 140 183 162 120 162C57 162 22 140 22 90Z',
 ticket:'M28 38Q28 22 44 22H196Q212 22 212 38V67Q195 75 212 84V96Q195 105 212 113V142Q212 158 196 158H44Q28 158 28 142V113Q45 105 28 96V84Q45 75 28 67Z',
 arch:'M30 153V89Q30 20 120 20Q210 20 210 89V153Z',
 pill:'M26 65Q26 30 61 30H179Q214 30 214 65V119Q214 152 179 152H61Q26 152 26 119Z',
 scallop:'M29 47Q29 28 51 30Q63 11 82 24Q100 8 120 24Q140 8 158 24Q177 11 189 30Q211 28 211 47Q231 59 216 80Q235 99 216 117Q229 139 209 147Q207 168 185 159Q169 177 151 162Q132 177 115 163Q94 178 78 162Q56 174 46 156Q22 158 27 137Q8 124 23 105Q8 88 25 73Q12 54 29 47Z',
 blob:'M27 77C12 43 42 17 75 28C96 6 135 11 154 28C184 15 221 31 211 64C234 89 224 121 202 129C209 158 169 171 146 157C118 177 88 160 77 153C42 169 13 147 27 121C10 107 11 89 27 77Z',
 postcard:'M32 30H208Q215 30 215 37V144Q215 151 208 151H32Q25 151 25 144V37Q25 30 32 30Z',
 heart:'M120 48C89 4 33 20 28 67C22 113 86 149 120 168C154 149 218 113 212 67C207 20 151 4 120 48Z'
};
function panel(shape='cloud',fill=C.blush){return cut(SHAPES[shape],fill);}
function miniFlowers(){return leaf(47,126,.65,23)+flower(40,119,.58)+leaf(198,57,.65,205)+flower(200,47,.55);}
function english(lines,{shape='pill',fill=C.blush,font='script',size=29,decor='heart'}={}) {
 let out=panel(shape,fill);
 const family=font==='script'?'font-family="Romantic, cursive" font-weight="700"':font==='serif'?'font-family="Georgia,serif" font-style="italic"':'font-family="Segoe UI,sans-serif" font-weight="600"';
 const ys=shape==='heart'?[89,122]:lines.length===1?[103]:lines.length===2?[83,115]:[68,98,126];
 out+=lines.map((str,i)=>text(str,120,ys[i],size,family)).join('');
 if(decor==='heart')out+=heart(120,shape==='heart'?52:lines.length===1?50:29,.18,C.rose)+star(42,89,.4)+star(199,89,.4);
 if(decor==='flowers')out+=miniFlowers();
 if(decor==='bow')out+=bow(120,32,.40)+star(43,112,.35)+star(197,112,.35);
 return out;
}
function arabic(str,{shape='cloud',fill=C.blush,size=25,decor='heart'}={}) {
 let out=panel(shape,fill);
 out+=text(str,120,104,size,'font-family="Dubai, Tahoma, sans-serif" font-weight="500" direction="rtl" unicode-bidi="plaintext"');
 if(decor==='heart')out+=heart(120,38,.25,C.rose)+line('M75 127Q120 142 165 127',C.rose,1.3)+circle(68,125,1.8,C.pink)+circle(172,125,1.8,C.pink);
 if(decor==='bow')out+=bow(120,shape==='pill'?47:38,.43)+star(61,126,.28)+star(180,126,.28);
 if(decor==='flowers')out+=miniFlowers();
 if(decor==='moon')out+=moonArt(true);
 return out;
}
function artPanel(art,shape='blob',fill=C.blush){return panel(shape,fill)+`<g transform="translate(26.4 10) scale(.78)">${art}</g>`;}
function envelopes(){
 return `<g stroke="${C.ink}" stroke-width="2.2">${star(38,50,.65)}${star(204,139,.55)}${p('M48 75L121 26L195 75L185 148H55Z','#efadc3')}${p('M60 49L175 42L182 129L67 136Z','#fff9ed')}${line('M79 71L146 66M80 82L160 76M82 93L145 88','#d9a5af',2)}${heart(145,43,.25,C.berry,-10)}${p('M42 77L199 69L205 145Q205 153 195 153L55 162Q45 162 45 152Z','#f6c6d7')}${p('M44 79L125 125L198 71','#f9d6e2')}${line('M47 154L96 114M202 146L152 111','#cc829e',1.6)}${heart(125,109,.38,C.berry)}${line('M56 84L101 109','#fff0f6',3)}${circle(210,65,2.2,C.pink,'stroke="none"')}</g>`;
}
function balloons(){
 return `<g stroke="${C.ink}" stroke-width="1.8">${line('M76 87C68 133 142 129 119 163M166 89C178 125 106 134 119 163M118 64C131 105 108 120 119 163','#ba7c92',1.5)}${heart(76,29,.70,'#f4a8c0',-15)}${heart(167,31,.65,'#bd4268',14)}${heart(120,14,.7,'#f7cbdb',0)}${p('M73 80L68 90L79 89Z','#ef99b4')}${p('M170 81L164 91L175 89Z','#b73a60')}${p('M120 60L114 70H126Z','#f7cbdb')}${bow(119,143,.40,-9)}${star(39,113,.55)}${star(198,111,.45)}${circle(204,39,2,C.pink,'stroke="none"')}</g>`;
}
function coffee(){
 const cup=(x,y,rot,fill)=>`<g transform="translate(${x} ${y}) rotate(${rot})">${el(0,51,35,6,'#eed8da','stroke="none"')}${p('M26-9C57-12 57 27 31 27L29 17C44 17 44-2 29 1Z',fill)}${p('M-31-10L-27 36Q-25 48 0 49Q25 48 27 36L31-10Z',fill)}${el(0,-10,31,10,fill)}${el(0,-10,25,6,'#9d6857','stroke-width="1.5"')}${line('M-19-12Q0-20 18-12','#d9ab8a',2.2)}${heart(0,10,.30,C.berry)}${line('M-20 1L-18 23','#fff8f6',3.5)}${line('M-8-28C-22-44 3-43-6-59M9-29C-4-44 22-43 13-57','#c98da2',2,'stroke-linecap="round"')}</g>`;
 return `<g stroke="${C.ink}" stroke-width="2.1">${cup(72,100,-8,'#fff2df')}${cup(166,101,8,'#f8c4d6')}${heart(122,25,.29,C.rose)}${star(30,46,.50)}${star(208,55,.50)}${bow(121,155,.38)}</g>`;
}
function moonArt(small=false){
 if(small)return `<g transform="translate(0 -2)">${p('M124 29C100 30 102 60 124 61C137 61 143 54 144 47C125 58 112 40 124 29Z',C.rose)}${star(153,33,.30)}${star(96,49,.25)}</g>`;
 return `<g stroke="${C.ink}" stroke-width="2">${p('M123 22C66 16 43 65 62 111C82 159 145 170 178 126C129 147 89 96 123 22Z','#ffe7b3')}${line('M87 43Q65 60 69 83','#fff8e7',4)}${line('M99 103Q105 111 112 105',C.ink,1.9)}${el(106,115,8,4,'#efafb9','stroke="none"')}${p('M115 144Q133 137 150 149Q168 140 180 154Q198 151 199 164H96Q92 149 107 151Z','#fae6ee')}${line('M156 27V48M191 49V75M142 59V74','#c88ea6',1.2)}${star(156,53,.65,'#cf7594')}${star(191,81,.48,'#dd9db6')}${star(143,78,.31,'#d5a772')}${heart(183,110,.22,C.rose,-10)}${circle(182,25,2,C.pink,'stroke="none"')}${circle(212,113,2,C.pink,'stroke="none"')}${star(35,99,.43)}</g>`;
}
function roses(){
 return `<g stroke="${C.ink}" stroke-width="1.8">${line('M83 68L120 152M131 49L121 151M166 73L122 152','#849578',3)}${leaf(105,119,.9,30)}${leaf(140,113,.85,145)}${leaf(102,77,.65,75)}${p('M55 79L121 162L189 79L147 102L121 98L91 103Z','#f9d8e3')}${p('M55 79L121 162L92 103Z','#f4c0d2')}${p('M189 79L121 162L150 103Z','#fff0e3')}${line('M76 91L121 151M171 91L126 145','#e6a8be',1.5)}${rose(84,66,.95,-15)}${rose(127,47,1.02,8)}${rose(164,72,.90,15)}${rose(122,91,.73,-15)}${leaf(64,58,.55,20)}${leaf(182,63,.55,160)}${bow(122,137,.68)}${star(34,119,.45)}${star(203,38,.43)}</g>`;
}
function starLove(){
 return panel('cloud',C.cream)+`<g stroke="${C.ink}" stroke-width="1.8">${p('M120 31L139 67L180 73L150 102L157 144L120 124L83 144L90 102L60 73L101 67Z','#f6c4d4')}${line('M100 76L114 48','#fff4f7',4)}${heart(120,77,.48,C.berry)}${star(43,55,.6)}${star(200,123,.6)}${circle(191,43,2,C.rose,'stroke="none"')}</g>`;
}
function nameRibbon(){
 return panel('oval',C.cream)+`<g transform="translate(21.6 12) scale(.82)"><g stroke="${C.ink}" stroke-width="1.8">${p('M44 65L19 52L27 83L18 111L49 105Z','#e994b2')}${p('M196 65L221 52L213 83L222 111L191 105Z','#e994b2')}${p('M40 60Q120 37 200 60V118Q120 98 40 118Z','#f5bdd1')}${line('M48 68Q120 50 192 68','#fff2f7',2.8)}${line('M48 108Q120 91 192 108','#d584a2',1)}</g>`+text('AYA',120,99,39,'font-family="Georgia,serif" letter-spacing="5" font-weight="700"')+bow(120,133,.45)+star(47,136,.35)+star(193,136,.35)+'</g>';
}
function floralName(){
 return panel('scallop',C.blush)+leaf(51,110,.8,15)+leaf(55,69,.8,50)+leaf(187,109,.8,165)+leaf(185,64,.8,210)+flower(48,88,.75,-10)+flower(189,83,.8,12)+rose(77,139,.45,-12)+rose(161,140,.45,8)+text('آية',120,113,56,'font-family="Dubai,Tahoma,sans-serif" font-weight="700" direction="rtl"')+heart(120,37,.22,C.rose);
}
function hero(){
 const d='M30 40C29 21 54 17 72 27C95 7 135 14 146 29Q179 10 203 30Q237 12 263 31Q295 12 319 31Q356 12 375 32C415 11 454 29 451 62Q475 83 454 104C469 135 438 157 409 145Q379 171 349 151Q316 173 287 153Q250 174 222 154Q188 171 159 151Q123 171 96 150C60 167 27 152 32 126Q9 104 27 85Q10 61 30 40Z';
 return cut(d,C.cream)+`<g transform="translate(245 0)">${heart(0,26,1.82,'#f4abc5')}${line('M-56 44Q-51 28-38 31','#ffeaf2',5)}${text('AYA',0,112,47,'font-family="Georgia,serif" font-weight="700" letter-spacing="4"')}${text('آية',0,147,27,'font-family="Dubai,Tahoma,sans-serif" direction="rtl"')}</g>`+`<g>${rose(64,69,.68,-20)}${leaf(70,101,.9,12)}${flower(90,124,.6)}${bow(398,72,.77,10)}${star(373,121,.6)}${star(121,46,.62)}${heart(130,104,.23,C.rose,-12)}${heart(356,41,.20,C.rose,12)}${star(428,124,.38)}</g>`;
}
const entries=[
 {id:'hero-aya',span:2,art:hero(),phrase:'AYA · آية'},
 {id:'teddy-heart',art:artPanel(animalArt('teddy'),'blob',C.blush)},
 {id:'cuddling-cats',art:artPanel(animalArt('cats'),'cloud',C.cream)},
 {id:'aya-heart',phrase:'Aya ❤️',art:panel('heart',C.blush)+text('Aya',110,107,46,'font-family="Romantic,cursive" font-weight="700"')+heart(164,82,.25,C.berry)+star(68,58,.4)+star(169,126,.35)},
 {id:'my-aya',phrase:'My Aya',art:english(['My Aya'],{shape:'oval',fill:C.cream,size:35,decor:'bow'})},
 {id:'aya-my-love',phrase:'Aya, My Love',art:english(['Aya,','My Love'],{shape:'cloud',size:30,decor:'flowers'})},
 {id:'arabic-love-aya',phrase:'بحبك يا آية',art:arabic('بحبك يا آية',{shape:'pill',fill:'#f7cddd',size:29,decor:'bow'})},
 {id:'boy-girl-roses',art:artPanel(peopleArt('bouquet'),'arch',C.cream)},
 {id:'favorite-person',phrase:'My Favorite Person',art:english(['My Favorite','Person'],{shape:'ticket',size:26,font:'serif',decor:'heart'})},
 {id:'arabic-soul',phrase:'يا آية يا روح قلبي',art:arabic('يا آية يا روح قلبي',{shape:'cloud',fill:C.cream,size:24,decor:'heart'})},
 {id:'love-letters',art:artPanel(envelopes(),'blob',C.blush)},
 {id:'you-are-moon',phrase:'You Are My Moon',art:english(['You Are','My Moon'],{shape:'scallop',fill:C.cream,size:28,font:'serif',decor:'heart'})},
 {id:'moon-stars',art:artPanel(moonArt(),'oval','#fce7ee')},
 {id:'arabic-fate',phrase:'آية أجمل أقداري',art:arabic('آية أجمل أقداري',{shape:'ticket',fill:C.blush,size:25,decor:'flowers'})},
 {id:'flower-girl',art:artPanel(peopleArt('flowergirl'),'arch',C.cream)},
 {id:'couple-hug',art:artPanel(peopleArt('hug'),'cloud',C.blush)},
 {id:'forever-yours',phrase:'Forever Yours',art:english(['Forever','Yours'],{shape:'heart',fill:'#f8cbdc',size:31,font:'script',decor:'heart'})},
 {id:'arabic-heart-piece',phrase:'إنتِ حتة من قلبي',art:arabic('إنتِ حتة من قلبي',{shape:'oval',fill:C.cream,size:25,decor:'heart'})},
 {id:'coffee-for-two',art:artPanel(coffee(),'blob','#fce5ec')},
 {id:'ayas-world',phrase:"Aya's World",art:english(["Aya's",'World'],{shape:'scallop',fill:C.blush,size:32,font:'serif',decor:'bow'})},
 {id:'heart-balloons',art:artPanel(balloons(),'arch',C.cream)},
 {id:'arabic-lucky',phrase:'يا بختي بيكي',art:arabic('يا بختي بيكي',{shape:'pill',fill:'#f5c3d5',size:28,decor:'heart'})},
 {id:'rose-bouquet',art:artPanel(roses(),'blob',C.cream)},
 {id:'a-plus-a',phrase:'A + A = ❤️',art:panel('ticket',C.cream)+text('A + A =',103,109,30,'font-family="Georgia,serif" font-style="italic"')+heart(181,81,.34,C.berry)+bow(119,35,.42)+star(62,129,.28)+star(177,129,.28)},
 {id:'bear-couple',art:artPanel(animalArt('bearcouple'),'cloud',C.blush)},
 {id:'arabic-smile',phrase:'ضحكتك دنيتي',art:arabic('ضحكتك دنيتي',{shape:'scallop',fill:C.cream,size:28,decor:'bow'})},
 {id:'aya-ribbon',art:nameRibbon(),phrase:'AYA'},
 {id:'arabic-moon',phrase:'إنتِ قمري',art:arabic('إنتِ قمري',{shape:'oval',fill:'#f6d0df',size:30,decor:'moon'})},
 {id:'love-star',art:starLove()},
 {id:'arabic-all-love',phrase:'كل الحب ليكي',art:arabic('كل الحب ليكي',{shape:'cloud',fill:C.cream,size:27,decor:'flowers'})},
 {id:'aya-floral-name',art:floralName(),phrase:'آية'}
];
let col=0,row=0;
const layout=[];
const rendered=entries.map((entry,i)=>{
 const span=entry.span||1; if(col+span>4){row++;col=0;}
 const x=65+col*500; const y=65+row*358.125; const w=470+(span-1)*500; const h=333.125;
 const vbw=span===2?480:240;
 layout.push({number:i+1,id:entry.id,phrase:entry.phrase||null,x_mm:x/10,y_mm:y/10,width_mm:w/10,height_mm:h/10});
 const result=`<svg class="sticker" data-sticker="${entry.id}" x="${x}" y="${y}" width="${w}" height="${h}" viewBox="0 0 ${vbw} 180" overflow="visible"><title>${entry.phrase||entry.id}</title><g stroke-linecap="round" stroke-linejoin="round">${entry.art}</g></svg>`;
 col+=span; if(col===4){col=0;row++;} return result;
}).join('\n');
const fonts=`@font-face{font-family:Romantic;src:url('file:///C:/Windows/Fonts/segoescb.ttf')} @font-face{font-family:Dubai;src:url('file:///C:/Windows/Fonts/DUBAI-MEDIUM.TTF');font-weight:500} @font-face{font-family:Dubai;src:url('file:///C:/Windows/Fonts/DUBAI-BOLD.TTF');font-weight:700}`;
const svg=`<svg xmlns="http://www.w3.org/2000/svg" width="210mm" height="297mm" viewBox="0 0 2100 2970" style="background:white" role="img" aria-label="31 romantic personalized AYA and آية die-cut stickers"><defs><style>${fonts}</style><linearGradient id="ayaBlushGlaze" x1="0" y1="0" x2="0.2" y2="1"><stop stop-color="#ffeff5"/><stop offset=".38" stop-color="#fce5ed"/><stop offset="1" stop-color="#f7d5e3"/></linearGradient><linearGradient id="ayaCreamGlaze" x1="0" y1="0" x2="0.15" y2="1"><stop stop-color="#fffaf0"/><stop offset=".5" stop-color="#fff4df"/><stop offset="1" stop-color="#f9edda"/></linearGradient></defs><rect width="2100" height="2970" fill="white"/>${rendered}</svg>`;
const html=`<!doctype html><html lang="en"><head><meta charset="UTF-8"><title>AYA · Romantic Sticker Collection</title><style>@page{size:A4 portrait;margin:0} *{box-sizing:border-box}html,body{margin:0;padding:0;background:white}body{width:210mm;height:297mm}body>svg{display:block;width:210mm;height:297mm;print-color-adjust:exact;-webkit-print-color-adjust:exact}</style></head><body>${svg}</body></html>`;
await fs.mkdir(OUT,{recursive:true});
await fs.writeFile(path.join(OUT,'source','aya-sticker-sheet.html'),html);
await fs.writeFile(path.join(OUT,'source','aya-sticker-sheet.svg'),svg);
await fs.writeFile(path.join(OUT,'source','sticker-manifest.json'),JSON.stringify({page_mm:[210,297],dpi:300,count:entries.length,layout},null,2));
console.log(JSON.stringify({out:OUT,count:entries.length,rows:row}));
