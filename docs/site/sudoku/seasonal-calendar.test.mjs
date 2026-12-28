import assert from "node:assert/strict";
import test from "node:test";
import {
  astronomicalSeasonDate,
  formatHolidayDate,
  nextHolidayDate,
  recommendSkin,
  thanksgiving
} from "./seasonal-calendar.mjs";

const skins = {
  evergreen: { date: null },
  "new-year": { date: [0, 1] },
  "valentines-day": { date: [1, 14] },
  thanksgiving: { date: "thanksgiving" },
  christmas: { date: [11, 25] },
  imbolc: { date: [1, 1] },
  ostara: { date: "spring-equinox" },
  beltane: { date: [4, 1] },
  litha: { date: "summer-solstice" },
  lughnasadh: { date: [7, 1] },
  mabon: { date: "autumn-equinox" },
  samhain: { date: [9, 31] },
  yule: { date: "winter-solstice" }
};

test("recommends the nearest upcoming holiday using the supplied local calendar date", () => {
  assert.equal(recommendSkin(skins, new Date(2026, 11, 6)), "yule");
  assert.equal(recommendSkin(skins, new Date(2026, 11, 26)), "new-year");
});

test("keeps a holiday selected on its calendar date and advances after that day", () => {
  assert.deepEqual(nextHolidayDate("christmas", skins, new Date(2026, 11, 25, 18)), new Date(2026, 11, 25));
  assert.deepEqual(nextHolidayDate("christmas", skins, new Date(2026, 11, 26)), new Date(2027, 11, 25));
});

test("calculates Thanksgiving as the fourth Thursday in November", () => {
  assert.deepEqual(thanksgiving(2026), new Date(2026, 10, 26));
  assert.deepEqual(thanksgiving(2027), new Date(2027, 10, 25));
  assert.equal(formatHolidayDate(thanksgiving(2026), "en-US"), "November 26");
});

test("formats recurring holidays without a year", () => {
  assert.equal(formatHolidayDate(new Date(2040, 11, 25), "en-US"), "December 25");
});

test("calculates equinoxes and solstices as recurring annual dates", () => {
  assert.deepEqual(astronomicalSeasonDate("spring-equinox", 2026), new Date(2026, 2, 20));
  assert.deepEqual(astronomicalSeasonDate("summer-solstice", 2026), new Date(2026, 5, 21));
  const autumn = astronomicalSeasonDate("autumn-equinox", 2026);
  assert.equal(autumn.getFullYear(), 2026);
  assert.equal(autumn.getMonth(), 8);
  assert.ok([22, 23].includes(autumn.getDate()), "the local autumn equinox date may differ by timezone");
  assert.deepEqual(astronomicalSeasonDate("winter-solstice", 2026), new Date(2026, 11, 21));
});

test("all eight Wheel of the Year observances resolve without a year in their display label", () => {
  const pagan = ["imbolc", "ostara", "beltane", "litha", "lughnasadh", "mabon", "samhain", "yule"];
  for (const id of pagan) {
    const date = nextHolidayDate(id, skins, new Date(2026, 0, 1));
    assert.ok(date instanceof Date && !Number.isNaN(date.getTime()), id);
    assert.doesNotMatch(formatHolidayDate(date, "en-US"), /2026|2027/);
  }
});

test("Evergreen has no next holiday date", () => {
  assert.equal(nextHolidayDate("evergreen", skins, new Date(2026, 11, 6)), null);
});

test("rejects unknown skin identities", () => {
  assert.throws(() => nextHolidayDate("unknown", skins, new Date(2026, 11, 6)), RangeError);
});
