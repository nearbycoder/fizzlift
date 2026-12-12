// Original pictograms on a 32-unit grid. The first two rows follow Run.Gear.
// npm install --no-save @resvg/resvg-js@2.6.2
const {Resvg} = require('@resvg/resvg-js')
const {writeFileSync} = require('node:fs')
const {join} = require('node:path')
const marks = [
  // Thump, ricochet, vortex, flask, rollers, twin taps, skates, bee crew
  'M7 25v-4l-3-5V8l5-2 5-1 5 1 5 2v7h-9l-4 3m13-6h4v7l-5 5v4H8v-4h15M9 7v6m5-7v6m5-5v5',
  'M5 25L16 5l6 15 6-8M19 10l9-1 1 8M3 28h9M4 5h14',
  'M28 16A12 12 0 1 1 10 5M16 3c14 0 13 20 1 20-9 0-10-13-2-13 6 0 6 8 1 7',
  'M11 4h10m-8 1v7L5 25q-1 3 3 3h16q4 0 3-3l-8-13V5M9 19c5-3 8 3 14-1m-9 5h.1m5 1h.1',
  'M3 5h26M3 27h26M15 16a6 6 0 1 0-12 0 6 6 0 1 0 12 0M29 16a6 6 0 1 0-12 0 6 6 0 1 0 12 0M9 15v2m14-2v2',
  'M6 5h20v6h-7v5h6v4m-12-9v5H7v4m3 6a3 3 0 1 1-6 0l3-4zm18 0a3 3 0 1 1-6 0l3-4z',
  'M3 8h8M3 13h6M3 18h5m6-13h6v7l8 5v4H10zM10 26h.1m7 0h.1m7 0h.1M13 15h6',
  'M12 14C-5 13 6-3 13 12m7 2C37 13 26-3 19 12M8 13h16v9l-8 6-8-6zM8 18h16m-15 5h14',
  // Freight, presses, overtime, chutes, spring, toss, pallet, popper
  'M7 20h18a4 4 0 0 1 0 8H7a4 4 0 0 1 0-8M7 24h.1m9 0h.1m9 0h.1M10 16V5h12v11zm6-10v4',
  'M5 27V5h22v22M3 27h26M11 6v6h10V6m-5 6v6m-6 0h12M11 23h10',
  'M16 7a11 11 0 1 1-11 11A11 11 0 0 1 16 7m0-4v3m-4-3h8M16 13v10m-5-5h10',
  'M4 7h24L19 20v7l-6 2v-9zM9 3h14M9 14h14',
  'M7 5h18L7 11l18 4-18 5 18 5H7',
  'M4 24Q12-9 27 16m-1-8 2 10-9-1M2 28h8m9-5 8 5m0-5-8 5',
  'M4 4h4v20h20M13 20V9h12v11zM8 28h1m14 0h1M19 9v5',
  'M6 15h17v7H6zM3 12v13m9-9v5m6-5v5M25 9l3-3m-1 11h3m-5 8 3 3',
  // Navigation and flight
  'M8 5l19 11L8 27Z',
  'M4 6q7-2 12 2 5-4 12-2v20q-6-2-12 1-6-3-12-1zM16 8v18M8 12h4m-4 5h4m8-4h4m-4 5h4',
  'M3 8h10m6 0h10M3 16h16m6 0h4M3 24h4m6 0h16M13 5h6v6h-6zM19 13h6v6h-6zM7 21h6v6H7z',
  'M12 5H5v22h7m15-11H11m10-6 7 6-7 6',
  'M4 25l7-17 5 12L22 6l6 19m-7-19h6M3 28h26',
  'M16 3l12 6v14l-12 6-12-6V9zM4 9l12 7 12-7m-12 7v13M10 6l12 7',
  'M7 16H3a13 13 0 0 1 13-13m9 13h4a13 13 0 0 1-13 13M16 3a13 13 0 0 1 13 13M3 16a13 13 0 0 0 13 13M16 3v4m0 18v4m0-13h.1',
  'M4 9l7 7 5-11 5 11 7-7-3 14H7zM8 27h16',
  // Economy and actions
  'M28 16a12 12 0 1 1-24 0 12 12 0 1 1 24 0M20 11h-6a3 3 0 0 0 0 5h4a3 3 0 0 1 0 6h-6m4-14v3m0 11v2',
  'M11 4h10m-8 1v5q-5 4-5 9v8h16v-8q0-5-5-9V5M8 17h16M8 23h16',
  'M15 3L6 18h9l-1 11 12-16h-9l3-10z',
  'M6 13h20l2 15H4zM11 13V9a5 5 0 0 1 10 0v4M11 19v-3m10 3v-3',
  'M12 13V9a4 4 0 0 1 8 0v4M6 13h20v14H6zm10 5v4',
  'M4 16l8 8L28 7',
  'M12 7l9 9-9 9',
  'M20 7l-9 9 9 9',
  // Time, prizes and controls
  'M22 16a6 6 0 1 1-12 0 6 6 0 1 1 12 0M16 3v3m0 20v3M3 16h3m20 0h3M7 7l2 2m14 14 2 2M7 25l2-2M23 9l2-2',
  'M14 4a12 12 0 1 0 14 14A11 11 0 0 1 14 4M24 5v6m-3-3h6',
  'M16 3l4 8 9 1-6.5 6.5 1.5 9-8-4.5-8 4.5 1.5-9L3 12l9-1z',
  'M4 12l10-9 9 2 5 7-1 9-6 2v5H11v-5l-6-2zM10 15l3 2m9-2-3 2m-3 9v2',
  'M13 11l3-3a7 7 0 0 1 10 10l-5 4M19 21l-3 3A7 7 0 0 1 6 14l5-4m0 11 10-10',
  'M3 16l8-8m-8 8 8 8m-8-8h25',
  'M6 14l10-9 10 9M6 23l10-9 10 9M8 28h16',
  'M10 5v22m12-22v22M7 5v22m12-22v22',
  // Factory, guide, trophy
  'M3 22V10h6v5l7-5v5l7-5V4h4l2 23H3zM8 21h1m6 0h1m6 0h1',
  'M5 5h22v22H5zM10 11h12M10 16h12m-12 5h7',
  'M9 4h14v9a7 7 0 1 1-14 0zM9 8H4q0 9 6 9m13-9h5q0 9-6 9m-6 4v6m-6 1h12',
  'M4 18V9h24v9M4 18h5m14 0h5M9 18l2 10h10l2-10M16 5v13m-4-4 4 4 4-4',
  'M2 15L16 4l14 11M6 13v15h7v-9h6v9h7V13',
  'M6 5h20v22H6zM10 10h12m-12 6h8m-8 6h6',
  'M8 9a10 10 0 1 1-3 8M4 4v8h9',
  'M16 3l3 9 9 4-9 3-3 10-3-10-9-3 9-4z',
]
const svg='<svg xmlns="http://www.w3.org/2000/svg" width="1024" height="1024" viewBox="0 0 256 256" fill="none" stroke="white" stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5">'+
 marks.map((d,i)=>'<path transform="translate('+i%8*32+' '+Math.floor(i/8)*32+')" d="'+d+'"/>').join('')+'</svg>'
writeFileSync(join(__dirname,'../Game/Assets/Resources/Marks.png'),new Resvg(svg).render().asPng())
