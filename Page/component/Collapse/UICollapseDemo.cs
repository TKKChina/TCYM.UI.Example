using TCYM.UI.Core;
using TCYM.UI.Elements;
using TCYM.UI.Elements.Collapse;
using TCYM.UI.Elements.Input;
using TCYM.UI.Helpers;

namespace TCYM.UI.Example.Page.component.Collapse
{
    /// <summary>Collapse 折叠面板的交互与内容组合示例。</summary>
    internal sealed class UICollapseDemo : UIScrollView
    {
        private const string DemoCssPath = "res://TCYM.UI.Example/Page.component.Collapse.style.css";

        internal UICollapseDemo()
        {
            UISystem.LoadStyleFile(DemoCssPath);
            ClassName = "collapse-demo-view";
            Children =
            [
                new UILabel { Text = "Collapse 折叠面板", ClassName = "collapse-demo-title" },
                Description("展开需要查看的内容，让相关信息保持清晰。"),
                BasicSection(),
                VisibilitySection(),
                StyleSection(),
                AccordionSection(),
                ArrowSection(),
                CustomSection(),
                ContentSection(),
                ControlSection(),
            ];
        }

        private static UIView BasicSection()
        {
            var status = Status("当前展开：无");
            var collapse = new UICollapse
            {
                Style = new UpdateUIStyle { Width = "100%" },
                Items =
                [
                    Panel("overview", "产品介绍", "TCYM.UI 提供跨平台的界面组件。折叠面板可用于说明文档、设置分组和常见问题。"),
                    Panel("platforms", "支持哪些使用场景？", "把较长的说明分组呈现，用户可以同时打开多个感兴趣的主题，也可以随时收起。"),
                    Panel("content", "面板内可以放什么？", "内容支持任意 UIElement，例如文本、图片、表单或其他组合控件。"),
                ],
                OnChange = (_, keys) => status.Text = FormatKeys(keys),
            };
            return Card("基础用法", "默认全部收起，点击标题展开；多个面板可以同时保持展开。", collapse, status);
        }

        private static UIView VisibilitySection()
        {
            var middle = Panel("middle", "第二项", "重新显示时，此项保留原来的展开状态。");
            var collapse = new UICollapse
            {
                DefaultActiveKeys = ["middle"],
                Items =
                [
                    Panel("first", "第一项", "第一项内容"),
                    middle,
                    Panel("last", "第三项", "第三项内容"),
                ],
            };
            var toggle = ActionButton("隐藏第二项");
            toggle.OnClick += _ =>
            {
                middle.IsShow = !middle.IsShow;
                toggle.Text = middle.IsShow ? "隐藏第二项" : "显示第二项";
            };
            return Card("显示与隐藏", "点击按钮切换第二项的 IsShow，观察第三项的位置。", Actions(toggle), collapse);
        }

