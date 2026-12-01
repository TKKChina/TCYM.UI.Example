using SkiaSharp;
using TCYM.UI.Chart.Model;
using TCYM.UI.Chart.Rendering;

namespace Page.Charts.Sunburst;

/// <summary>按经、史、子、集展示国学书目和推荐说明。</summary>
internal sealed class ChineseClassicsSunburstDemo : SunburstChartDemoPage
{
    internal ChineseClassicsSunburstDemo() : base(
        "国学书目推荐", "通过旭日图展示国学书目的四个分类。",
        "内环显示经、史、子、集，中环显示书名，外环显示推荐说明；悬停时突出当前节点及其祖先。",
        CreateOption()) { }

    private static ChartOption CreateOption()
    {
        // 每组依次填写：书名、推荐说明、书名颜色、说明颜色。
        var data = new ChartSunburstData()
            .Add(Category("经", "#187a2f", [
                ("论语", "半部《论语》治天下", "#3aa255", "#3aa255"),
                ("孟子", "孟文如潮\n传统散文写作之高峰", "#5e9a80", "#5e9a80"),
                ("大学", "孔氏之遗书，初学入德之门", "#3aa255", "#3aa255"),
                ("中庸", "善读中庸者，\n只得此一卷书，终身用不尽", "#5e9a80", "#5e9a80"),
                ("书经（尚书）", "中国第一部古典文集和最早的历史文献", "#3aa255", "#3aa255"),
                ("礼记", "《礼记》为七十子后学之书，又多存礼家旧籍。\n读之，既可知孔门之经义，\n又可考古代之典章，实为可贵。", "#5e9a80", "#5e9a80"),
                ("易经", "群经之首，大道之源", "#3aa255", "#3aa255"),
                ("诗经", "诗三百，一言以蔽之，思无邪", "#5e9a80", "#5e9a80"),
            ]))
            .Add(Category("史", "#FFA500", [
                ("战国策", "一部全面展现战国历史的重要典籍", "#FFDEAD", "#FFDEAD"),
                ("左传", "左氏之传，史之极也。\n文采若云月，高深若山海", "#EEDC82", "#EEDC82"),
                ("史记", "史家之绝唱，无韵之离骚", "#FFDEAD", "#FFDEAD"),
                ("汉书", "中国第一部纪传体断代史", "#EEDC82", "#EEDC82"),
                ("后汉书", "与《史记》、《汉书》、《三国志》合称“前四史”", "#FFDEAD", "#FFDEAD"),
                ("三国志", "三国对峙的纪传体国别史，\n《三国演义》的创作源泉", "#EEDC82", "#EEDC82"),
                ("资治通鉴\n通鉴纪事本末", "鉴前世之兴衰，考当今之得失", "#FFDEAD", "#FFDEAD"),
                ("宋元明史纪事本末", "中国古代断代纪事本末体史书", "#EEDC82", "#EEDC82"),
            ]))
            .Add(Category("子", "#0aa3b5", [
                ("老子（道德经）", "内圣外王之学", "#9db2b7", "#9d977f"),
                ("庄子", "汪洋捭阖，仪态万方，\n晚周诸子之作，莫能先也", "#76c0cb", "#039fb8"),
                ("墨子", "战国百家中墨家的经典，\n墨家曾与儒家同称‘显学’", "#9db2b7", "#9d977f"),
                ("荀子", "战国后期儒家学派最重要的著作", "#76c0cb", "#039fb8"),
                ("韩非子", "先秦说理散文论辩艺术的优秀代表", "#9db2b7", "#9d977f"),
            ]))
            .Add(Category("集", "#e65832", [
                ("楚辞", "中国文学史上第一部浪漫主义诗歌总集", "#f89a80", "#f89a80"),
                ("文选", "《文选》烂，秀才半", "#d45a59", "#da5c1f"),
                ("李太白全集", "笔落惊风雨，诗成泣鬼神", "#f89a80", "#f89a80"),
                ("杜工部集", "为人性僻耽佳句，语不惊人死不休", "#d45a59", "#da5c1f"),
                ("白香山集", "文章合为时而著，歌诗合为事而作", "#f89a80", "#f89a80"),
                ("韩昌黎集", "文起八代之衰，而道济天下之溺", "#d45a59", "#da5c1f"),
                ("柳河东集", "唐人惟子厚深得骚学", "#f89a80", "#f89a80"),
            ]));

        return new ChartOption
        {
            Series = new ChartSunburstSeriesOption
            {
                Name = "国学书目", DataSource = data, Radius = new(0, "90%"),
                Sort = ChartSunburstSort.None,
                Label = new() { MinAngle = 0, Silent = true },
                Emphasis = new() { Focus = "ancestor" },
                // Levels[0] 是虚拟根；百分比相对于画布短边的一半。
                Levels =
                [
                    new(),
                    new() { Radius = new("7%", "21%"), ItemStyle = new() { BorderWidth = 3 }, Label = new() { RotationMode = ChartSunburstLabelRotation.Tangential } },
                    new() { Radius = new("23%", "53%"), Label = new() { Align = ChartTextAlign.Right } },
                    new() { Radius = new("55%", "57%"), ItemStyle = new() { BorderWidth = 3 }, Label = new() { Position = "outside", AutoWidth = true, Silent = false } },
                ],
            },
        };
    }

    private static ChartSunburstNode Category(string name, string color, (string Name, string Description, string Color, string DescriptionColor)[] books)
    {
        var category = new ChartSunburstNode { Name = name, ItemStyle = new() { Color = Color(color) }, Label = BoldLabel(20) };
        foreach (var book in books)
        {
            var item = new ChartSunburstNode { Name = book.Name, ItemStyle = new() { Color = Color(book.Color) }, Label = BoldLabel(14) };
            // 中环保留 14px 粗体并统一单行，放不下时省略；只调整显示模板，原始 Name/Tooltip 保留换行。
            if (book.Name.Contains('\n'))
                item.Label.Formatter = "{bold|" + book.Name.Replace("\r", string.Empty).Replace("\n", " / ") + "}";
            // 原数据中的四本史书显式设置了 value；其余父项由子节点自动汇总。
            if (name == "史" && book.Name is ("左传" or "汉书" or "三国志" or "宋元明史纪事本末")) item.Value = 1;
            item.Children.Add(new ChartSunburstNode { Name = book.Description, Value = 1, ItemStyle = new() { Color = Color(book.DescriptionColor) } });
            category.Children.Add(item);
        }
        return category;
    }

    private static ChartSunburstLabelOption BoldLabel(float size) => new()
    {
        Formatter = "{bold|{b}}",
        Rich = new() { ["bold"] = new ChartTextStyle { FontSize = size, FontWeight = 700 } },
    };

    private static ChartBrush Color(string hex) => ChartBrush.Solid(SKColor.Parse(hex));
}
