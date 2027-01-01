import { readFileSync, readdirSync, existsSync, statSync } from 'node:fs';
import { join, dirname, relative, sep } from 'node:path';
import { fileURLToPath } from 'node:url';
import { strict as assert } from 'node:assert';

export const root = dirname(dirname(fileURLToPath(import.meta.url)));
export const editorVersion = '6000.3.31f1';
export const names = ['Rules', 'Flow', 'Simulation', 'Infrastructure', 'Presentation', 'Bootstrap', 'Editor', 'EditMode', 'PlayMode'];
const read = p => readFileSync(join(root, p), 'utf8');
const json = p => JSON.parse(read(p));
const pathFromRoot = p => relative(root, p).split(sep).join('/');

function* walk(folder) {
  for (const entry of readdirSync(folder, { withFileTypes: true })) {
    if (entry.name.startsWith('.')) continue;
    const path = join(folder, entry.name);
    yield pathFromRoot(path);
    if (entry.isDirectory()) yield* walk(path);
  }
}

export function checkProject({ imported = false } = {}) {
  assert.equal(read('ProjectSettings/ProjectVersion.txt').split(/\r?\n/)[0], 'm_EditorVersion: ' + editorVersion);
  const packages = json('Packages/manifest.json').dependencies;
  const expected = { inputsystem: '1.20.2', addressables: '2.10.4', cinemachine: '3.1.8', splines: '2.9.2' };
  for (const [id, version] of Object.entries(expected)) assert.equal(packages['com.unity.' + id], version, id);
  for (const name of ['ugui', 'render-pipelines.universal', 'test-framework']) assert.ok(packages['com.unity.' + name], name);
  if (imported) {
    const lock = json('Packages/packages-lock.json').dependencies;
    for (const id of Object.keys(packages)) assert.ok(lock[id], 'Unresolved package ' + id);
    for (const [id, version] of Object.entries(expected)) assert.equal(lock['com.unity.' + id].version, version, id);
  }

  const files = [...walk(join(root, 'Assets'))].filter(p => p.startsWith('Assets/Midnight961/') || /^Assets\/Midnight961(\.meta)?$/.test(p));
  const ids = new Map();
  for (const path of files) {
    if (!path.endsWith('.meta')) {
      assert.ok(existsSync(join(root, path + '.meta')), 'Missing metadata for ' + path);
      continue;
    }
    const target = path.slice(0, -5);
    const id = read(path).match(/^guid: ([0-9a-f]{32})\s*$/m)?.[1];
    assert.ok(id, 'Malformed metadata ' + path);
    assert.ok(!ids.has(id), 'Duplicate GUID ' + path);
    assert.ok(existsSync(join(root, target)), 'Orphan metadata ' + path);
    ids.set(id, target);
  }

  const asm = new Map(files.filter(p => p.endsWith('.asmdef')).map(p => {
    const def = json(p);
    return [def.name, def];
  }));
  const visiting = new Set(), done = new Set();
  function visit(name) {
    assert.ok(asm.has(name), 'Unresolved assembly ' + name);
    if (done.has(name)) return;
    assert.ok(!visiting.has(name), 'Assembly cycle at ' + name);
    visiting.add(name);
    const def = asm.get(name);
    for (const child of def.references) {
      if (!child.startsWith('Midnight961.')) continue;
      if (def.noEngineReferences) assert.ok(asm.get(child)?.noEngineReferences, 'Engine leaked into ' + name);
      if (!def.optionalUnityReferences) assert.ok(!asm.get(child)?.optionalUnityReferences, 'Test dependency in ' + name);
      visit(child);
    }
    visiting.delete(name);
    done.add(name);
  }
  for (const n of names) visit('Midnight961.' + n);
  for (const n of ['Rules', 'Flow']) assert.equal(asm.get('Midnight961.' + n).noEngineReferences, true);
  for (const n of ['Editor', 'EditMode']) assert.deepEqual(asm.get('Midnight961.' + n).includePlatforms, ['Editor']);
  for (const n of ['EditMode', 'PlayMode']) assert.deepEqual(asm.get('Midnight961.' + n).optionalUnityReferences, ['TestAssemblies']);
  const build = read('ProjectSettings/EditorBuildSettings.asset');
  const boot = 'Assets/Midnight961/Scenes/Boot.unity';
  assert.equal(build.match(/- enabled: 1\s+path: ([^\r\n]+)/)?.[1], boot);
  assert.equal(ids.get(build.match(/guid: (\w+)/)?.[1]), boot);
  const scene = read(boot);
  const refs = [...scene.matchAll(/guid: ([\da-f]{32})/g)].map(m => ids.get(m[1]));
  for (const file of ['Runtime/Bootstrap/GameBoot.cs', 'Art/Jounieh.jpg']) {
    assert.ok(refs.includes('Assets/Midnight961/' + file), 'Boot missing ' + file);
  }
  const art = readFileSync(join(root, 'Assets/Midnight961/Art/Jounieh.jpg'));
  assert.ok(art.length > 10000 && art.readUInt16BE() === 0xffd8 && art.readUInt16BE(art.length - 2) === 0xffd9);
  assert.ok(statSync(join(root, boot)).isFile());
  const player = read('ProjectSettings/ProjectSettings.asset');
  for (const field of ['activeInputHandler: 1', 'StripUnusedMeshComponents: 0', 'AndroidTargetArchitectures: 2',
    'allowedAutorotateToLandscapeRight: 1', 'allowedAutorotateToLandscapeLeft: 1',
    'allowedAutorotateToPortrait: 0', 'allowedAutorotateToPortraitUpsideDown: 0']) assert.ok(player.includes(field), field);
  const step = Number(read('ProjectSettings/TimeManager.asset').match(/Fixed Timestep: ([\d.]+)/)?.[1]);
  assert.ok(Math.abs(step * 60 - 1) < 0.000001);
  return { assemblies: done.size, metadata: ids.size, boot, editorVersion, imported };
}

// A successful process exit alone does not prove Unity discovered or ran our tests.
export function checkResults(xml, suite) {
  const attributes = tag => Object.fromEntries([...tag.matchAll(/([\w-]+)="([^"]*)"/g)].map(m => [m[1], m[2]]));
  const top = attributes(xml.match(/<test-run\b[^>]*>/)?.[0] || '');
  assert.ok(xml.includes('</test-run>'), 'Incomplete test XML');
  assert.equal(top.result, 'Passed', suite + ' failed or was inconclusive');
  const cases = [...xml.matchAll(/<test-case\b[^>]*>/g)].map(m => attributes(m[0]));
  const own = cases.filter(c => c.fullname?.startsWith('Midnight961.' + suite + '.'));
  const minimum = { EditMode: 8, PlayMode: 3 }[suite];
  assert.ok(own.length >= minimum, 'Expected at least ' + minimum + ' ' + suite + ' tests');
  for (const test of cases) assert.equal(test.result, 'Passed', test.fullname);
  assert.equal(Number(top.passed), cases.length);
  assert.equal(Number(top.total), cases.length);
  return own.length;
}
