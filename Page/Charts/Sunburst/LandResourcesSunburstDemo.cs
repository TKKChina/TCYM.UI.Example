using SkiaSharp;
using TCYM.UI.Chart.Model;
using TCYM.UI.Chart.Rendering;

namespace Page.Charts.Sunburst;

/// <summary>资源环境承载能力与国土空间开发适宜性的层级评价。</summary>
internal sealed class LandResourcesSunburstDemo : SunburstChartDemoPage
{
    internal LandResourcesSunburstDemo() : base(
        "土地资源", "按评价类别展示资源环境与国土空间开发指标。",
        "不同颜色表示评价类别及指标；内、中、外三个层级分别设置半径和标签样式。",
        CreateOption()) { }

    private static ChartOption CreateOption()
    {
        var data = new ChartSunburstData();
        var resources = Node("资源环境承载能力评价", "#c23531");
        resources.Children.Add(Group("土地资源评价", "#2f4554",
            ["土壤条件评价"], ["坡度地形评价"]));
        resources.Children.Add(Group("水资源评价", "#61a0a8",
            ["降水量评价"], ["水资源总量评价"]));
        resources.Children.Add(Group("海洋资源评价", "#c4ccd3",
            ["海洋牧场条件评价"], ["港口资源条件评价"]));
        resources.Children.Add(Group("环境评价", "#bda29a",
            ["光热条件评价", "土壤环境容量评价", "海洋牧场环境评价"],
            ["大气环境容量评价", "水环境容量评价"]));
        resources.Children.Add(Group("生态评价", "#749f83",
            ["生物多样性维护重要性", "水源涵养重要性", "水土保持重要性", "防风固沙重要性", "海岸防护功能重要性"],
            ["水土流失敏感性", "沙漠化敏感性", "石漠化敏感性", "海岸侵蚀敏感性", "盐渍化敏感性"]));
        resources.Children.Add(Group("灾害评价", "#91c7ae",
            ["气象灾害风险评价", "海洋灾害风险评价"],
            ["地震危险性评价", "地质灾害易发性评价"]));
        data.Add(resources);

        var suitability = Node("国土空间开发适宜性评价", "#d48265");
        suitability.Children.Add(Node("生态保护重要性评价", "#dd4c51", 1));
        suitability.Children.Add(Node("农业生产适宜性评价", "#c94a44", 1));
        suitability.Children.Add(Node("城镇建设适宜性评价", "#dd4c51", 1));
        data.Add(suitability);

        var inner = BoldLabel(18);
        inner.RotationMode = ChartSunburstLabelRotation.Tangential;
        var middle = BoldLabel(18);
        middle.Align = ChartTextAlign.Center;
        var outside = BoldLabel(16);
        outside.Position = "outside";
        outside.AutoWidth = true;
        outside.Silent = false;

        return new ChartOption
        {
            Background = Color("#ffffff"),
            Series = new ChartSunburstSeriesOption
            {
                Name = "土地资源", DataSource = data, StartAngle = 73,
                Radius = new(0, "95%"), Sort = ChartSunburstSort.None,
                Label = new() { MinAngle = 0, Silent = true },
                Levels =
                [
                    new(),
                    new() { Radius = new("0%", "28%"), ItemStyle = new() { BorderWidth = 2 }, Label = inner },
                    new() { Radius = new("30%", "60%"), Label = middle },
                    new() { Radius = new("60%", "62%"), ItemStyle = new() { BorderWidth = 3 }, Label = outside },
                ],
            },
        };
    }

    /// <summary>原数据将每个评价组的指标分为橙色和灰色两类。</summary>
    private static ChartSunburstNode Group(string name, string color, string[] orange, string[] gray)
    {
        var group = Node(name, color);
        foreach (var item in orange) group.Children.Add(Node(item, "#ca8622", 1));
        foreach (var item in gray) group.Children.Add(Node(item, "#6e7074", 1));
        return group;
    }

    private static ChartSunburstNode Node(string name, string color, double? value = null)
    {
        var node = new ChartSunburstNode { Name = name, ItemStyle = new() { Color = Color(color) } };
        if (value is { } number) node.Value = number;
        return node;
    }

    private static ChartSunburstLabelOption BoldLabel(float size) => new()
    {
        Formatter = "{bold|{b}}",
        Rich = new() { ["bold"] = new ChartTextStyle { FontSize = size, FontWeight = 700 } },
    };

    private static ChartBrush Color(string hex) => ChartBrush.Solid(SKColor.Parse(hex));
}
