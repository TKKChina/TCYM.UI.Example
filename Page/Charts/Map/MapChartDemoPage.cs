using TCYM.UI.Chart;
using TCYM.UI.Chart.Core;
using TCYM.UI.Chart.Model;
using TCYM.UI.Core;
using TCYM.UI.Core.Routing;
using TCYM.UI.Elements;

namespace Page.Charts.Map;

/// <summary>地图案例共用页面排版；各案例独立配置地图和交互。</summary>
internal abstract class MapChartDemoPage : UIScrollView, IUIRouteLifecycle
{
    private bool _disposed;
    protected UIChart Chart { get; }
    protected UILabel PreviewHelp { get; }

    protected MapChartDemoPage(string title, string subtitle, string description, ChartOption option, ChartRegistry? registry = null)
    {
        UISystem.LoadStyleFile("res://TCYM.UI.Example/Page.Charts.Map.style.css");
        ClassName = "map-chart-demo";
        ShowScrollbar = false;
        Chart = new UIChart(registry ?? ChartModules.CreateDefaultRegistry()) { ClassName = "map-chart-canvas" };
        PreviewHelp = new UILabel
        {
            Text = "画布宽度随容器自适应，高度为 590；可拖动地图，Ctrl＋滚轮或触屏双指缩放。",
            ClassName = "map-chart-preview-help",
        };
        Children =
        [
            new UILabel { Text = title, ClassName = "map-chart-demo-title" },
            new UILabel { Text = subtitle, ClassName = "map-chart-demo-subtitle" },
            new UILabel { Text = description, ClassName = "map-chart-demo-description" },
            new UIView
            {
                ClassName = "map-chart-preview-card",
                Children =
                [
                    new UILabel { Text = "效果预览", ClassName = "map-chart-card-title" },
                    PreviewHelp,
                    Chart,
                ],
            },
        ];
        // 等页面拿到实际尺寸再计算地图布局。
        Chart.SetOption(option, new ChartSetOptionOptions { NotMerge = true, LazyUpdate = true });
    }

    public void OnRouteEnter(string? fromPath) { }

    public void OnRouteLeave(string? toPath)
    {
        if (_disposed) return;
        _disposed = true;
        Chart.Dispose();
    }

    internal static MapChartDemoPage CreateRoute() => new GeoSvgRouteChartDemo();
    internal static MapChartDemoPage CreateFlightSeats() => new FlightSeatMapChartDemo();
    internal static MapChartDemoPage CreateChina() => new ChinaMapChartDemo();
    internal static MapChartDemoPage CreateChongqing() => new ChongqingMapChartDemo();
}
