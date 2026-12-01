using SkiaSharp;
using TCYM.UI.Chart.Components.Tooltip;
using TCYM.UI.Chart.Core;
using TCYM.UI.Chart.Data;
using TCYM.UI.Chart.Maps;
using TCYM.UI.Chart.Model;
using TCYM.UI.Chart.Rendering;

namespace Page.Charts.Map;

/// <summary>使用本地 GeoJSON 展示重庆各区县。</summary>
internal sealed class ChongqingMapChartDemo : MapChartDemoPage
{
    private const string MapName = "chongqing";
    // 复用已解析的区县边界，不在每次切回页面时重新解析原始文件。
    private static readonly Lazy<(ChartRegistry Registry, ChartMapResource Resource)> Map = new(RegisterMap);

    internal ChongqingMapChartDemo() : this(CreatePageOptions()) { }

    private ChongqingMapChartDemo((ChartOption Option, ChartRegistry Registry) page) : base(
        "重庆地图",
        "使用项目内的 chongqing.json 绘制区县边界。",
        "区县名称重叠时自动隐藏部分标签，悬停仍可查看全名；点击选中，缩放后可查看更细的边界。",
        page.Option, page.Registry) { }

    internal static (ChartOption Option, ChartRegistry Registry) CreatePageOptions() =>
        (CreateOption(), Map.Value.Registry);

    private static (ChartRegistry Registry, ChartMapResource Resource) RegisterMap()
    {
        var registry = ChartModules.CreateDefaultRegistry();
        var resource = registry.Maps.RegisterGeoJson(MapName, MapChartAssets.ReadGeoJson("chongqing.json"));
        return (registry, resource);
    }

    private static ChartOption CreateOption()
    {
        // 按行政编码绑定原始名称；地图本身没有统计值。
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
                Id = "chongqing-map", Name = "重庆地图", Map = MapName, DataSource = areas,
                Roam = true, SelectedMode = ChartSeriesSelectedMode.Single,
                Label = new() { Show = true, FontSize = 12, Color = ChartBrush.Solid(SKColor.Parse("#28413c")) },
                LabelLayout = new() { HideOverlap = true },
                ItemStyle = new()
                {
                    Color = ChartBrush.Solid(SKColor.Parse("#d1ebe2")),
                    BorderColor = ChartBrush.Solid(SKColor.Parse("#639a8c")),
                    BorderWidth = 0.8f,
                },
                Emphasis = new() { ItemStyle = new() { Color = ChartBrush.Solid(SKColor.Parse("#a0d6c5")) } },
                Select = new() { ItemStyle = new() { Color = ChartBrush.Solid(SKColor.Parse("#f4c879")) } },
            },
        };
    }
}
