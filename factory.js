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
  const [station, , traits] = creatures[index];
  document.querySelector(".station").textContent = station;
  document.querySelector("#name").textContent = button.getAttribute("aria-label");
  traits.forEach((label, i) => forms[i].textContent = label);
  showForm(0);
}));
forms.forEach((button, i) => button.addEventListener("click", () => showForm(i)));
const views = {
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
