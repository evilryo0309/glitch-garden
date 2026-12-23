// Decides what to plant next, from the state the game shares under ?probe.
const HEALTH_PER_GUARD = 6;
const SUNDIALS_FIRST = 3;
const FRONT = 4;

/** The next plant as `{ kind, lane, cell }`, or null to wait and save. */
export function nextPlant({ lanes, cells, minutes, cards, plants, glitches }) {
  const all = [...Array(lanes).keys()];
  const count = (kind, lane) => plants.filter(([name, at]) => name === kind && at === lane).length;
  const threat = (lane) => glitches.reduce((sum, [, at, , health]) => sum + (at === lane ? health : 0), 0);
  const most = (score) => all.reduce((best, lane) => (score(lane) > score(best) ? lane : best));
  const offered = (kind) => cards.some(([name]) => name === kind);
  const plant = (kind, lane, from) => {
    const price = cards.find(([name]) => name === kind)[1];
    const taken = (cell) => plants.some(([, atLane, atCell]) => atLane === lane && atCell === cell);
    for (let cell = from; price <= minutes && cell < cells; cell++) if (!taken(cell)) return { kind, lane, cell };
    return null;
  };

  const guards = (lane) => plants.filter(([name, at]) => (name === 'Thorn' && at === lane) || (name === 'Chime' && Math.abs(at - lane) <= 1)).length;

  const middle = Math.floor(lanes / 2);
  const sundials = plants.filter(([name]) => name === 'Sundial').length;
  if (offered('Chime') && count('Chime', middle) === 0 && sundials >= SUNDIALS_FIRST) return plant('Chime', middle, 3);
  const worst = most((lane) => threat(lane) / (1 + guards(lane)));
  if (threat(worst) > HEALTH_PER_GUARD * guards(worst)) {
    const bulk = glitches.some(([kind, lane]) => kind === 'Bulk' && lane === worst);
    if (bulk && offered('Stone') && count('Thorn', worst) > 0 && count('Stone', worst) === 0) return plant('Stone', worst, FRONT);
    return plant('Thorn', worst, 1);
  }
  const bare = all.find((lane) => !plants.some(([, at, cell]) => at === lane && cell === 0));
  if (bare !== undefined) return plant('Sundial', bare, 0);
  return plant('Thorn', most((lane) => -count('Thorn', lane)), 1);
}
