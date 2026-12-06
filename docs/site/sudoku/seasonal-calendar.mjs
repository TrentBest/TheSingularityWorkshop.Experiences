export function thanksgiving(year) {
  const firstOfNovember = new Date(year, 10, 1);
  const daysUntilThursday = (4 - firstOfNovember.getDay() + 7) % 7;
  return new Date(year, 10, 1 + daysUntilThursday + 21);
}

export function holidayDate(skin, year) {
  if (!skin || skin.date == null) return null;
  if (skin.date === "thanksgiving") return thanksgiving(year);
  const [month, day] = skin.date;
  return new Date(year, month, day);
}

export function nextHolidayDate(skinId, skins, from = new Date()) {
  if (!Object.prototype.hasOwnProperty.call(skins, skinId)) {
    throw new RangeError(`Unknown seasonal skin: ${skinId}`);
  }

  const skin = skins[skinId];
  if (skin.date == null) return null;

  const today = new Date(from.getFullYear(), from.getMonth(), from.getDate());
  const thisYear = holidayDate(skin, today.getFullYear());
  return thisYear < today
    ? holidayDate(skin, today.getFullYear() + 1)
    : thisYear;
}

export function formatHolidayDate(date, locale) {
  if (!(date instanceof Date) || Number.isNaN(date.getTime())) {
    throw new TypeError("A valid holiday date is required.");
  }

  return new Intl.DateTimeFormat(locale, {
    month: "long",
    day: "numeric",
    year: "numeric"
  }).format(date);
}

export function recommendSkin(skins, from = new Date()) {
  const candidates = Object.keys(skins)
    .filter(id => skins[id].date != null)
    .map(id => ({ id, date: nextHolidayDate(id, skins, from) }))
    .sort((left, right) => left.date - right.date);

  return candidates[0]?.id ?? "evergreen";
}
