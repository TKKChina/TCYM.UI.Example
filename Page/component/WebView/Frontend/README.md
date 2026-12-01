# 本地前端工程示例

这是不依赖第三方 npm 包的原生 JavaScript 工程。`src` 包含入口、ES Modules、CSS、SVG 和 JSON 数据，`dist` 是随仓库提供的发布内容，正常 .NET 构建不需要 Node。

修改前端后，在本目录执行 `npm run build`；语法检查使用 `npm run check`。

Example 使用一份内嵌 ZIP，同时将 `dist` 目录复制到输出的 `WebViewFrontend`，不逐个声明资源。主菜单“其他 → WebView”的“前端工程（ZIP / 目录）”标签可以切换两种模式；“基础用法”标签演示单页 HTML、在线网页、脚本、消息和加载内容。

`dist.zip` 直接作为程序集资源内嵌，不依赖 `obj` 下的缓存文件。修改前端并生成 `dist` 后，需要重新压缩 **dist 内的内容**：压缩包根目录应包含 `index.html`、`assets/`、`data/` 和 `asset-manifest.json`，不能再套一层 `dist/`；随后重新构建 Example。

前端包括三页 History 路由、独立模块、数据请求、中文便笺与 localStorage、宿主双向消息。资源路径以 `/` 开头，深层路由刷新时由站点的 SPA 回退重新加载入口。目录和 ZIP 模式使用不同主机名，浏览器存储各自隔离。

替换为 Vue / React 等工程时，将其静态构建产物作为 `dist` 即可；需要服务端运行的 SSR 或 API 后端应独立部署。
