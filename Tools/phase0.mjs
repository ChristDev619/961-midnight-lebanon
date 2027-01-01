import { spawn, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync, copyFileSync, statSync } from 'node:fs';
import { join } from 'node:path';
import { checkProject, checkResults, root, editorVersion } from './check-project.mjs';

const task = process.argv[2] || 'check';
const paths = {
  win32: join(process.env.ProgramFiles || 'C:\\Program Files', 'Unity', 'Hub', 'Editor', editorVersion, 'Editor', 'Unity.exe'),
  darwin: '/Applications/Unity/Hub/Editor/' + editorVersion + '/Unity.app/Contents/MacOS/Unity',
  linux: join(process.env.HOME || '', 'Unity', 'Hub', 'Editor', editorVersion, 'Editor', 'Unity')
};
const unity = process.env.UNITY_EDITOR || paths[process.platform];
const out = join(root, 'Logs', 'Phase0', new Date().toISOString().replace(/[:.]/g, '-'));
const target = { android: 'Android', ios: 'iOS' }[task];
const summary = { task, editorVersion, started: new Date().toISOString(), stages: [] };
const save = () => writeFileSync(join(out, 'summary.json'), JSON.stringify(summary, null, 2) + '\n');

async function run(stage, args) {
  const log = join(out, stage + '.log');
  const started = Date.now();
  const item = { stage, status: 'running' };
  summary.stages.push(item);
  save();
  console.log('Starting ' + stage + ' | ' + log);
  const options = ['-batchmode', '-projectPath', root, '-logFile', log];
  if (target) options.push('-buildTarget', target);
  const child = spawn(unity, [...options, ...args], { cwd: root, stdio: 'inherit' });
  const pulse = setInterval(() => {
    const seconds = Math.floor((Date.now() - started) / 1000);
    const size = existsSync(log) ? Math.round(statSync(log).size / 1024) : 0;
    console.log(stage + ' | ' + seconds + 's elapsed | ' + size + ' KiB logged | PID ' + child.pid);
  }, 10000);
  try {
    const exit = await new Promise((resolve, reject) => {
      child.once('error', reject);
      child.once('close', resolve);
    });
    if (exit !== 0) throw new Error(stage + ' exited with ' + exit + '. See ' + log);
    if (stage === 'EditMode' || stage === 'PlayMode') {
      item.passed = checkResults(readFileSync(join(out, stage + '.xml'), 'utf8'), stage);
    } else {
      const marker = stage === 'Configure' ? '[961] Configuration verified' : '[961] Development output at ';
      const line = readFileSync(log, 'utf8').split(/\r?\n/).find(s => s.includes(marker));
      if (!line) throw new Error('Missing Unity completion marker. Inspect ' + log);
      if (stage !== 'Configure') {
        item.output = line.slice(line.indexOf(marker) + marker.length).trim();
        const artifact = join(root, item.output, ...(task === 'ios' ? ['Unity-iPhone.xcodeproj'] : []));
        if (!existsSync(artifact)) throw new Error('Missing build output ' + artifact);
        console.log('Output ' + artifact);
      }
    }
    item.status = 'passed';
    console.log(stage + ' passed' + (item.passed ? ' (' + item.passed + ' tests)' : ''));
  } catch (error) {
    item.status = 'failed';
    throw error;
  } finally {
    clearInterval(pulse);
    item.seconds = Math.round((Date.now() - started) / 1000);
    save();
  }
}

async function main() {
  if (!['inspect', 'check', 'android', 'ios'].includes(task)) throw new Error('Expected inspect, check, android or ios.');
  const report = checkProject();
  console.log('Source checks passed', report);
  if (task === 'inspect') return;
  mkdirSync(out, { recursive: true });
  console.log('Evidence folder ' + out);
  summary.revision = spawnSync('git', ['rev-parse', 'HEAD'], { cwd: root, encoding: 'utf8' }).stdout?.trim() || 'unknown';
  save();
  if (!unity || !existsSync(unity)) throw new Error('Unity ' + editorVersion + ' not found. Set UNITY_EDITOR to its full executable path.');
  if (existsSync(join(root, 'Temp', 'UnityLockfile'))) throw new Error('Close Unity for this project first. If it crashed, reopen and close it normally.');
  const method = name => ['-quit', '-executeMethod', 'Midnight961.Editor.' + name];
  await run('Configure', method('Foundation.Configure'));
  summary.import = checkProject({ imported: true });
  copyFileSync(join(root, 'Packages', 'packages-lock.json'), join(out, 'packages-lock.json'));
  for (const suite of ['EditMode', 'PlayMode']) {
    await run(suite, ['-runTests', '-testPlatform', suite, '-testResults', join(out, suite + '.xml'),
      '-assemblyNames', 'Midnight961.' + suite]);
  }
  if (target) await run(target, method('DeviceBuild.' + (task === 'android' ? 'Android' : 'Ios')));
  summary.status = 'passed';
  save();
  console.log('Editor checks finished. Physical devices still require a manual run.');
}

main().catch(error => {
  console.error('STOPPED | ' + error.message);
  summary.status = 'failed';
  summary.error = error.message;
  if (existsSync(out)) save();
  process.exitCode = 1;
});