        private static UIView StyleSection()
        {
            var headerStyle = new UpdateUIStyle
            {
                BackgroundColor = ColorHelper.ParseColor("#fafafa"),
                PaddingLeft = 16, PaddingRight = 16, PaddingTop = 10, PaddingBottom = 10,
                FontSize = 14,
                Color = ColorHelper.ParseColor("#1f3b59"),
                BorderBottomWidth = 1,
                BorderBottomStyle = "solid",
                BorderBottomColor = ColorHelper.ParseColor("#eeeeee"),
                Hover = new UpdateUIStyle { BackgroundColor = ColorHelper.ParseColor("#f3f4f6") },
            };
            var titleStyle = new UpdateUIStyle { FontSize = 14 };
            var contentStyle = new UpdateUIStyle
            {
                PaddingLeft = 16, PaddingRight = 16, PaddingTop = 12, PaddingBottom = 12,
                BackgroundColor = ColorHelper.ParseColor("#ffffff"),
            };
            var arrowStyle = new UpdateUIStyle { MinWidth = 14, MinHeight = 14 };
            var extraStyle = new UpdateUIStyle { FontSize = 12, Color = ColorHelper.ParseColor("#8c8c8c") };
            var panel = new UICollapsePanel
            {
                ItemKey = "styled",
                Header = "Collapse Title 1",
                Extra = "Style 属性",
                Style = new UpdateUIStyle
                {
                    BorderWidth = 1, BorderStyle = "solid", BorderColor = ColorHelper.ParseColor("#eeeeee"),
                },
                HeaderStyle = headerStyle,
                TitleStyle = titleStyle,
                ContentStyle = contentStyle,
                ArrowStyle = arrowStyle,
                ExtraStyle = extraStyle,
                Content = new UILabel
                {
                    Text = "Content 1（标题背景、文字、边框与内容间距均可单独设置）",
                    Wrap = true,
                    Style = new UpdateUIStyle { FontSize = 14 },
                },
            };
            var inline = new UICollapse
            {
                IconPosition = CollapseIconPosition.Left,
                DefaultActiveKeys = ["styled"],
                Items = [panel],
            };
            bool styled = true;
            var reset = ActionButton("恢复默认样式");
            reset.OnClick += _ =>
            {
                styled = !styled;
                // 设置为 null 会移除该区域的显式覆盖，恢复 CSS 与组件默认样式。
                panel.HeaderStyle = styled ? headerStyle : null;
                panel.TitleStyle = styled ? titleStyle : null;
                panel.ContentStyle = styled ? contentStyle : null;
                panel.ArrowStyle = styled ? arrowStyle : null;
                panel.ExtraStyle = styled ? extraStyle : null;
                reset.Text = styled ? "恢复默认样式" : "应用自定义样式";
            };
            var cssPanel = new UICollapsePanel
            {
                ItemKey = "css",
                Header = "使用 CSS 类统一外观",
                Extra = "CSS 类名",
                HeaderClassName = "collapse-demo-themed-header",
                TitleClassName = "collapse-demo-themed-title",
                ContentClassName = "collapse-demo-themed-content",
                ArrowClassName = "collapse-demo-themed-arrow",
                ExtraClassName = "collapse-demo-themed-extra",
                Content = new UILabel
                {
                    Text = "HeaderClassName 等属性可追加自己的 CSS 类名；同一类名可以用于多个面板。",
                    Wrap = true,
                },
            };
            var css = new UICollapse { DefaultActiveKeys = ["css"], Items = [cssPanel] };
            return Card("公共样式", "HeaderStyle 设置整个标题栏；TitleStyle 细化标题区域。内容、箭头和辅助区域也都有对应的 Style 与 ClassName 属性。",
                inline, Actions(reset), Subheading("CSS 类名方式"), css);
        }

        private static UIView AccordionSection()
        {
            var collapse = new UICollapse
            {
                Accordion = true,
                DefaultActiveKeys = ["account"],
                Style = new UpdateUIStyle { Width = "100%" },
                Items =
                [
                    Panel("account", "账户设置", "通过 DefaultActiveKeys 指定初始展开项。手风琴模式下，展开另一项会自动收起当前项。"),
                    Panel("notifications", "消息通知", "在同一个分组内一次关注一项设置，也可以收起所有面板。"),
                    new UICollapsePanel
                    {
                        ItemKey = "restricted",
                        Header = "高级设置（已禁用）",
                        Disabled = true,
                        Content = Description("禁用面板不响应用户的展开或收起操作。"),
                    },
                ],
            };
            var disabledButton = ActionButton("禁用整个面板组");
            disabledButton.OnClick += _ =>
            {
                collapse.Disabled = !collapse.Disabled;
                disabledButton.Text = collapse.Disabled ? "启用整个面板组" : "禁用整个面板组";
            };
            return Card("手风琴与禁用", "只允许展开一个面板；既可以禁用单项，也可以禁用整个面板组。", collapse, Actions(disabledButton));
        }

