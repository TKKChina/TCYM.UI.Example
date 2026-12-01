using TCYM.UI.Elements;

namespace TCYM.UI.Example.Page.component.Glass;

internal sealed partial class UIGlassDemo
{
    /// <summary>对照滚动条宽度与配色，并保留控件原有的收细、自动隐藏及滚动行为。</summary>
    private static UIView CreateScrollbarWidthSection()
    {
        var samples = new[]
        {
            CreateScrollbarWidthSample("auto"),
            CreateScrollbarWidthSample("thin"),
            CreateScrollbarWidthSample("none"),
        };
        var status = new UILabel
        {
            Id = "css-scrollbar-width-status",
            ClassName = "css-scrollbar-width-status",
            Text = "外部宽度：8px。auto / thin 使用同一宽度；none 始终隐藏滚动条。",
        };
        var colorStatus = new UILabel
        {
            Id = "css-scrollbar-color-status",
            ClassName = "css-scrollbar-width-status",
            Text = "CSS 配色：第一个颜色设置滑块，第二个颜色设置轨道。auto 恢复控件原有颜色。",
        };

        // 仅在按钮点击时更改配置，不添加定时器；鼠标移出与自动隐藏仍由 UIScrollView 自身处理。
        void SetWidth(float width)
        {
            foreach (var sample in samples) sample.ScrollbarWidth = width;
            status.Text = width == 0
                ? "外部宽度：0px。三个区域均隐藏滚动条，仍可通过滚轮或触摸滚动。"
                : $"外部宽度：{width:0}px。auto / thin 使用同一宽度；none 始终隐藏滚动条。";
        }

        // 只切换 CSS 类演示配色与 auto，不修改控件原有的 C# 颜色配置。
        void SetColors(bool custom)
        {
            string[] keywords = ["auto", "thin", "none"];
            for (int index = 0; index < samples.Length; index++)
                samples[index].ClassName = ScrollbarSampleClasses(keywords[index], custom);
            colorStatus.Text = custom
                ? "CSS 配色：滑块 / 轨道使用蓝、绿、紫三组颜色；none 组仍隐藏滚动条。"
                : "scrollbar-color: auto：恢复控件原有的滑块与轨道颜色，宽度与自动行为保持不变。";
        }

        return new UIView
        {
            Id = "css-scrollbar-section",
            ClassName = "glass-demo-card",
            Children = new()
            {
                CreateSectionTitle("scrollbar-width / scrollbar-color：宽度、隐藏与配色"),
                CreateSectionDescription("auto 与 thin 默认展开宽度均为 8px，可通过 C# ScrollbarWidth 修改。鼠标靠近时展开，移出后收细并延迟隐藏；EnableScrollbarAutoResize 和 AutoHideScrollbar 保持默认开启。"),
                new UIView
                {
                    ClassName = "css-vars-controls",
                    Children = new()
                    {
                        new UIButton { Id = "css-scrollbar-width-zero", Text = "宽度 0 · 隐藏", ClassName = "css-vars-button", Events = new() { Click = _ => SetWidth(0) } },
                        new UIButton { Id = "css-scrollbar-width-four", Text = "宽度 4px", ClassName = "css-vars-button", Events = new() { Click = _ => SetWidth(4) } },
                        new UIButton { Id = "css-scrollbar-width-eight", Text = "宽度 8px", ClassName = "css-vars-button", Events = new() { Click = _ => SetWidth(8) } },
                        new UIButton { Id = "css-scrollbar-color-custom", Text = "CSS 自定义配色", ClassName = "css-vars-button", Events = new() { Click = _ => SetColors(true) } },
                        new UIButton { Id = "css-scrollbar-color-auto", Text = "颜色 auto · 恢复", ClassName = "css-vars-button", Events = new() { Click = _ => SetColors(false) } },
                    },
                },
                status,
                colorStatus,
                new UIView
                {
                    ClassName = "css-scrollbar-width-row",
                    Children = new()
                    {
                        CreateScrollbarWidthCard("scrollbar-width: auto", samples[0]),
                        CreateScrollbarWidthCard("scrollbar-width: thin", samples[1]),
                        CreateScrollbarWidthCard("scrollbar-width: none", samples[2]),
                    },
                },
                new UILabel
                {
                    ClassName = "css-motion-code",
                    Text = ".scroll {\n  scrollbar-width: auto; /* 或 thin / none，默认展开 8px */\n  scrollbar-color: #2563eb #dbeafe; /* 滑块颜色 轨道颜色 */\n}\n/* scrollbar-color: auto; 恢复控件原有配色 */\nscrollView.ScrollbarWidth = 4; // 也可通过 C# 自定义宽度\nscrollView.ScrollbarWidth = 0; // 只隐藏滚动条，不禁止滚动",
                },
            },
        };
    }

    /// <summary>创建具有横向和纵向溢出的真实滚动容器，便于检查两条滚动条的宽度与隐藏。</summary>
    private static UIScrollView CreateScrollbarWidthSample(string keyword)
    {
        var content = new UIView { ClassName = "css-scrollbar-width-content" };
        for (int index = 1; index <= 8; index++)
            content.AddChild(new UILabel
            {
                Text = $"第 {index} 行 · 内容仍可滚动；向右滚动可查看完整说明。",
                ClassName = "css-scrollbar-width-item",
            });

        return new UIScrollView
        {
            Id = "css-scrollbar-" + keyword,
            ClassName = ScrollbarSampleClasses(keyword, true),
            EnableDeferredChildLoading = false,
            Children = new() { content },
        };
    }

    /// <summary>组合宽度与颜色类，切换配色时保留各样本的宽度关键字。</summary>
    private static string ScrollbarSampleClasses(string keyword, bool custom)
        => "css-scrollbar-width-sample css-scrollbar-width-" + keyword + " css-scrollbar-color-"
            + (custom ? keyword switch { "auto" => "blue", "thin" => "green", _ => "purple" } : "auto");

    /// <summary>以相同布局包裹三个关键字样本，不覆盖滚动容器的运行时配置。</summary>
    private static UIView CreateScrollbarWidthCard(string title, UIScrollView sample)
        => new()
        {
            ClassName = "css-scrollbar-width-card",
            Children = new()
            {
                new UILabel { Text = title, ClassName = "glass-selector-example-title" },
                sample,
            },
        };
}
