import test from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { resolve } from "node:path";

const catalog = JSON.parse(readFileSync(resolve("experiences/LogicPuzzles/seasonal-skins.json"), "utf8"));

test("theme catalog has layered categories and a broad all-themes collection", () => {
  assert.equal(catalog.schemaVersion, "logic-puzzle-theme-catalog/2");
  assert.equal(catalog.categories.length, 10);
  assert.equal(new Set(catalog.categories.map(category => category.id)).size, 10);
  assert.equal(catalog.skins.length, 92);
  assert.equal(catalog.categories.find(category => category.id === "all-themes").ids.length, 92);
  for (const category of catalog.categories) {
    assert.ok(category.ids.length > 0, category.id);
    for (const id of category.ids) assert.ok(catalog.skins.some(skin => skin.id === id), `Unknown theme ${id}`);
  }
});

test("every theme has nine distinct visual symbols and a valid category", () => {
  const ids = catalog.skins.map(skin => skin.id);
  assert.equal(new Set(ids).size, ids.length);
  for (const skin of catalog.skins) {
    assert.equal(skin.symbols.length, 9, skin.id);
    assert.equal(new Set(skin.symbols).size, 9, skin.id);
    assert.ok(catalog.categories.some(category => category.id === skin.category && category.ids.includes(skin.id)), skin.id);
  }
});

test("all eight Pagan Wheel of the Year themes remain available in Holidays", () => {
  const holidayIds = catalog.categories.find(category => category.id === "holidays").ids;
  for (const id of ["samhain", "yule", "imbolc", "ostara", "beltane", "litha", "lughnasadh", "mabon"]) assert.ok(holidayIds.includes(id), id);
});
