import { hasBridge, send, subscribe } from './bridge.js';

const app = document.querySelector('#app');
const routePath = document.querySelector('#path');
document.querySelector('#bridge-state').textContent = hasBridge ? '原生消息桥已连接' : '浏览器预览：无宿主消息桥';
window.tcymProject = { ready: false, dataLoaded: false, moduleLoaded: true, route: location.pathname };

// 数据、CSS、图片和本文件分别请求，确保示例检验整工程托管，而非一个自包含 HTML。
let project;
try {
  const response = await fetch('/data/project.json');
  if (!response.ok) throw new Error(`HTTP ${response.status}`);
  project = await response.json();
  window.tcymProject.dataLoaded = true;
} catch (error) {
  project = { name: '资源加载失败', features: [String(error)] };
}

function text(tag, value, className) {
  const node = document.createElement(tag);
  node.textContent = value;
  if (className) node.className = className;
  return node;
}

function card(title, description) {
  const node = document.createElement('section');
  node.className = 'card';
  node.append(text('h2', title), text('p', description));
  return node;
}

function readNotes() {
  // 独立来源的数据也交给浏览器管理，不把存储目录当作网页资源目录。
  try { return JSON.parse(localStorage.getItem('tcym-project-notes') || '[]'); }
  catch { return []; }
}

function render() {
  // 本地站点的入口是 /index.html；它与前端路由 / 指向同一首页。
  const route = location.pathname === '/index.html' ? '/' : location.pathname;
  app.replaceChildren();
  routePath.textContent = location.pathname;
  window.tcymProject.route = route;
  for (const link of document.querySelectorAll('[data-route]')) link.classList.toggle('active', link.pathname === route);
  if (route === '/notes') {
    const section = card('工程便笺', '输入中文并保存；刷新后由当前站点的 localStorage 恢复。');
    const input = document.createElement('input');
    input.placeholder = '写一条便笺，例如：你好，TCYM';
    input.maxLength = 500;
    const button = text('button', '保存便笺');
    const list = document.createElement('ul');
    const update = () => { list.replaceChildren(...readNotes().map(note => text('li', note))); };
    button.addEventListener('click', () => {
      if (!input.value.trim()) return;
      const notes = [...readNotes(), input.value.trim()].slice(-20);
      try { localStorage.setItem('tcym-project-notes', JSON.stringify(notes)); }
      catch (error) { send({ type: 'project-storage-error', error: String(error) }); }
      send({ type: 'project-note', text: input.value.trim(), count: notes.length });
      input.value = '';
      update();
    });
    section.append(input, button, list); update(); app.append(section);
  } else if (route === '/about') {
    const section = card('资源与消息', '此页面通过独立 JS 模块和 fetch 加载 JSON；没有外部 CDN 或本地 HTTP 服务。');
    const result = text('pre', '等待宿主发送消息……');
    result.id = 'host-message';
    const button = text('button', '向宿主发送 JSON');
    button.addEventListener('click', () => send({ type: 'project-json', name: project.name, path: location.pathname, features: project.features }));
    section.append(text('pre', JSON.stringify(project, null, 2)), button, result); app.append(section);
  } else if (route === '/') {
    app.append(card(project.name, '静态前端工程直接由原生 WebView 读取，目录和 ZIP 模式使用相同的 dist 文件。'));
    const grid = document.createElement('div'); grid.className = 'grid';
    for (const feature of project.features) grid.append(card(feature, '由独立资源请求加载并参与当前页面。'));
    app.append(grid, card('试试前端路由', '切换到“便笺”或“资源与消息”，再点击宿主的刷新按钮；无扩展名的路由会回退到入口 HTML。'));
  } else {
    app.append(card('前端路由未定义', `资源路由已回退到 index.html；前端可以自行处理 ${location.pathname}。`));
  }
  document.title = `TCYM 前端工作台 · ${route}`;
  send({ type: 'project-route', path: route });
}

document.addEventListener('click', event => {
  const link = event.target.closest('a[data-route]');
  if (!link || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
  event.preventDefault(); history.pushState({}, '', link.pathname); render();
});
window.addEventListener('popstate', render);
subscribe(value => { const result = document.querySelector('#host-message'); if (result) result.textContent = JSON.stringify(value, null, 2); });
render();
window.tcymProject.ready = true;
send({ type: 'project-ready', path: location.pathname, dataLoaded: window.tcymProject.dataLoaded, moduleLoaded: true });
