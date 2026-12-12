const creatures = [
  ["Tangerine Pier", document.querySelector("#note").textContent, ["Orchard crab","Peelback","Thorn claw","Boss · Big Zest"]],
  ["Lime Lagoon", "A sliced-lime throat sits between its spring-loaded haunches. When a Limeling folds its legs, cut across the leap.", ["Reed hopper","Fan cheek","Lantern frog","Boss · The Sour Baron"]],
  ["Bluebell Bluffs", "A crown of sepals and two membrane wings. Bluebats circle inward, so look above the pack before you trigger a burst.", ["Cave glider","Split wing","Moon spot","Boss · Admiral Blue"]],
  ["Plum Hollow", "Look for the low head and the split down its back. When a Plumkin drops its tusks, step out of the charge and turn.", ["Orchard boar","Curl horn","Razorback","Boss · Count Pulp"]],
  ["Pitaya Peaks", "Pale seed plates hide behind a pair of folding sickles. The blades open just before the mantis accelerates.", ["Seed mantis","Sunburst","Twin sickle","Boss · Madame Thorn"]],
  ["Solar Summit", "A heavy diamond rind protects six amber eyes. Watch the shoulders. When they lift, this brute is about to reverse course.", ["Rind guardian","Pike shoulder","Gold plume","Boss · King Bristle"]]
];
const impacts = [
  "The shell splits along the segments. A claw spins loose and the spray spreads low across the floor.",
  "Two jets rise above the back legs. Look for the sliced lime and the curled tongue in the split rind.",
  "The wings flick juice to both sides. Bluebat leaves a dark purple stain beneath the torn membrane.",
  "The stone pushes a second wave straight ahead. A broken tusk lands beside the heavy snout.",
  "A ring of black seeds and pink bracts bursts out around the pale core.",
  "A column of red juice shoots up through the armor. Shards of diamond rind fall around the crown."
];
const species = [...document.querySelectorAll(".cast button")];
const forms = [...document.querySelectorAll(".forms button")];
const angles = [...document.querySelectorAll(".angles button")];
const portrait = document.querySelector("#portrait");
let chosen = 0;
function select(buttons, index) {
  buttons.forEach((button, i) => button.setAttribute("aria-pressed", String(i === index)));
}
function showForm(index) {
  select(forms, index);
  const hit = index === 4;
  portrait.classList.toggle("impact", hit);
  document.querySelector("#note").textContent = hit ? impacts[chosen] : creatures[chosen][1];
  portrait.src = "art/" + chosen + (index || "") + ".webp";
  portrait.alt = species[chosen].getAttribute("aria-label") + ", " + forms[index].textContent;
}
species.forEach((button, index) => button.addEventListener("click", () => {
  chosen = index;
  select(species, index);
  showArrivals(index);
  const [station, , traits] = creatures[index];
  document.querySelector(".station").textContent = station;
  document.querySelector("#name").textContent = button.getAttribute("aria-label");
  traits.forEach((label, i) => forms[i].textContent = label);
  // Keep the selected form when comparing it across the six species.
  showForm(Math.max(0, forms.findIndex(form => form.getAttribute("aria-pressed") === "true")));
}));
forms.forEach((button, i) => button.addEventListener("click", () => showForm(i)));
const views = {
  Guide: "Pitaya Sunburst specimen, base health and logged kills",
  Settings: "Look sensitivity, field of view, touch controls and fruit gore settings",
  Finale: "The six crowned rivals and the season’s final star count",
  Shop: "Workshop with upgrade ranks, prices and cash needed",
  Atlas: "Sky route with a Bluebat at Bluebell Bluffs",
  Board: "Shift report with flight order progress and a choice of three perks",
  Mode2: "Full gore with a split shell, flying claw and juice on the glove and floor",
  Mode1: "Light gore with a few drops of orange juice",
  Mode0: "Gore off with the shell intact and a clean floor",
  Packed: "Looking down from the sky deck at three operating presses",
  Night: "The illuminated rollers after dark",
  Gauntlet: "Reinforced gloves with a lit Vortex cuff above the intake",
  Popper: "The first Citrus popper with four charge lights",
  Crowd: "A Solar Summit stress test with a full pod and the upgraded popper"
};
const video = document.querySelector("video");
const still = document.querySelector("#still");
angles.forEach((button, i) => button.addEventListener("click", () => {
  select(angles, i);
  video.hidden = !!i;
  still.hidden = !i;
  if (i) {
    video.pause();
    still.src = "art/" + button.dataset.image + ".webp";
    still.alt = views[button.dataset.image];
  }
}));

