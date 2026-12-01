using SkiaSharp;
using TCYM.UI.Chart.Components.Tooltip;
using TCYM.UI.Chart.Core;
using TCYM.UI.Chart.Data;
using TCYM.UI.Chart.Model;
using TCYM.UI.Chart.Rendering;
using TCYM.UI.Chart.Rendering.Symbols;

namespace Page.Charts.Map;

/// <summary>使用 SVG 平面图坐标显示参观路线和循环移动的标记。</summary>
internal sealed class GeoSvgRouteChartDemo : MapChartDemoPage
{
    private const string MapName = "MacOdrum-LV5-floorplan-web";
    internal const string GeoId = "floor-plan";
    private const string RouteType = "example.geo-route";

    // 原例的 18 个拐点，单位是底图的 SVG 用户坐标，不是窗口像素。
    private static readonly (double X, double Y)[] Route =
    [
        (110.6189462165178, 456.64349563895087),
        (124.10988522879458, 450.8570048730469),
        (123.9272226116071, 389.9520693708147),
        (61.58708083147317, 386.87942320312504),
        (61.58708083147317, 72.8954315876116),
        (258.29514854771196, 72.8954315876116),
        (260.75457021484374, 336.8559607533482),
        (280.5277985253906, 410.2406672084263),
        (275.948185765904, 528.0254369698661),
        (111.06907909458701, 552.795792593471),
        (118.87138231445309, 701.365737015904),
        (221.36468155133926, 758.7870354617745),
        (307.86195445452006, 742.164737297712),
        (366.8489324762834, 560.9895157073103),
        (492.8750778390066, 560.9895157073103),
        (492.8750778390066, 827.9639780566406),
        (294.9255269587053, 827.9639780566406),
        (282.79803391043527, 868.2476088113839),
    ];

    private const string MarkerSymbol =
        "path://M35.5 40.5c0-22.16 17.84-40 40-40s40 17.84 40 40c0 1.6939-.1042 3.3626-.3067 5H35.8067c-.2025-1.6374-.3067-3.3061-.3067-5zm90.9621-2.6663c-.62-1.4856-.9621-3.1182-.9621-4.8337 0-6.925 5.575-12.5 12.5-12.5s12.5 5.575 12.5 12.5a12.685 12.685 0 0 1-.1529 1.9691l.9537.5506-15.6454 27.0986-.1554-.0897V65.5h-28.7285c-7.318 9.1548-18.587 15-31.2715 15s-23.9535-5.8452-31.2715-15H15.5v-2.8059l-.0937.0437-8.8727-19.0274C2.912 41.5258.5 37.5549.5 33c0-6.925 5.575-12.5 12.5-12.5S25.5 26.075 25.5 33c0 .9035-.0949 1.784-.2753 2.6321L29.8262 45.5h92.2098z";

    internal GeoSvgRouteChartDemo() : this(CreateRegistry()) { }

    private GeoSvgRouteChartDemo(ChartRegistry registry) : base(
        "GEO路径图(SVG)",
        "在 MacOdrum 图书馆五层 SVG 平面图上显示参观路线。",
        "标记沿点线路线以每秒 80 个逻辑像素移动；可拖动平移，按 Ctrl＋滚轮或用双指缩放。",
        CreateOption(registry), registry) { }

    internal static ChartRegistry CreateRegistry()
    {
        var registry = ChartModules.CreateDefaultRegistry();
        registry.Maps.RegisterSvg(MapName, MapChartAssets.ReadSvg(MapName + ".svg"));
        registry.RegisterSeriesView(new RouteViewFactory());
        return registry;
    }

    internal static ChartOption CreateOption(ChartRegistry registry)
    {
        if (!registry.Maps.TryGet(MapName, out var map))
            throw new InvalidOperationException("请先注册 SVG 平面图。");

        // 只用 SVG 的真实区域名提供提示，不虚构区域数值。
        var regions = new ChartDataTable().AddDimension("value");
        foreach (var region in map.Regions)
            regions.AddItem([ChartValue.Null], key: region.Key, name: region.Name);

        var option = new ChartOption
        {
            Background = ChartBrush.Solid(SKColors.White),
            Title = new() { Text = "Visit Route", Left = "center", Bottom = 10 },
            Tooltip = new()
            {
                Trigger = ChartTooltipTrigger.Item,
                FormatterCallback = static (in ChartTooltipFormatterContext context) =>
                    ChartTooltipContent.FromText(context.Parameters.Count > 0 ? context.Parameters[0].Name ?? "" : ""),
            },
            Geo = new() { Id = GeoId, Map = MapName, Roam = true, Bottom = 44 },
        };
        option.Series.Add(new ChartMapSeriesOption
        {
            Id = "floor-rooms", GeoId = GeoId, DataSource = regions,
            Emphasis = new() { Disabled = true },
        });
        option.Series.Add(new RouteOverlayOption { Id = "visit-route", Name = "Route", Z = 3 });
        return option;
    }

