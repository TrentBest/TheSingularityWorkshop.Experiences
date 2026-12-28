const EQUINOX_SOLSTICE = {
  "spring-equinox": [2451623.80984, 365242.37404, 0.05169, -0.00411, -0.00057],
  "summer-solstice": [2451716.56767, 365241.62603, 0.00325, 0.00888, -0.00030],
  "autumn-equinox": [2451810.21715, 365242.01767, -0.11575, 0.00337, 0.00078],
  "winter-solstice": [2451900.05952, 365242.74049, -0.06223, -0.00823, 0.00032]
};

export function thanksgiving(year) {
  const firstOfNovember = new Date(year, 10, 1);
  const daysUntilThursday = (4 - firstOfNovember.getDay() + 7) % 7;
  return new Date(year, 10, 1 + daysUntilThursday + 21);
}

export function astronomicalSeasonDate(kind, year) {
  const coefficients = EQUINOX_SOLSTICE[kind];
  if (!coefficients || !Number.isInteger(year) || year < 1000 || year > 3000) {
    throw new RangeError(`Unsupported seasonal event or year: ${kind} ${year}`);
  }

  const y = (year - 2000) / 1000;
  const [a, b, c, d, e] = coefficients;
  const julianDay = a + b * y + c * y ** 2 + d * y ** 3 + e * y ** 4;
  const instant = new Date((julianDay - 2440587.5) * 86400000);
  return new Date(year, instant.getUTCMonth(), instant.getUTCDate());
}

export function holidayDate(skin, year) {
  if (!skin || skin.date == null) return null;
  if (skin.date === "thanksgiving") return thanksgiving(year);
  if (Object.hasOwn(EQUINOX_SOLSTICE, skin.date)) return astronomicalSeasonDate(skin.date, year);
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
    day: "numeric"
  }).format(date);
}

export function recommendSkin(skins, from = new Date()) {
  const candidates = Object.keys(skins)
    .filter(id => skins[id].date != null)
    .map(id => ({ id, date: nextHolidayDate(id, skins, from) }))
    .sort((left, right) => left.date - right.date);

  return candidates[0]?.id ?? "evergreen";
}
