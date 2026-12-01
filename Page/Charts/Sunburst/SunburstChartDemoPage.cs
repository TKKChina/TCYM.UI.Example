using TCYM.UI.Chart;
using TCYM.UI.Chart.Core;
using TCYM.UI.Chart.Model;
using TCYM.UI.Core;
using TCYM.UI.Core.Routing;
using TCYM.UI.Elements;

namespace Page.Charts.Sunburst;

/// <summary>旭日图示例共享页面排版和图表生命周期，配置由每个示例单独创建。</summary>
internal abstract class SunburstChartDemoPage : UIScrollView, IUIRouteLifecycle
{
    private bool _disposed;
    protected UIChart Chart { get; }

    protected SunburstChartDemoPage(string title, string subtitle, string description, ChartOption option)
    {
        UISystem.LoadStyleFile("res://TCYM.UI.Example/Page.Charts.Sunburst.style.css");
        ShowScrollbar = false;
        Chart = new UIChart(ChartModules.CreateDefaultRegistry()) { ClassName = "sunburst-chart-canvas" };
        ClassName = "sunburst-chart-demo";
        Children =
        [
            new UILabel { Text = title, ClassName = "sunburst-chart-demo-title" },
            new UILabel { Text = subtitle, ClassName = "sunburst-chart-demo-subtitle" },
            new UILabel { Text = description, ClassName = "sunburst-chart-demo-description" },
            new UIView
            {
                ClassName = "sunburst-chart-preview-card",
                Children =
                [
                    new UILabel { Text = "效果预览", ClassName = "sunburst-chart-card-title" },
                    new UILabel { Text = "画布宽度随容器自适应，高度为 590；点击扇区下钻，点击中心返回。", ClassName = "sunburst-chart-preview-help" },
                    new UIScrollView
                    {
                        ClassName = "sunburst-chart-preview-scroll",
                        ShowScrollbar = false,
                        Children = [Chart],
                    },
                ],
            },
        ];
        Chart.SetOption(option, new ChartSetOptionOptions { NotMerge = true, LazyUpdate = true });
    }

    public void OnRouteEnter(string? fromPath) { }

    public void OnRouteLeave(string? toPath)
    {
        if (_disposed) return;
        _disposed = true;
        Chart.Clear();
        Chart.Dispose();
    }

    internal static SunburstChartDemoPage CreateClassics() => new ChineseClassicsSunburstDemo();
    internal static SunburstChartDemoPage CreateLandResources() => new LandResourcesSunburstDemo();
    internal static SunburstChartDemoPage CreateHealthcare() => new HealthcareSunburstDemo();
    internal static SunburstChartDemoPage CreateBookDistribution() => new BookDistributionSunburstDemo();
}
