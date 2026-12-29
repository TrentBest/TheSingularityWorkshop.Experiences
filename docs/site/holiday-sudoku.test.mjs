import test from "node:test";
import assert from "node:assert/strict";
import { readFileSync, existsSync } from "node:fs";
import { resolve } from "node:path";

const site = resolve("docs/site");
const article = readFileSync(resolve(site, "holiday-sudoku.html"), "utf8");
const puzzle = readFileSync(resolve(site, "sudoku/index.html"), "utf8");

test("Sudoku introduction is short, signed, and points to the permanent Sudoku destination", () => {
  assert.match(article, /<span class="signature">Trent Best<\/span>/);
  assert.match(article, /Nine symbols\.<br><span>One living pattern\.<\/span>/);
  assert.match(article, /A seasonal moment, a board full of possibility, and one satisfying move at a time\./);
  assert.match(article, /href="\.\/sudoku\/landing\.html">Play Sudoku/);
  assert.doesNotMatch(article, /<script\b|<canvas\b|WebGL|Three\.js/i);
});

test("Sudoku introduction presents three authored SVG clutch moments", () => {
  for (const asset of ["holiday-sudoku-place.svg", "holiday-sudoku-holidays.svg", "holiday-sudoku-pulse.svg"]) {
    assert.match(article, new RegExp('src="\\.\\/' + asset + '"'));
    const svg = readFileSync(resolve(site, asset), "utf8");
    assert.match(svg, /^<svg\b/);
    assert.match(svg, /<title\b/);
    assert.match(svg, /<desc\b/);
  }
});

test("the pulse illustration includes a repeating highlight", () => {
  const pulse = readFileSync(resolve(site, "holiday-sudoku-pulse.svg"), "utf8");
  assert.match(pulse, /\.region-pulse\{animation:region-pulse 3\.6s ease-in-out infinite\}/);
  assert.match(pulse, /@media\(prefers-reduced-motion:reduce\)/);
  assert.match(pulse, /class="region-pulse/);
  assert.match(pulse, /class="outline-pulse/);
  assert.doesNotMatch(pulse, /<animate\b/);
  const placement = readFileSync(resolve(site, "holiday-sudoku-place.svg"), "utf8");
  assert.match(placement, /@media\(prefers-reduced-motion:reduce\)/);
  assert.match(placement, /class="symbol-arrival-pulse"/);
  assert.doesNotMatch(placement, /<animate\b/);
});

test("Sudoku keeps its board primary and moves technical detail behind links", () => {
  assert.match(puzzle, /id="board"/);
  assert.match(puzzle, /id="keypad"/);
  assert.doesNotMatch(puzzle, /Behind the puzzle|Explore the puzzle logic|Read the deduction engine|See the tests/);
  assert.ok(puzzle.includes("<title>Sudoku"));
  assert.ok(puzzle.includes("<h1>Sudoku</h1>"));
  assert.ok(puzzle.includes('skin="christmas"'));
  assert.ok(puzzle.includes('skin="christmas";'));
  assert.ok(puzzle.includes('id="themeCategories"'));
  assert.ok(puzzle.includes('id="themeChoices"'));
  assert.ok(!puzzle.includes("skinSelect"));
  assert.ok(puzzle.indexOf("skin=recommendedOpeningSkin") < puzzle.indexOf("applySkin();", puzzle.indexOf("skin=recommendedOpeningSkin")));
  for (const observance of ["Imbolc","Ostara","Beltane","Litha","Lughnasadh","Mabon","Samhain","Yule"]) assert.ok(puzzle.includes('name:"'+observance+'"'));
  assert.ok(puzzle.includes('tradition:"pagan"'));
  assert.match(puzzle, /const recommendedOpeningSkin=recommendSkin\(skins\)/);
  const landing = readFileSync(resolve(site, "sudoku/landing.html"), "utf8");
  assert.match(landing, /Enter Sudoku/);
  assert.match(landing, /Find out how it was built/);
  assert.match(landing, /Explore the puzzle logic/);
  assert.match(puzzle, /href="\.\/landing\.html">← Sudoku home/);
  assert.doesNotMatch(puzzle, /The reasoning behind the grid|The active symbol is a semantic group|The Experiences C# domain keeps legal candidates/);
});

test("visitor destinations and SVG assets resolve inside the Pages artifact", () => {
  assert.ok(existsSync(resolve(site, "sudoku/index.html")));
  assert.ok(existsSync(resolve(site, "sudoku/landing.html")));
  for (const asset of ["holiday-sudoku-place.svg", "holiday-sudoku-holidays.svg", "holiday-sudoku-pulse.svg"]) {
    assert.ok(existsSync(resolve(site, asset)));
  }
});

test("Observatory root hands visitors to the canonical Azure front door", () => {
  const entry = readFileSync(resolve(site, "index.html"), "utf8");
  assert.match(entry, /<link rel="canonical" href="https:\/\/lemon-ground-09f542010\.1\.azurestaticapps\.net\/">/);
  assert.match(entry, /<meta http-equiv="refresh" content="0; url=https:\/\/lemon-ground-09f542010\.1\.azurestaticapps\.net\/">/);
  assert.match(entry, /Continue to The Singularity Workshop — the canonical Azure front door/);
});

test("Coder Legion proof article stays short and links directly to the playable game", () => {
  const article = readFileSync(resolve(site, "holiday-sudoku-coder-legion.md"), "utf8");
  assert.match(article, /I built a little Sudoku as a tiny proof/);
  assert.match(article, /\*\*\[Check it out: play Sudoku\]\(https:\/\/trentbest\.github\.io\/TheSingularityWorkshop\.Experiences\/sudoku\/landing\.html\)\*\*/);
  assert.ok(article.trim().split(/\s+/).length < 60);
});
