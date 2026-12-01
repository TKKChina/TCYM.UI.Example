using SkiaSharp;
using TCYM.UI.Chart.Model;
using TCYM.UI.Chart.Rendering;

namespace Page.Charts.Sunburst;

/// <summary>使用乡镇、社区和医疗科室展示多层级的医疗卫生机构。</summary>
internal sealed class HealthcareSunburstDemo : SunburstChartDemoPage
{
    internal HealthcareSunburstDemo() : base(
        "医疗卫生机构",
        "按乡镇、社区及医疗科室展示机构的层级结构。",
        "扇区角度根据子节点的数值计算；鼠标悬停时突出当前节点及其祖先，点击扇区可逐级下钻。",
        CreateOption()) { }

    private static ChartOption CreateOption()
    {
        // 每个普通社区的值为 1；有科室的社区按科室数值自动汇总。
        var east = Branch("城东社区", Leaf("内科20", 20), Leaf("外科10", 10), Leaf("妇科12", 12));
        var yibeikong = Branch("邑北孔", Leaf("内科20", 7), Leaf("外科10", 3), Leaf("妇科12", 5));
        var clinic = Branch("卫生室2", Leaf("内科20", 2), Leaf("外科10", 3), Leaf("妇科12", 4));
        var luoshuidong = Branch("落水洞", Leaf("卫生室1", 2), clinic);

        var yilong = Town("异龙镇", "云泉社区", "卫家营社区", "陶村", "大水村", "大瑞城村", "杨广城村", "鸭子坝村", "他腊坝村", "孙家营村", "松村", "六谷冲村", "李家寨村", "阿希者村", "冒合村", "高家湾村", "豆地湾村", "小水村", "大西山村", "弥太柏村", "马鞍山村", "六家山村", "银柱塘村", "上普租村", "大塘村");
        yilong.Children.Insert(0, east);
        var baxin = Town("坝心镇", "白浪", "新海资", "老街", "新河村", "底莫", "王家冲", "坝心", "新街", "芦子沟", "海东", "黑尼");
        baxin.Children.Add(yibeikong);
        var shaochong = Town("哨冲镇", "哨冲", "水瓜冲", "邑堵", "撒妈扎", "他达", "他克亩", "多白者");
        shaochong.Children.Insert(5, luoshuidong);

        var data = new ChartSunburstData()
            .Add(yilong)
            .Add(Town("宝秀镇", "宝秀", "郑营", "张向寨", "吴营", "许刘营", "兰梓营", "凤山", "茴水", "小官山", "石灰塘", "立新", "新寨", "斐尼", "哥白孔", "朱洼子", "定兴寨", "亚花寨", "杨新寨", "棉花冲", "朝阳"))
            .Add(baxin)
            .Add(Town("龙朋镇", "龙朋", "甸中", "三家", "清水塘", "咩哺", "旧寨", "小路南", "六街", "桃园", "巴窝", "己冲", "鲁土格"))
            .Add(Town("龙武镇", "龙武", "方丈", "育英", "大练庄", "法乌", "柏木租", "他乌德", "昌明", "石岩头", "脚白亩", "旧沙", "龙车", "坡头甸", "宜其达"))
            .Add(shaochong)
            .Add(Town("牛街镇", "老旭甸", "邑黑吉", "他腊  ", "那刀  ", "迭亩龙", "牛街  ", "尼腊  ", "弥勒  ", "者孔  ", "扯直  ", "甲已己"))
            .Add(Town("新城乡", "盘指挥", "下新寨", "新城  ", "马扒岭"))
            .Add(Town("大桥乡", "大桥  ", "团山  ", "小寨  ", "白尼莫", "三树底", "斐龙  ", "牛达  ", "六美尼", "他克苴"));

        return new ChartOption
        {
            Background = ChartBrush.Solid(SKColors.White),
            Series = new ChartSunburstSeriesOption
            {
                Id = "healthcare-sunburst",
                Name = "医疗卫生机构",
                DataSource = data,
                Radius = new ChartSunburstRadius(0, "95%"),
                Label = new() { MinAngle = 0, Silent = true },
                // 原配置 sort 为 undefined，使用框架与 ECharts 的默认降序。
                Sort = ChartSunburstSort.Descending,
                Emphasis = new() { Focus = "ancestor" },
                Levels =
                [
                    new(), // 第 0 层为虚拟根。
                    new() { Radius = new ChartSunburstRadius("15%", "35%"), ItemStyle = new() { BorderWidth = 2 } },
                    new() { Radius = new ChartSunburstRadius("35%", "70%"), Label = new() { Align = ChartTextAlign.Right } },
                    new()
                    {
                        Radius = new ChartSunburstRadius("70%", "72%"),
                        Label = new() { Position = "outside", AutoWidth = true, Silent = false },
                        ItemStyle = new() { BorderWidth = 3 },
                    },
                ],
            },
        };
    }

    /// <summary>按原数据顺序加入值为 1 的社区。</summary>
    private static ChartSunburstNode Town(string name, params string[] children)
    {
        var town = new ChartSunburstNode { Name = name };
        foreach (var child in children)
            town.Children.Add(Leaf(child, 1));
        return town;
    }

    private static ChartSunburstNode Branch(string name, params ChartSunburstNode[] children)
    {
        var branch = new ChartSunburstNode { Name = name };
        foreach (var child in children) branch.Children.Add(child);
        return branch;
    }

    private static ChartSunburstNode Leaf(string name, double value) => new() { Name = name, Value = value };
}
