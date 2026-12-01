using SkiaSharp;
using TCYM.UI.Chart.Model;
using TCYM.UI.Chart.Rendering;

namespace Page.Charts.Sunburst;

/// <summary>按书籍类型、评分和书名展示阅读分布。</summary>
internal sealed class BookDistributionSunburstDemo : SunburstChartDemoPage
{
    private static readonly SKColor Background = SKColor.Parse("#2e2733");
    private static readonly SKColor[] Colors =
    [SKColor.Parse("#ffae57"), SKColor.Parse("#ff7853"), SKColor.Parse("#ea5151"), SKColor.Parse("#cc3f57"), SKColor.Parse("#9a2555")];

    internal BookDistributionSunburstDemo() : base(
        "书籍分布", "按类型和星级展示书籍的层级分布。",
        "深色背景上由内向外显示类型、分类、评分和书名；点击扇区可下钻，点击中心返回。",
        CreateOption()) { }

    private static ChartOption CreateOption()
    {
        // 原例仅对根层按数量降序，其余层保持输入顺序。
        var fiction = Group("虚构", Colors[1],
            Category("小说", Colors[1], Score(5, "疼", "慈悲", "楼下的房客"), Score(4, "虚无的十字架", "无声告白", "童年的终结"), Score(3, "疯癫老人日记")),
            Category("其他", Colors[1], Score(5, "纳博科夫短篇小说全集"), Score(4, "安魂曲", "人生拼图版"), Score(3, "比起爱你，我更需要你")));
        var nonfiction = Group("非虚构", Colors[2],
            Category("设计", Colors[2], Score(5, "无界面交互"), Score(4, "数字绘图的光照与渲染技术", "日本建筑解剖书"), Score(3, "奇幻世界艺术\n&RPG地图绘制讲座")),
            Category("社科", Colors[2], Score(5, "痛点"), Score(4, "卓有成效的管理者", "进化", "后物欲时代的来临"), Score(3, "疯癫与文明")),
            Category("心理", Colors[2], Score(5, "我们时代的神经症人格"), Score(4, "皮格马利翁效应", "受伤的人"), Score(3), Score(2, "迷恋")),
            Category("居家", Colors[2], Score(4, "把房子住成家", "只过必要生活", "北欧简约风格")),
            Category("绘本", Colors[2], Score(5, "设计诗"), Score(4, "假如生活糊弄了你", "博物学家的神秘动物图鉴"), Score(3, "方向")),
            Category("哲学", Colors[2], Score(4, "人生的智慧")),
            Category("技术", Colors[2], Score(5, "代码整洁之道"), Score(4, "Three.js 开发指南")));

        var data = new ChartSunburstData();
        foreach (var root in new[] { fiction, nonfiction }.OrderByDescending(CountBooks)) data.Add(root);
        var option = new ChartOption
        {
            Background = ChartBrush.Solid(Background),
            Tooltip = new() { Show = true, Trigger = ChartTooltipTrigger.Item },
            Series = new ChartSunburstSeriesOption
            {
                Id = "book-distribution", Name = "书籍分布", DataSource = data,
                Center = new("50%", "48%"), Sort = ChartSunburstSort.None,
                Label = new() { Show = true, Formatter = "{b}", MinAngle = 0, Silent = true, RotationMode = ChartSunburstLabelRotation.Radial, Color = ChartBrush.Solid(Background) },
                ItemStyle = new() { BorderColor = ChartBrush.Solid(Background), BorderWidth = 2 },
                Levels =
                [
                    new(),
                    new() { Radius = new(0, 40), Label = new() { RotationMode = ChartSunburstLabelRotation.None } },
                    new() { Radius = new(40, 105) },
                    new()
                    {
                        Radius = new(115, 140),
                        ItemStyle = new() { Color = ChartBrush.Solid(SKColors.Transparent), ShadowBlur = 2, ShadowColor = ChartBrush.Solid(Colors[2]) },
                        Label = new() { RotationMode = ChartSunburstLabelRotation.Tangential, FontSize = 10, Color = ChartBrush.Solid(Colors[0]) },
                    },
                    new()
                    {
                        Radius = new(140, 145),
                        ItemStyle = new() { ShadowBlur = 80, ShadowColor = ChartBrush.Solid(Colors[0]) },
                        Label = new() { Position = "outside", AutoWidth = true },
                    },
                ],
            },
        };
        foreach (var color in Colors) option.Color.Add(ChartBrush.Solid(color));
        return option;
    }

    private static ChartSunburstNode Group(string name, SKColor color, params ChartSunburstNode[] children) => Category(name, color, children);

    private static ChartSunburstNode Category(string name, SKColor color, params ChartSunburstNode[] children)
    {
        var node = new ChartSunburstNode { Name = name, ItemStyle = new() { Color = ChartBrush.Solid(color) } };
        foreach (var child in children) node.Children.Add(child);
        return node;
    }

    private static ChartSunburstNode Score(int stars, params string[] names)
    {
        var color = Colors[5 - stars];
        var score = new ChartSunburstNode
        {
            Name = $"{stars}☆", Label = new() { Color = ChartBrush.Solid(color) },
            Blur = new() { Label = new() { Color = ChartBrush.Solid(color.WithAlpha(128)) } },
        };
        foreach (var name in names)
            score.Children.Add(new ChartSunburstNode
            {
                Name = name, Value = 1,
                ItemStyle = new() { Color = ChartBrush.Solid(color) },
                Label = new() { Color = ChartBrush.Solid(color) },
                Blur = new() { Label = new() { Color = ChartBrush.Solid(color.WithAlpha(128)) } },
            });
        return score;
    }

    private static int CountBooks(ChartSunburstNode node) => node.Children.Count == 0
        ? node.Value.TryGetDouble(out var value) && value > 0 ? 1 : 0
        : node.Children.Sum(CountBooks);
}
