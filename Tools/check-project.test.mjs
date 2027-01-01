import test from 'node:test';
import assert from 'node:assert/strict';
import { checkProject, checkResults } from './check-project.mjs';

function xml(n = 3, suite = 'PlayMode', status = 'Passed') {
  const rows = Array.from({ length: n }, (_, i) =>
    '<test-case fullname="Midnight961.' + suite + '.BootTests.Check' + i + '" result="' + status + '" />');
  return '<test-run total="' + n + '" passed="' + n + '" result="Passed">' + rows.join('') + '</test-run>';
}

test('project files and boot references agree', () => {
  const report = checkProject();
  assert.equal(report.assemblies, 9);
  assert.ok(report.metadata >= 40);
});
test('accepts complete PlayMode and EditMode XML', () => {
  assert.equal(checkResults(xml(), 'PlayMode'), 3);
  assert.equal(checkResults(xml(8, 'EditMode'), 'EditMode'), 8);
});
test('rejects an empty or partial run', () => {
  for (const data of ['', xml(0), xml(2), xml().slice(0, -1)])
    assert.throws(() => checkResults(data, 'PlayMode'));
});
test('rejects the wrong assembly', () => {
  assert.throws(() => checkResults(xml(8, 'EditMode'), 'PlayMode'));
});
test('rejects skipped, failed and inconclusive cases', () => {
  for (const status of ['Skipped', 'Failed', 'Inconclusive'])
    assert.throws(() => checkResults(xml(3, 'PlayMode', status), 'PlayMode'));
});
test('rejects a failing suite even when its cases passed', () => {
  assert.throws(() => checkResults(xml().replace('result="Passed"', 'result="Failed"'), 'PlayMode'));
});
test('rejects inconsistent test totals', () => {
  assert.throws(() => checkResults(xml().replace('total="3"', 'total="4"'), 'PlayMode'));
});
