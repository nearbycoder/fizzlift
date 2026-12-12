const creatures = [
  ["Tangerine Pier", document.querySelector("#note").textContent, ["Orchard crab","Peelback","Thorn claw","Boss · Big Zest"]],
  ["Lime Lagoon", "A sliced-lime throat sits between its spring-loaded haunches. When a Limeling folds its legs, cut across the leap.", ["Reed hopper","Fan cheek","Lantern frog","Boss · The Sour Baron"]],
  ["Bluebell Bluffs", "A crown of sepals and two membrane wings. Bluebats circle inward, so look above the pack before you trigger a burst.", ["Cave glider","Split wing","Moon spot","Boss · Admiral Blue"]],
  ["Plum Hollow", "Look for the low head and the split down its back. When a Plumkin drops its tusks, step out of the charge and turn.", ["Orchard boar","Curl horn","Razorback","Boss · Count Pulp"]],
  ["Pitaya Peaks", "Pale seed plates hide behind a pair of folding sickles. The blades open just before the mantis accelerates.", ["Seed mantis","Sunburst","Twin sickle","Boss · Madame Thorn"]],
  ["Solar Summit", "A heavy diamond rind protects six amber eyes. Watch the shoulders. When they lift, this brute is about to reverse course.", ["Rind guardian","Pike shoulder","Gold plume","Boss · King Bristle"]]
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
  portrait.src = "art/" + chosen + (index || "") + ".webp";
  portrait.alt = species[chosen].getAttribute("aria-label") + ", " + forms[index].textContent;
}
species.forEach((button, index) => button.addEventListener("click", () => {
  chosen = index;
  select(species, index);
  const [station, description, traits] = creatures[index];
  document.querySelector(".station").textContent = station;
  document.querySelector("#name").textContent = button.getAttribute("aria-label");
  document.querySelector("#note").textContent = description;
  forms.forEach((form, i) => form.textContent = traits[i]);
  showForm(0);
}));
forms.forEach((button, i) => button.addEventListener("click", () => showForm(i)));
const views = {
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