        private static UIView ArrowSection()
        {
            var leftPanel = Panel("left", "图标在左侧", "通过 IconPosition 切换图标位置。默认图标位于标题右侧。");
            leftPanel.CollapsedIcon = new UIIcon
            {
                Content = "&#xe61a;",
                Style = new UpdateUIStyle { FontFamily = UIFontManager.Get("TCYMIconFont"), },
            };
            var left = new UICollapse
            {
                IconPosition = CollapseIconPosition.Left,
                Style = new UpdateUIStyle { Width = "100%" },
                Items =
                [
                    leftPanel,
                    new UICollapsePanel
                    {
                        ItemKey = "hidden",
                        Header = "隐藏图标，仍可点击标题",
                        ShowArrow = false,
                        Content = Description("ShowArrow 只控制图标是否显示，标题仍然可以展开和收起内容。"),
                    },
                ],
            };
            var arrowOnly = new UICollapse
            {
                ClickHeaderToExpand = false,
                Style = new UpdateUIStyle { Width = "100%" },
                Items =
                [
                    Panel("arrow", "只有右侧图标可以展开", "关闭 ClickHeaderToExpand 后，点击标题不会切换，只有图标区域响应展开与收起。"),
                ],
            };
            return Card("图标位置与点击范围", "收起时使用 TCYMIconFont 的 U+EB04，展开后使用 U+EC8D，由 UIIcon 显示。", left, Subheading("仅点击图标"), arrowOnly);
        }

        private static UIView CustomSection()
        {
            var extraState = Status("辅助按钮点击：0 次");
            int clicks = 0;
            var extra = ActionButton("操作");
            extra.Style = new UpdateUIStyle { Width = 64, Height = 28, FontSize = 12 };
            extra.OnClick += _ => extraState.Text = $"辅助按钮点击：{++clicks} 次";

            var header = new UIView
            {
                ClassName = "collapse-custom-header",
                Children =
                [
                    new UILabel { Text = "自定义标题", ClassName = "collapse-custom-title" },
                    new UILabel { Text = "推荐", ClassName = "collapse-demo-badge" },
                ],
            };
            var collapse = new UICollapse
            {
                Style = new UpdateUIStyle { Width = "100%" },
                Items =
                [
                    new UICollapsePanel
                    {
                        ItemKey = "custom",
                        Header = header,
                        Extra = extra,
                        CollapsedIcon = CustomMark("&#xe62f;"),
                        ExpandedIcon = CustomMark("&#xe640;"),
                        Content = Description("这个标题由文字和标签组合而成。展开与收起图标使用自定义 UILabel，辅助按钮可以独立操作。"),
                    },
                    new UICollapsePanel
                    {
                        ItemKey = "font-icon",
                        Header = "自定义字体图标样式",
                        Extra = "说明",
                        CollapsedIcon = FontIcon("&#xeb04;"),
                        ExpandedIcon = FontIcon("&#xec8d;"),
                        Content = Description("也可以传入自己的 UIIcon，保留指定字形并修改字号、颜色等样式。每个面板使用独立的图标实例。"),
                    },
                ],
            };
            return Card("自定义图标、标题与辅助区域", "CollapsedIcon / ExpandedIcon 接受 UIElement；Header 与 Extra 支持文本或 UIElement。", collapse, extraState);
        }

        private static UIView ContentSection()
        {
            var input = new UIInput
            {
                Value = "收起后这段输入仍会保留",
                Placeholder = "输入一些内容，再收起并展开",
                Style = new UpdateUIStyle { Width = "100%" },
            };
            var inputState = Status("当前输入：" + input.Value);
            input.OnValuesChange += text => inputState.Text = "当前输入：" + text;
            var details = Description("当前显示简短说明。");
            bool detailed = false;
            var detailButton = ActionButton("增加内容");
            detailButton.OnClick += _ =>
            {
                detailed = !detailed;
                details.Text = detailed
                    ? "第一步：在上方输入框中修改内容。\n第二步：点击面板标题收起内容，然后再次展开。\n第三步：输入值和控件实例会保留。\n展开期间，增加或减少文本也会自动更新内容高度。"
                    : "当前显示简短说明。";
                detailButton.Text = detailed ? "减少内容" : "增加内容";
            };
            var collapse = new UICollapse
            {
                DefaultActiveKeys = ["form"],
                Style = new UpdateUIStyle { Width = "100%" },
                Items =
                [
                    new UICollapsePanel
                    {
                        ItemKey = "form",
                        Header = "表单与动态内容",
                        Content = new UIView
                        {
                            ClassName = "collapse-form-content",
                            Children = [input, inputState, Actions(detailButton), details],
                        },
                    },
                ],
            };
            return Card("保留输入与动态高度", "收起时保留内容控件及其状态；内容发生变化后，展开区域会随内容调整高度。", collapse);
        }