    // 框架还没有独立 Geo Lines 系列；示例通过公开扩展接口绘制覆盖层，地图仍使用原生 Geo。
    private sealed class RouteOverlayOption : ChartSeriesOption
    {
        public override string SeriesType => RouteType;
        public override string? DefaultCoordinateSystemType => "geo";

        public override RouteOverlayOption Clone()
        {
            var clone = new RouteOverlayOption();
            CopySeriesTo(clone);
            return clone;
        }
    }

    private sealed class RouteViewFactory : IChartSeriesViewFactory
    {
        public string SeriesType => RouteType;
        public IChartSeriesView CreateView() => new RouteView();
    }

    private sealed class RouteView : ChartSeriesView<RouteOverlayOption>
    {
        private const double Speed = 80;
        private ChartFrameTask? _motion;
        private double _progress;
        private double _lastPathLength;
        private TimeSpan? _lastFrame;

        protected override void Update(ChartBuildContext context, RouteOverlayOption option, int seriesIndex, ChartViewUpdate update)
        {
            _motion?.Cancel();
            _motion = null;
            Root.Clear();
            Root.Silent = true; // 路线只是装饰；从标记或点线处开始拖动仍由地图处理。
            Root.Z = option.Z ?? 3;
            // 公开视图回调从引擎获得只读坐标代理，应通过接口转换，而不是强转具体 Geo 类型。
            if (option.Show == false || !context.TryGetCoordinateSystem(GeoId, out var geo)
                || geo.Type != "geo" || geo.Bounds.Width <= 0 || geo.Bounds.Height <= 0)
                return;

            Root.ClipRect = geo.Bounds;
            var points = Route.Select(p => geo.DataToPoint(new(p.X, p.Y))).ToArray();
            using var path = new SKPathBuilder();
            path.MoveTo(points[0]);
            var lengths = new double[points.Length];
            for (var i = 1; i < points.Length; i++)
            {
                path.LineTo(points[i]);
                lengths[i] = lengths[i - 1] + SKPoint.Distance(points[i - 1], points[i]);
            }
            Root.Add(new ChartPathElement(path.Detach())
            {
                Id = "visit-route:path",
                Style = new()
                {
                    Stroke = ChartBrush.Solid(SKColor.Parse("#c46e54")),
                    StrokeWidth = 5,
                    LineDash = [5, 5],
                },
            });

            var totalLength = lengths[^1];
            if (totalLength <= 0) return;
            var markerStyle = new ChartStyle { Fill = ChartBrush.Solid(SKColor.Parse("#a10000")) };
            var symbol = ChartSymbolFactory.Create(MarkerSymbol, new SKRect(-10, -6, 10, 6), markerStyle);
            var marker = symbol.Element ?? throw new InvalidOperationException("无法创建参观路线的移动标记。");
            marker.Id = "visit-route:marker";
            Root.Add(marker);

            // 重建时保留路线进度。缩放改变路径长度，但不改变标记的屏幕速度。
            var scheduler = context.FrameScheduler;
            var startTime = scheduler.Elapsed;
            if (_lastFrame is { } lastFrame && _lastPathLength > 0)
                _progress = (_progress + Math.Max(0, (startTime - lastFrame).TotalSeconds) * Speed / _lastPathLength) % 1;
            _lastPathLength = totalLength;
            var initialDistance = _progress * totalLength;
            Place(initialDistance, startTime);
            var commands = context.Commands;
            _motion = scheduler.Schedule(elapsed =>
            {
                if (!Root.Visible) return false;
                var distance = (initialDistance + Math.Max(0, (elapsed - startTime).TotalSeconds) * Speed) % totalLength;
                Place(distance, elapsed);
                commands.RequestRender();
                return true;
            });

            void Place(double distance, TimeSpan elapsed)
            {
                _progress = distance / totalLength;
                _lastFrame = elapsed;
                var end = 1;
                while (end < lengths.Length - 1 && distance >= lengths[end]) end++;
                var span = lengths[end] - lengths[end - 1];
                if (span <= 0) return;
                var from = points[end - 1];
                var direction = points[end] - from;
                var progress = (float)((distance - lengths[end - 1]) / span);
                marker.X = from.X + direction.X * progress;
                marker.Y = from.Y + direction.Y * progress;
                // SVG 标记原图朝上；Skia 正角度顺时针，因此向右的路线对应 90°。
                marker.Rotation = MathF.Atan2(direction.Y, direction.X) * 180 / MathF.PI + 90;
            }
        }

        public override ChartViewRemoval Remove(ChartBuildContext context, ChartViewUpdate update)
        {
            _motion?.Cancel();
            _motion = null;
            return ChartViewRemoval.Custom(0);
        }

        public override void Dispose()
        {
            _motion?.Cancel();
            _motion = null;
            base.Dispose();
        }
    }
}
