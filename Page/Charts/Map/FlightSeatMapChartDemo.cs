using SkiaSharp;
using TCYM.UI.Chart.Components.Tooltip;
using TCYM.UI.Chart.Core;
using TCYM.UI.Chart.Data;
using TCYM.UI.Chart.Model;
using TCYM.UI.Chart.Rendering;
using TCYM.UI.Chart.Series;

namespace Page.Charts.Map;

/// <summary>将 SVG 的座位名称关联到地图数据，实现航班选座。</summary>
internal sealed class FlightSeatMapChartDemo : MapChartDemoPage
{
    private const string MapName = "flight-seats";
    private const string SeriesId = "flight-seat-map";
    private static readonly string[] OccupiedSeats = ["26E", "26D", "26C", "25D", "23C", "21A", "20F"];
    private readonly string[] _seatNames;

    internal FlightSeatMapChartDemo() : this(CreatePageOptions()) { }

    private FlightSeatMapChartDemo((ChartOption Option, ChartRegistry Registry, string[] SeatNames) page) : base(
        "航班选座(SVG)",
        "按 SVG 中的座位编号完成悬停、选中和取消选中。",
        "点击白色座位可选中（绿色），再次点击可取消。红色座位已被占用，不可点击；支持拖动和 Ctrl＋滚轮缩放。",
        page.Option,
        page.Registry)
    {
        _seatNames = page.SeatNames;
        PreviewHelp.Text = "已选座位：未选择";
        Chart.SemanticEvent += HandleSelectionChanged;
    }

    internal static (ChartOption Option, ChartRegistry Registry, string[] SeatNames) CreatePageOptions()
    {
        var registry = ChartModules.CreateDefaultRegistry();
        var map = registry.Maps.RegisterSvg(MapName, MapChartAssets.ReadSvg("flight-seats.svg"));
        // 原 SVG 还包含四个 seat_* 编号；与普通座位同样保留，避免漏报已选区域。
        var seatNames = map.Regions.Select(region => region.Key)
            .OrderBy(name => name.Length).ThenBy(name => name, StringComparer.Ordinal).ToArray();
        var occupiedSet = OccupiedSeats.ToHashSet(StringComparer.Ordinal);
        if (!occupiedSet.IsSubsetOf(seatNames))
            throw new InvalidOperationException("航班座位图缺少已占用座位的 SVG 编号。");

        var data = new ChartDataTable().AddDimension("value");
        foreach (var name in seatNames)
            data.AddItem([ChartValue.Null], name: name, key: name, rawItem: new SeatSelection(occupiedSet.Contains(name)));

        var green = ChartBrush.Solid(SKColors.Green);
        var occupiedColor = ChartBrush.Solid(SKColor.Parse("#bf0e08"));
        var option = new ChartOption
        {
            Animation = new() { Enabled = false },
            Tooltip = new()
            {
                Show = true, Trigger = ChartTooltipTrigger.Item, Confine = true,
                FormatterCallback = static (in ChartTooltipFormatterContext context) => ChartTooltipContent.FromText(
                    context.Parameters.Count == 0 ? "" : $"座位：{context.Parameters[0].Name}"),
            },
            Geo = new()
            {
                Id = "flight-cabin", Map = MapName, Roam = true,
                Left = "2.5%", Right = "2.5%", Top = "2.5%", Bottom = "2.5%",
            },
            // Geo 负责坐标与漫游；绑定同一 Geo 的 Map 系列负责座位样式及多选。
            Series = new ChartMapSeriesOption
            {
                Id = SeriesId, Name = "航班座位", GeoId = "flight-cabin",
                DataSource = data, SelectedMode = ChartSeriesSelectedMode.Multiple,
                ItemStyle = new() { Color = ChartBrush.Solid(SKColors.White) },
                Emphasis = new() { ItemStyle = new() { Color = null, BorderColor = green, BorderWidth = 2 } },
                Select = new() { ItemStyle = new() { Color = green, BorderColor = ChartBrush.Solid(SKColors.Black), BorderWidth = 1 } },
                Regions = OccupiedSeats.Select(name => new ChartMapRegionOption
                {
                    Key = name, Silent = true, ItemStyle = new() { Color = occupiedColor },
                }).ToArray(),
            },
        };
        return (option, registry, seatNames);
    }

    private void HandleSelectionChanged(object? sender, ChartSemanticEventArgs e)
    {
        if (e.Type != ChartSeriesSelectionAction.SelectionChangedEventType || e.Payload is not ChartSeriesSelectionChangedEventPayload selection)
            return;

        var indices = selection.Selected.FirstOrDefault(series => series.SeriesId == SeriesId)?.DataIndices;
        var selected = indices?.Where(index => (uint)index < (uint)_seatNames.Length).Select(index => _seatNames[index]).ToArray() ?? [];
        PreviewHelp.Text = selected.Length == 0 ? "已选座位：未选择" : $"已选座位（{selected.Length}）：{string.Join("、", selected)}";
    }

    private sealed record SeatSelection(bool Occupied) : IChartImmutableDataValue, IChartDataItemSelection
    {
        public bool? Selected => null;
        public bool? SelectDisabled => Occupied;
    }
}