        private static UIView ControlSection()
        {
            var status = Status("当前展开：first");
            var collapse = new UICollapse
            {
                ActiveKeys = ["first"],
                AnimationDuration = 0.25f,
                Style = new UpdateUIStyle { Width = "100%" },
                Items =
                [
                    Panel("first", "第一个面板", "可通过 ActiveKeys 设置展开状态，也可使用 Expand、Collapse、Toggle 操作指定的 ItemKey。"),
                    Panel("second", "第二个面板", "默认开启展开与收起动画。本示例使用 0.25 秒过渡，可用下方按钮关闭动画并比较效果。"),
                ],
                OnChange = (_, keys) => status.Text = FormatKeys(keys),
            };
            var toggle = ActionButton("切换第一项");
            toggle.OnClick += _ => { collapse.Toggle("first"); UpdateStatus(); };
            var expand = ActionButton("展开第二项");
            expand.OnClick += _ => { collapse.Expand("second"); UpdateStatus(); };
            var close = ActionButton("收起第二项");
            close.OnClick += _ => { collapse.Collapse("second"); UpdateStatus(); };
            var closeAll = ActionButton("全部收起");
            closeAll.OnClick += _ => { collapse.ActiveKeys = []; UpdateStatus(); };
            var motion = ActionButton("关闭动画");
            motion.OnClick += _ =>
            {
                collapse.Motion = !collapse.Motion;
                motion.Text = collapse.Motion ? "关闭动画" : "开启动画";
            };
            return Card("程序控制与动画", "点击面板或使用按钮切换状态。OnChange 可获取当前组件和展开项列表。",collapse, Actions(toggle, expand, close, closeAll, motion), status);

            void UpdateStatus() => status.Text = FormatKeys(collapse.ActiveKeys);
        }

        private static UICollapsePanel Panel(string key, string header, string content) => new()
        {
            ItemKey = key,
            Header = header,
            Content = Description(content),
        };

        private static UIView Card(string title, string description, params UIElement[] content)
        {
            var children = new List<UIElement>
            {
                new UILabel { Text = title, ClassName = new() { "collapse-card-title", "label-title" } },
                Description(description),
            };
            children.AddRange(content);
            return new UIView { ClassName = "collapse-demo-card", Children = children };
        }

        private static UILabel Description(string text) => new()
        {
            Text = text,
            Wrap = true,
            ClassName = "collapse-demo-description",
        };

        private static UILabel Status(string text) => new()
        {
            Text = text,
            Wrap = true,
            ClassName = "collapse-demo-status",
        };

        private static UILabel Subheading(string text) => new()
        {
            Text = text,
            ClassName = "collapse-demo-subheading",
        };

        private static UIButton ActionButton(string text) => new()
        {
            Text = text,
            ClassName = "collapse-action-button",
        };

        private static UIView Actions(params UIElement[] children) => new()
        {
            ClassName = "collapse-demo-actions",
            Children = [.. children],
        };

        private static UIIcon CustomMark(string text) => new()
        {
            Content = text,
            ClassName = "collapse-custom-mark",
        };

        private static UIIcon FontIcon(string content) => new()
        {
            Content = content,
            Style = new DefaultUIStyle
            {
                Width = 20,
                Height = 20,
                Display = "flex",
                AlignItems = "center",
                JustifyContent = "center",
                FontSize = 18,
                FontFamily = UIFontManager.Get("TCYMIconFont"),
                Color = ColorHelper.ParseColor("#1677ff"),
            },
        };

        private static string FormatKeys(string[] keys) => keys.Length == 0 ? "当前展开：无" : "当前展开：" + string.Join("、", keys);
    }
}
