"""Compare two local MotionProbe captures. Usage: python measure.py control final"""
import re
import sys
from pathlib import Path

import numpy as np


def read(folder):
    table = np.genfromtxt(folder / 'motion.csv', delimiter=',', names=True,
                          dtype=None, encoding='utf8').reshape(-1, 4)
    log = folder.with_suffix('.log').read_text(encoding='utf8', errors='replace')
    hashes = re.findall(r'PROBE (\d+ \d+ [a-f0-9]{64})', log)
    assert len(hashes) == 33 and len(table) == 9900
    return table, hashes


def stats(values):
    return np.round([values.mean(), np.median(values), np.percentile(values, 95), values.max()], 3)


def report(rows, speed):
    p, n = rows[:-1], rows[1:]
    live = (p['off'] == 0) & (n['off'] == 0)
    nav = live & (p['stage'] == 'Navigate') & (n['stage'] == 'Navigate')
    walk = live & (p['walk'] == 1) & (n['walk'] == 1)
    angle = abs((n['yaw'] - p['yaw'] + 180) % 360 - 180)
    phase = n['phase'] - p['phase']

    def distance(x, z):
        return np.hypot(n[x] - p[x], n[z] - p[z])

    root = distance('x', 'z')
    # Track the SAME supporting candidate across a pair even during a transfer.
    left = p['ty'] + n['ty'] < p['uy'] + n['uy']
    slip = 85 * np.where(left, distance('tx', 'tz'), distance('ux', 'uz'))
    same_side = nav & ((p['ty'] < p['uy']) == (n['ty'] < n['uy']))
    visible = n['off'] == 0
    error = np.hypot(n['x'] - n['cell'] % 16, n['z'] - n['cell'] // 16)
    stopped = live & (p['stage'] == 'Navigate') & (n['stage'] == 'Perform')
    print('nav pairs, cell changes', nav.sum(), (nav & (p['cell'] != n['cell'])).sum())
    print('walk entries, departures', (live & (p['walk'] == 0) & (n['walk'] == 1)).sum(),
          (n['off'] > p['off']).sum())
    print('walk pairs, non-advancing', walk.sum(), (walk & (phase <= 0)).sum())
    print('maximum visible yaw delta', round(angle[live].max(), 2))
    print('speed in cells/s', stats(root[nav] * 30 / speed))
    print('distance to cell centre', stats(error[visible]))
    if stopped.any():
        print('first perform frame', stopped.sum(), stats(error[stopped]))
    print('lower toe mm/frame', stats(slip[nav]))
    print('same lower side', same_side.sum(), stats(slip[same_side]))
    print('mean by ID', [round(float(slip[:, i][nav[:, i]].mean()), 2) for i in range(4)])
    print('walk cycles/s', stats(phase[walk] * 30 / speed))
    print('wall ms after capture', stats(rows['wall'][rows['frame'] > 1351] * 1000))
    if speed == 1:
        steady = walk & nav & (root > .02) & (angle < .1) & (p['path'] >= 1) & (phase > 0)
        print('moving cycles/cell by ID', [
            round(float(np.median(phase[:, i][steady[:, i]] / root[:, i][steady[:, i]])), 3)
            for i in range(4)])


before, control = read(Path(sys.argv[1]))
after, final = read(Path(sys.argv[2]))
for key in ('frame', 'dt', 'tick', 'speed', 'id', 'stage', 'pose', 'cell', 'path', 'step', 'off'):
    assert np.array_equal(before[key], after[key]), key
assert control == final
print('Matched checkpoints', len(control), control[-1])
print('Vectors are mean, median, p95, maximum unless broken down by ID.')
for speed in (1, 4, 16):
    for name, data in [('D10', before), ('D11', after)]:
        print(name, speed, 'x')
        report(data[data['speed'][:, 0] == speed], speed)
