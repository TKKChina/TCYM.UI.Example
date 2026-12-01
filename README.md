# TCYM.UI.Example

TCYM.UI.Example 是一个可独立构建和运行的 TCYM.UI 示例工程，用于对外展示基础组件、声明式路由、Chart 图表、数据绑定、布局与样式、SDL3 输入事件及跨平台窗口能力。

项目通过 NuGet 引用 [TCYM.UI 0.1.1.26](https://www.nuget.org/packages/TCYM.UI/0.1.1.26)、[TCYM.UI.Chart 0.1.1.27](https://www.nuget.org/packages/TCYM.UI.Chart/0.1.1.27) 和独立扩展 [TCYM.UI.WebView 0.1.1.2](https://www.nuget.org/packages/TCYM.UI.WebView/0.1.1.2)。不依赖上级源码目录，可独立构建和发布。`TCYM.UI` 已内置 Generator analyzer。此仓库仅展示公开组件，不包含 Pro 示例及其运行依赖。

## 文档地址

[https://tcym.top:8035/tcym/UI/Doc/index.html](https://tcym.top:8035/tcym/UI/Doc/index.html)

## 演示视频

[![TCYM.UI.Example 演示视频](Assets/Images/demo-video-preview.gif)](demovideo.mp4)

点击上方预览图打开演示视频，或下载 [demovideo.mp4](demovideo.mp4) 查看。

## 环境要求

- 项目同时面向 .NET 8 和 .NET 10，推荐使用 .NET 10 SDK 构建
- 运行框架依赖版本，建议安装 .NET 8.0.33 或 .NET 10.0.14 及以上的对应 Runtime；自包含或 Native AOT 发布包无需单独安装 Runtime
- Windows、Linux 或 macOS 桌面环境
- `TCYM.UI` NuGet 包已包含 Windows、Linux 和 macOS 对应的 SDL3 与 SkiaSharp 4.152.1 本地运行库
- WebView 在 Windows x64/arm64 需要 WebView2 Runtime；Linux 的 X11 / 原生 Wayland 需要 GTK 3 和 WebKitGTK 4.1。macOS 暂无公开 WebView 后端，Linux ARM64 / 原生 Wayland 请在目标设备验证

## 演示内容

- 应用结构：登录后进入组件总览，支持中英文名称搜索、按分类筛选和卡片跳转；侧栏跟随当前页面，支持滚动和返回顶部
- 渲染与线程：Windows D3D12、跨平台 OpenGL/CPU 后端，以及窗口级多线程渲染
- 基础组件：Collapse 折叠面板（手风琴、嵌套与自定义样式）、Tabs 标签页内容惰性创建与缓存，以及 Button、Anchor、Menu、Table、Tree 等
- 数据绑定：Binding V2 强类型属性、双向与集合绑定、相对源、内联转换与计算式源属性
- 数据录入：Input 前后缀间距、Select 弹层滚动条配置，以及 Autocomplete、Cascader、TreeSelect、DatePicker、TimePicker 等
- 数据展示与反馈：Timeline 节点的同步／异步点击回调、Modal 正文样式，以及 Badge、Carousel、Notification、Progress、Watermark 等
- CSS 能力：滚动条宽度和配色、`@import`、变量、`:has()`、结构与函数伪类、动画、过渡、2D/3D transform、`text-shadow` 和 `user-select`
- Chart 图表：保留 Line、Bar、Pie、Gauge、Scatter、Candlestick、Radar、Graph、Tree、Treemap；新增 Sunburst 旭日图，以及 Map 全国、重庆、SVG 路径图和航班选座
- SDL3 能力：触控笔、触摸、文件拖放、手柄/摇杆输入和窗口状态事件
- 其他组件：WebView 单页 HTML 与完整离线前端工程、分隔面板、虚拟滚动、文件选择、USB 摄像头等

## 目录说明

- `Assets`：示例所需图片、字体等资源
- `Page/component`：公开基础组件演示代码
- `Page/component/Home`：组件总览、搜索分类与示例导航
- `Page/Charts`：TCYM.UI.Chart 图表示例和公开演示资源
- `Page/Layout`：登录、全局路由与主布局代码
- `Page/component/WebView/Frontend`：离线前端源码、静态产物和内嵌 ZIP
- `Libs`：TCYM.UI 相关许可文件
- `publish-aot.bat`：基于 .NET 10 和 AotAnywhere 的跨平台 Native AOT 发布脚本
- `publish-.net8-aot.bat`：对应的 .NET 8 Native AOT 发布脚本
- `Program.cs`：示例程序入口

## 构建与运行

在仓库根目录执行：

```bash
dotnet restore TCYM.UI.Example.csproj
dotnet build TCYM.UI.Example.csproj -c Release --no-restore
dotnet run --project TCYM.UI.Example.csproj --framework net10.0
```

也可以运行 .NET 8 目标：

```bash
dotnet run --project TCYM.UI.Example.csproj --framework net8.0
```

## Binding V2

`TCYM.UI` 包已包含源生成器，无需单独引用 `TCYM.UI.Generator`，也无需在入口手动调用生成的初始化方法。完整示例位于 `Page/component/Binding`。

示例包含控件自身与父级／祖先上下文绑定，以及 `Convert` 内联转换。计算式 `SourceProperty` 可随依赖属性变化更新目标；需要双向写回时仍应绑定到单个可写属性。

自定义组件应在定义组件的项目中声明为 `partial`，并使用 `[BindingProperty]` 标记目标属性；需要自动扫描安全公开属性时，在该项目添加 `[assembly: GenerateBindingProperties]`。程序集特性只对当前项目生效。

## WebView 示例

从“其他 → WebView”进入，同一页面提供两个标签：

- **基础用法**：加载内嵌 HTML，演示网页导航、JavaScript、字符串/JSON 双向消息与加载提示，也可以手动打开在线网页。
- **前端工程（ZIP / 目录）**：同一套静态前端可从程序集内嵌 ZIP 或输出目录的 `WebViewFrontend` 加载，包含多页路由、静态资源和宿主消息。不需要启动 HTTP 服务或解压 ZIP。

切换标签或离开示例时会关闭当前浏览器实例。正常构建直接使用仓库内的前端产物，不需要 Node.js；修改前端时见[前端工程说明](Page/component/WebView/Frontend/README.md)。

入口已在 `UISystem.Initialize` 前调用 `UIWebViewRuntime.PrepareNativeHosting()`，以准备原生 Wayland 宿主。浏览器引擎由系统提供，Native AOT 不会将 WebView2 Runtime 或 WebKitGTK 打入程序。

## Native AOT 发布

项目使用 `StuDev.AotAnywhere 1.0.4`，发布脚本默认基于 `net10.0`，可在 Windows 上交叉发布 Windows、Linux 和 macOS 的 x64/arm64 版本：

```bat
publish-aot.bat
```

也可以只发布单个平台：

```bat
publish-aot.bat win-x64
publish-aot.bat linux-arm64
publish-aot.bat osx-arm64
```

使用 .NET 8 发布时执行：

```bat
publish-.net8-aot.bat win-x64
```

两套脚本的发布结果分别整理到：

```text
bin/Release/net10.0/publish/<RID>-AOT/
bin/Release/net8.0/publish/<RID>-AOT/
```

发布包中的 `WebViewFrontend/` 用于目录模式，ZIP 模式使用可执行程序内嵌的同一套资源。WebView 仍依赖相应平台的浏览器引擎；公开示例无需安装 Pro 或 FFmpeg 依赖。

构建时会将 .NET 8 和 .NET 10 的 Native AOT 工具链及运行时包提升到至少 8.0.33 和 10.0.14，以包含 [CVE-2026-111497](https://github.com/advisories/GHSA-p3jp-9v83-76w9) 的修复。更高的 SDK 补丁版本保持不变。使用旧工具链生成的 AOT 或自包含发布包需要重新发布，更新系统 Runtime 不会替换其中的运行时。

## 许可证说明

- 示例源码使用 MIT License，见根目录 LICENSE。
- TCYM.UI 相关包请按随附许可证使用，见 `Libs/LICENSE-TCYM.UI.txt`。
- SVG 地图素材的来源与许可见[地图资源说明](Page/Charts/Map/Assets/README.md)。
