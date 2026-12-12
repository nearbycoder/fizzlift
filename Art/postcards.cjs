// Six layers of screen-printed scenery for the route, trophies and field guide.
// Run with the same @resvg/resvg-js dependency as marks.cjs.
const { Resvg } = require('@resvg/resvg-js')
const { writeFileSync } = require('node:fs')
const { join } = require('node:path')
let seed=373
const rnd=n=>{seed=seed*16807%2147483647;return Math.floor(seed*n/2147483647)}
const repeat=(n,f)=>Array.from({length:n},(_,i)=>f(i)).join('')
const path=(color,d)=>'<path fill="'+color+'" d="'+d+'"/>'
const disc=(x,y,r,c)=>'<circle cx="'+x+'" cy="'+y+'" r="'+r+'" fill="'+c+'"/>'
const group=(x,y,scale,content)=>'<g transform="translate('+x+' '+y+') scale('+scale+')">'+content+'</g>'
const palettes=[
  ['#637881','#ffb254','#fae2ab','#cf6339','#914836','#503b35','#292a2e','#112329'],
  ['#298986','#e6d577','#fff2bf','#9abb59','#609251','#29675b','#204645','#0e2c31'],
  ['#354779','#68b8ca','#fff2c8','#808ebe','#466c98','#214676','#162f50','#102437'],
  ['#563966','#f39d84','#fff1c7','#b4607e','#844b74','#4a355c','#2e263e','#1d2130'],
  ['#9c4157','#f59463','#ffebac','#d64e5b','#ae3852','#6c334a','#402135','#211f30'],
  ['#35708a','#ffcb62','#fff4d6','#e69247','#bb6237','#755040','#39393c','#192b30']
]
function landscape(k){
 const [zenith,sky,cream,haze,far,mid,near,black]=palettes[k]
 const palm=c=>path(c,'M-6 0Q14-53-3-116Q24-66 8 0Z')+repeat(6,j=>'<g transform="translate(-2 -110) rotate('+(-32+j*46)+')">'+path(c,'M0 0Q24-36 70-4Q49-12 39-5L35-11L35-5L28-3L23-11L24-3Q15-4 0 0')+'</g>')
 const tree=c=>path(c,'M-3 0L-1-42H2L4 0Z')+repeat(8,j=>disc(rnd(42)-20,-35-rnd(24),8+rnd(14),c))
 const spire=c=>path(c,'M-18 0L-14-78L-4-142L15-95L21 0Z')+path(cream,'M-13-83L-4-142L2-80L-3-92L-8-77Z')
 const cap=c=>path(c,'M-7 0Q6-40-3-78L10-78Q19-26 7 0ZM-56-69Q-13-146 56-75Q82-54-56-69')+path(haze,'M-41-70Q12-67 37-68Q21-62-41-70Z')
 const cactus=c=>path(c,'M-7 0V-33Q-32-32-32-52V-70Q-26-78-21-70V-54Q-20-44-7-45V-91Q1-105 7-91V-63Q20-61 21-74V-81Q27-92 32-83V-70Q32-48 7-51V0Z')+disc(0,-96,5,cream)
 const tower=c=>path(c,'M-23 0L-14-75H-20V-82H-14L-9-124H-14V-130H13V-124H9L14-82H21V-75H14L23 0Z')+disc(0,-147,17,c)+disc(0,-147,11,cream)+path(c,'M-1-179H1V-120H-1Z')
 const treeAt=[palm,tree,spire,cap,cactus,tower][k]
 const mill=c=>path(c,'M-15 0L-8-86H8L15 0Z')+disc(0,-84,5,c)+repeat(4,j=>'<g transform="translate(0 -84) rotate('+(16+j*90)+')">'+path(c,'M-2 0V-56H11V-23H3V0Z')+'</g>')
 const airport=c=>path(c,'M-92 0V-39H-72V-68H-66V-41H-61V-54L-41-66V-54L-20-66V-43H-10V-89H-16V-99H18V-89H12V-42H26V-61H44V-46H61V-34H92V0Z')+path(cream,'M-11-96H12V-93H-11Z')+repeat(10,j=>path(sky,'M'+(-80+j*16)+' -27h6v4h-6Z'))
 const ship=group(479,102,.93,path(mid,'M-67-6L-87-28L-82-5L-93 0L-82 5L-87 24L-63 8Q-13 43 54 13Q85-3 52-17Q-10-44-67-6M-33 15L-22 34H14L27 13Z')+path(near,'M-64 6Q-4 39 64 4Q42 16 17 18L12 32H-23L-29 18Z')+path(cream,'M-53-9Q6-39 55-12Q0-30-53-9M-19 25H10V28H-19Z')+repeat(4,j=>path(haze,'M'+(-43+21*j)+' -19q5 17 0 35l3 1q4-17 0-37Z')))
 const sun=disc(745,129,100,cream)+repeat(3,i=>'<circle cx="745" cy="129" r="'+(106+i*7)+'" fill="none" stroke="'+cream+'" opacity=".3" stroke-width="2"/>')
 const layers=[haze,far,mid,near,black].map((c,l)=>{
   const offset=[177,214,249,290,333][l],amp=[54,42,30,23,12][l]
   let ridge='M-50 360',props=''
   for(let x=-32;x<1090;x+=16){
     const y=Math.round(offset-Math.sin(x*.016+k+l*2)*amp*.42-rnd(amp*.47)-Math.cos(x*.007+k+l)*amp*.42)
     ridge+='L'+x+' '+y
     if(l>0 && rnd(100)<[0,19,36,32,18][l] && (x<448 || x>585))props+=group(x,y+8,.096+.032*l+rnd(30)*.008,treeAt(c))
   }
   if(l===1) props+=group(247,210,.91,mill(far))+group(313,224,.58,mill(far))
   if(l===2) props+=group(800,238,.93,airport(mid))+group(906,244,.66,airport(mid))+group(709,243,.81,treeAt(mid))
   if(l===3) props+=group(118,289,1.6,treeAt(near))+group(969,317,1.47,treeAt(near))
   if(l===4) props+=group(22,365,1.83,treeAt(black))+group(1022,367,1.71,treeAt(black))
   return props+path(c,ridge+'V360Z')
 }).join('')
 return '<defs><clipPath id="box'+k+'"><rect width="1024" height="336"/></clipPath><linearGradient x2="0" y2="1" id="sky'+k+'"><stop stop-color="'+zenith+'"/><stop offset=".64" stop-color="'+sky+'"/></linearGradient></defs><g transform="translate(0 '+k*336+')" clip-path="url(#box'+k+')">'+path('url(#sky'+k+')','M0 0H1024V336H0Z')+sun+
   '<g opacity=".59">'+repeat(15,i=>group(rnd(1100)-125,rnd(148)+14,.5+rnd(70)*.01,path(cream,'M0 0L22-3Q26-12 38-10Q56-38 84-13Q109-17 115-5L161 0Z')))+'</g>'+ship+repeat(7,i=>group(514+rnd(165),10+rnd(115),.4+rnd(55)*.01,path(near,'M-16-4Q-3-3 0 2Q3-6 15-8L0 6Z')))+layers+
   '<g fill="'+cream+'" opacity=".16">'+repeat(2500,i=>'<rect x="'+rnd(1024)+'" y="'+rnd(336)+'" width="'+(rnd(3)+1)+'" height="1"/>')+'</g></g>'
}
const svg='<svg xmlns="http://www.w3.org/2000/svg" width="1024" height="2048">'+repeat(6,landscape)+'</svg>'
writeFileSync(join(__dirname,'../Game/Assets/Resources/Stops.png'),new Resvg(svg).render().asPng())
