import assert from "node:assert/strict";
import test from "node:test";
import {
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
  christmas: { date: [11, 25] }
};

test("recommends the nearest upcoming holiday using the supplied local calendar date", () => {
  assert.equal(recommendSkin(skins, new Date(2026, 11, 6)), "christmas");
  assert.equal(recommendSkin(skins, new Date(2026, 11, 26)), "new-year");
});

test("keeps a holiday selected on its calendar date and advances after that day", () => {
  assert.deepEqual(
    nextHolidayDate("christmas", skins, new Date(2026, 11, 25, 18)),
    new Date(2026, 11, 25)
  );
  assert.deepEqual(
    nextHolidayDate("christmas", skins, new Date(2026, 11, 26)),
    new Date(2027, 11, 25)
  );
});

test("calculates Thanksgiving as the fourth Thursday in November", () => {
  assert.deepEqual(thanksgiving(2026), new Date(2026, 10, 26));
  assert.deepEqual(thanksgiving(2027), new Date(2027, 10, 25));
  assert.equal(formatHolidayDate(thanksgiving(2026), "en-US"), "November 26, 2026");
});

test("Evergreen has no next holiday date", () => {
  assert.equal(nextHolidayDate("evergreen", skins, new Date(2026, 11, 6)), null);
});

test("rejects unknown skin identities", () => {
  assert.throws(
    () => nextHolidayDate("unknown", skins, new Date(2026, 11, 6)),
    RangeError
  );
});
