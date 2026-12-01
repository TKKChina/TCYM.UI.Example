import { cp, mkdir, readdir, writeFile, lstat, rm } from 'node:fs/promises';
import { fileURLToPath } from 'node:url';
import path from 'node:path';

// 无第三方构建依赖。发布 dist 随仓库提供，正常 .NET 构建不要求安装 Node。
// dist 是专用生成目录。先核验固定绝对目标及链接属性，再重建，避免已删除的源资源残留进 ZIP。
const root = path.dirname(fileURLToPath(import.meta.url));
const output = path.resolve(root, 'dist');
if (path.dirname(output) !== root || path.basename(output) !== 'dist') throw new Error('Invalid frontend output path');
await lstat(path.join(root, 'src'));
try {
  if ((await lstat(output)).isSymbolicLink()) throw new Error('Frontend output must not be a symbolic link');
  await rm(output, { recursive: true });
} catch (error) {
  if (error.code !== 'ENOENT') throw error;
}
await mkdir(output, { recursive: true });
await cp(path.join(root, 'src'), output, { recursive: true });

async function list(directory, prefix = '') {
  const result = [];
  for (const entry of await readdir(directory, { withFileTypes: true })) {
    if (!prefix && entry.name === 'asset-manifest.json') continue;
    const relative = `${prefix}${entry.name}`;
    if (entry.isDirectory()) result.push(...await list(path.join(directory, entry.name), `${relative}/`));
    else result.push(relative);
  }
  return result.sort();
}

// 清单用于核对目录/ZIP 两种模式的内容，所有 URL 使用站点根路径。
const files = await list(output);
await writeFile(path.join(output, 'asset-manifest.json'), JSON.stringify({ files }, null, 2) + '\n');
console.log(`Built ${files.length + 1} local frontend assets; no npm packages required.`);
