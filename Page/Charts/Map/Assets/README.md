# SVG 地图素材

- [MacOdrum-LV5-floorplan-web.svg](https://echarts.apache.org/examples/data/asset/geo/MacOdrum-LV5-floorplan-web.svg)：Apache ECharts [GEO 路径图](https://echarts.apache.org/examples/zh/editor.html?c=geo-svg-lines) 的底图。
- [flight-seats.svg](https://echarts.apache.org/examples/data/asset/geo/flight-seats.svg)：Apache ECharts [航班选座](https://echarts.apache.org/examples/zh/editor.html?c=geo-seatmap-flight) 的底图。

这里嵌入的是适配原生地图 SVG 静态子集的版本：保留原绘图坐标、变换和区域名；编辑器元数据及未使用的定义不嵌入，普通文字预先转为矢量轮廓。平面图去掉了经几何边界检查不影响绘图的打印裁剪；座位图以可见图形的边界补全 `viewBox`，仅为具名座位中原为 `fill="none"` 的闭合路径补白色填充，以便保留轮廓并让选中颜色填满座位。未具名装饰及开放路径不受影响。不在运行时加载网络资源。

上游：[Apache ECharts Examples](https://github.com/apache/echarts-examples) · [Apache License 2.0](https://www.apache.org/licenses/LICENSE-2.0)。
