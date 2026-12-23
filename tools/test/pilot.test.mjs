import assert from 'node:assert/strict';
import { test } from 'node:test';
import { nextPlant } from '../pilot.mjs';

const CARDS = [['Sundial', 15, 54, 794], ['Thorn', 25, 148, 794], ['Stone', 20, 242, 794], ['Chime', 40, 336, 794]];
const quiet = { lanes: 3, cells: 7, minutes: 50, cards: CARDS, plants: [], glitches: [] };

test('it earns first, with a sundial next to home in each lane', () => {
  assert.deepEqual(nextPlant(quiet), { kind: 'Sundial', lane: 0, cell: 0 });
  assert.deepEqual(nextPlant({ ...quiet, plants: [['Sundial', 0, 0]] }), { kind: 'Sundial', lane: 1, cell: 0 });
});

test('it puts a thorn in the lane a glitch comes down', () => {
  assert.deepEqual(nextPlant({ ...quiet, glitches: [['Blip', 2, 6.5, 5]] }), { kind: 'Thorn', lane: 2, cell: 1 });
});

test('it leaves a lane alone that has enough thorns', () => {
  const state = { ...quiet, plants: [['Thorn', 2, 1]], glitches: [['Blip', 2, 6.5, 5]] };
  assert.deepEqual(nextPlant(state), { kind: 'Sundial', lane: 0, cell: 0 });
});

test('it holds up a bulk with a stone when a thorn is already there', () => {
  const state = { ...quiet, plants: [['Thorn', 1, 1]], glitches: [['Bulk', 1, 7.5, 16]] };
  assert.deepEqual(nextPlant(state), { kind: 'Stone', lane: 1, cell: 4 });
  assert.equal(nextPlant({ ...state, cards: CARDS.slice(0, 2) }).kind, 'Thorn', 'level one offers no stone');
});

test('it saves its minutes for what it needs', () => {
  assert.equal(nextPlant({ ...quiet, minutes: 20, glitches: [['Blip', 0, 6.5, 5]] }), null);
});

test('three sundials pay for a chime in the middle, before anything else', () => {
  const state = { ...quiet, lanes: 5, plants: [0, 1, 2].map((lane) => ['Sundial', lane, 0]) };
  assert.deepEqual(nextPlant({ ...state, glitches: [['Blip', 0, 6.5, 5]] }), { kind: 'Chime', lane: 2, cell: 3 });
  assert.equal(nextPlant({ ...state, minutes: 30 }), null);
  assert.deepEqual(nextPlant({ ...state, cards: CARDS.slice(0, 3) }), { kind: 'Sundial', lane: 3, cell: 0 });
});

test('a chime guards its own lane and the two beside it', () => {
  const state = { ...quiet, lanes: 5, plants: [...[0, 1, 2, 3, 4].map((lane) => ['Sundial', lane, 0]), ['Chime', 2, 3]] };
  const blips = [[1, 5], [4, 5]].map(([lane, health]) => ['Blip', lane, 6.5, health]);
  assert.deepEqual(nextPlant({ ...state, glitches: blips }), { kind: 'Thorn', lane: 4, cell: 1 });
});

test('spare minutes buy thorns for the lane that has fewest', () => {
  const plants = [...[0, 1, 2].map((lane) => ['Sundial', lane, 0]), ['Chime', 1, 3], ['Thorn', 0, 1]];
  assert.deepEqual(nextPlant({ ...quiet, plants }), { kind: 'Thorn', lane: 1, cell: 1 });
});
