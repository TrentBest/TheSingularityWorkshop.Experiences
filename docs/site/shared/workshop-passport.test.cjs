const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');

const source = fs.readFileSync(__dirname + '/workshop-passport.js', 'utf8');
const key = 'singularity.workshop.visitor-passport.v1';

function harness({ initial = null, blocked = false } = {}) {
  let stored = initial;
  const context = {
    window: {},
    localStorage: {
      getItem(name) {
        if (blocked) throw new Error('storage blocked');
        return name === key ? stored : null;
      },
      setItem(name, value) {
        if (blocked) throw new Error('storage blocked');
        if (name === key) stored = value;
      }
    },
    Date, JSON, Object, Number, Math
  };
  vm.runInNewContext(source, context, { filename: 'workshop-passport.js' });
  return { api: context.window.WorkshopPassport, read: () => stored };
}

test('records only stable Experience visit metadata', () => {
  const { api, read } = harness();
  assert.equal(api.recordVisit('singularity-bunnies'), true);
  assert.equal(api.hasVisited('singularity-bunnies'), true);
  const state = JSON.parse(read());
  assert.equal(state.schema, 1);
  assert.equal(state.enabled, true);
  assert.equal(state.visits['singularity-bunnies'].visitCount, 1);
  assert.ok(state.visits['singularity-bunnies'].firstVisitedAt);
  assert.deepEqual(Object.keys(state.visits['singularity-bunnies']).sort(), ['firstVisitedAt', 'lastVisitedAt', 'visitCount']);
  assert.equal(api.recordVisit('../not-an-experience'), false);
});

test('preserves first visit and increments a bounded count', () => {
  const { api } = harness();
  api.recordVisit('singularity-bunnies');
  const first = api.getSnapshot().visits['singularity-bunnies'].firstVisitedAt;
  api.recordVisit('singularity-bunnies');
  const visit = api.getSnapshot().visits['singularity-bunnies'];
  assert.equal(visit.firstVisitedAt, first);
  assert.equal(visit.visitCount, 2);
  assert.ok(visit.lastVisitedAt);
});

test('pause clears history and resume records again', () => {
  const { api } = harness();
  api.recordVisit('singularity-bunnies');
  assert.equal(api.setEnabled(false, true), true);
  assert.equal(api.hasVisited('singularity-bunnies'), false);
  assert.equal(api.getSnapshot().enabled, false);
  assert.deepEqual(Object.keys(api.getSnapshot().visits), []);
  assert.equal(api.recordVisit('singularity-city'), false);
  api.setEnabled(true, false);
  assert.equal(api.recordVisit('singularity-city'), true);
  assert.equal(api.hasVisited('singularity-city'), true);
});

test('malformed storage degrades to an empty passport', () => {
  const { api } = harness({ initial: '{broken' });
  assert.equal(api.hasVisited('singularity-bunnies'), false);
  assert.equal(api.recordVisit('singularity-bunnies'), true);
});

test('blocked storage degrades without throwing', () => {
  const { api } = harness({ blocked: true });
  assert.equal(api.hasVisited('singularity-bunnies'), false);
  assert.equal(api.recordVisit('singularity-bunnies'), false);
});

test('implementation contains no remote tracking or cookie transport', () => {
  assert.doesNotMatch(source, /fetch\s*\(|XMLHttpRequest|sendBeacon|document\.cookie/);
});