// Each stop carries its own rotating shipment. These tips match the in-game guide.
const newcomers = [
  [
    ["Zestwing", "The striped abdomen tilts before a flyby. It circles back on the opposite wing. Wait for the hover."],
    ["Rollquat", "An armored kumquat that rolls in a straight line, then coasts. Step across its path as the plates settle."],
    ["Pomelshell", "Eight tentacles pull this pomelo sideways. It backs into its shell before reaching forward again."]
  ],
  [
    ["Kiwi Stilt", "Two long steps and a jab. The beak stays down between strides, so aim where the second step ends."],
    ["Pearsaw", "Watch the forked mandibles. It cuts across your path, pivots, then closes the gap from the side."],
    ["Melonjaw", "The striped back gives away a low ambush. It makes a short rush and turns slowly while its jaws reset."]
  ],
  [
    ["Bramble Ray", "The dark wings bank in a wide spiral. Cut inside the curve when it starts to glide away."],
    ["Currant Coil", "A glowing eye drifts above a curtain of tentacles. It slides one way, doubles back, then dives straight in."],
    ["Frost Grape", "Four glassy wings hold this grape almost still between three quick darts. Follow the last turn."]
  ],
  [
    ["Fig Widow", "Eight legs skitter around you, first one way and then the other. Watch for a short pounce between arcs."],
    ["Damson Ram", "Spiral horns drop before a long charge. Dodge twice. This ram turns for a second rush before it rests."],
    ["Mirecap", "A mangosteen shell hides four heavy feet. It follows your turns until the crown dips for a shove."]
  ],
  [
    ["Lychee Fang", "Follow the hood as it weaves from side to side. When the coils pull back, move across the lunge."],
    ["Cherry Pair", "Two cherries on one stem. They take turns leading a sideways hop and come together for a short rush."],
    ["Rosefin", "The glowing lure bobs above a strawberry jaw. It curves into a bite, then retreats along a straight line."],
    ["Rambutan", "The spines flare on a tight turn. It darts past, circles close and slips away to try the other side."]
  ],
  [
    ["Starskip", "Five golden points mark a stuttering diagonal run. It folds up for a moment after the last skip."],
    ["Cococlaw", "A curled tail rises over the split coconut. It sidesteps with both claws open, then snaps back in."],
    ["Banana Roc", "A fan of yellow wings sweeps across the floor in two long passes. Turn as it banks for the return."],
    ["Durian Rex", "The spiked tail swings as it gathers speed. The first steps track you, but the final sprint goes straight."]
  ],
];

let port = 0;
function showArrivals(index) {
  port = index;
  document.querySelector(".manifest").style.setProperty("--landscape", "url('art/stop" + index + ".webp')");
  document.querySelector("#port").textContent = creatures[index][0];
  document.querySelector("#stop-count").textContent = "0" + (index + 1) + " / 06";
  const list = document.querySelector("#arrivals-list");
  list.style.setProperty("--columns", newcomers[index].length);
  list.replaceChildren(...newcomers[index].map(([name, tip], i) => {
    const card = document.createElement("article");
    const image = document.createElement("img");
    image.alt = name;
    image.src = "art/wild" + index + (4 + i) + ".webp";
    image.width = image.height = 540;
    image.loading = "lazy";
    const heading = document.createElement("h4");
    heading.textContent = name;
    const text = document.createElement("p");
    text.textContent = tip;
    card.append(image, heading, text);
    return card;
  }));
}
document.querySelectorAll(".pager button").forEach(button => {
  button.addEventListener("click", () => {
    showArrivals((port + Number(button.dataset.step) + newcomers.length) % newcomers.length);
  });
});
showArrivals(chosen);
