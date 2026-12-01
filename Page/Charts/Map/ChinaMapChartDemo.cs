using SkiaSharp;
using TCYM.UI.Chart.Components.Tooltip;
using TCYM.UI.Chart.Core;
using TCYM.UI.Chart.Data;
using TCYM.UI.Chart.Maps;
using TCYM.UI.Chart.Model;
using TCYM.UI.Chart.Rendering;

namespace Page.Charts.Map;

/// <summary>使用本地 GeoJSON 展示全国省级行政区。</summary>
internal sealed class ChinaMapChartDemo : MapChartDemoPage
{
    private const string MapName = "china";
    // 缓存解析后的底图；每个图表仍有独立的选中和漫游状态。
    private static readonly Lazy<(ChartRegistry Registry, ChartMapResource Resource)> Map = new(RegisterMap);

    internal ChinaMapChartDemo() : this(CreatePageOptions()) { }

    private ChinaMapChartDemo((ChartOption Option, ChartRegistry Registry) page) : base(
        "全国地图",
        "使用项目内的 china.json 绘制省级行政区。",
        "悬停查看行政区全名，点击选择区域；拖动平移，Ctrl＋滚轮或触屏双指缩放。",
        page.Option, page.Registry) { }

    internal static (ChartOption Option, ChartRegistry Registry) CreatePageOptions() =>
        (CreateOption(), Map.Value.Registry);

    private static (ChartRegistry Registry, ChartMapResource Resource) RegisterMap()
    {
        var registry = ChartModules.CreateDefaultRegistry();
        // 默认按 GeoJSON 的 adcode 匹配区域。
        var resource = registry.Maps.RegisterGeoJson(MapName, MapChartAssets.ReadGeoJson("china.json"));
        return (registry, resource);
    }

    private static ChartOption CreateOption()
    {
        // 仅绑定名称用于 Tooltip，保留空值，不给这张底图虚构统计数据。
        var areas = new ChartDataTable().AddDimension("value");
        foreach (var region in Map.Value.Resource.Regions)
            if (region.Name.Length > 0)
                areas.AddItem([null], key: region.Key, name: region.Name);

        return new ChartOption
        {
            Background = ChartBrush.Solid(SKColor.Parse("#f8fafc")),
            Tooltip = new()
            {
                Trigger = ChartTooltipTrigger.Item,
                Confine = true,
                FormatterCallback = static (in ChartTooltipFormatterContext context) =>
                    ChartTooltipContent.FromText(context.Parameters.Count == 0 ? "" : context.Parameters[0].Name ?? ""),
            },
            Series = new ChartMapSeriesOption
            {
                Id = "china-map", Name = "全国地图", Map = MapName, DataSource = areas,
                Roam = true, SelectedMode = ChartSeriesSelectedMode.Single,
                Label = new() { Show = true, FontSize = 12, Color = ChartBrush.Solid(SKColor.Parse("#263b52")) },
                LabelLayout = new() { HideOverlap = true },
                ItemStyle = new()
                {
                    Color = ChartBrush.Solid(SKColor.Parse("#d4e8fa")),
                    BorderColor = ChartBrush.Solid(SKColor.Parse("#6b91b2")),
                    BorderWidth = 0.8f,
                },
                Emphasis = new() { ItemStyle = new() { Color = ChartBrush.Solid(SKColor.Parse("#a4cff5")) } },
                Select = new() { ItemStyle = new() { Color = ChartBrush.Solid(SKColor.Parse("#f4c879")) } },
                Regions =
                [
                    // 原文件的无名海域边界保留几何，不显示名称或提示。
                    new()
                    {
                        Key = "100000_JD",
                        ItemStyle = new()
                        {
                            Color = ChartBrush.Solid(SKColor.Parse("#6b91b2")),
                            BorderWidth = 0,
                        },
                        Label = new() { Show = false },
                    },
                ],
            },
        };
    }
}
