import test from "node:test";
import assert from "node:assert/strict";
import { readFileSync, existsSync } from "node:fs";
import { resolve } from "node:path";

const site = resolve("docs/site");
const article = readFileSync(resolve(site, "holiday-sudoku.html"), "utf8");
const puzzle = readFileSync(resolve(site, "sudoku/index.html"), "utf8");

test("holiday invitation stays short and points to the existing puzzle", () => {
  assert.match(article, /Nine symbols\.<br><span>One living pattern\.<\/span>/);
  assert.match(article, /A quiet winter moment\. A puzzle waiting to be discovered\./);
  assert.match(article, /href="\.\/sudoku\/">Enter Holiday Sudoku/);
  assert.doesNotMatch(article, /<script\b|<canvas\b|WebGL|Three\.js/i);
});

test("holiday invitation embeds both authored SVG illustrations", () => {
  for (const asset of ["holiday-sudoku-storyboard.svg", "holiday-sudoku-tabletop.svg"]) {
    assert.match(article, new RegExp('src="\\.\\/' + asset + '"'));
    const svg = readFileSync(resolve(site, asset), "utf8");
    assert.match(svg, /^<svg\b/);
    assert.match(svg, /<title>/);
    assert.match(svg, /<desc>/);
  }
});

test("Sudoku keeps its board primary and moves technical detail behind links", () => {
  assert.match(puzzle, /id="board"/);
  assert.match(puzzle, /id="keypad"/);
  assert.match(puzzle, /Behind the puzzle/);
  assert.match(puzzle, /Explore the puzzle logic/);
  assert.doesNotMatch(puzzle, /The reasoning behind the grid|The active symbol is a semantic group|The Experiences C# domain keeps legal candidates/);
});

test("both visitor destinations resolve inside the Pages artifact", () => {
  assert.ok(existsSync(resolve(site, "sudoku/index.html")));
  assert.ok(existsSync(resolve(site, "holiday-sudoku-storyboard.svg")));
  assert.ok(existsSync(resolve(site, "holiday-sudoku-tabletop.svg")));
});
