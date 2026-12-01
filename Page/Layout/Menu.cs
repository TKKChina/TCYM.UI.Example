using TCYM.UI.Core;
using TCYM.UI.Elements;
using TCYM.UI.Elements.Menu;
using TCYM.UI.Helpers;

namespace TCYM.UI.Example.Page.Layout
{
    internal class Menu : UIView
    {
        private readonly UIMenu _menu;

        public Action<string[], MenuItem>? SelectChange { get; set; }
        internal Menu()
        {
            Style = new DefaultUIStyle
            {
                Position = "relative",
                Width = 260,
                Height = "100%",
                FlexShrink = 0,
            };
            var scrollView = new UIScrollView
            {
                Style = new DefaultUIStyle
                {
                    Width = "100%",
                    Height = "100%",
                    OverflowX = "hidden",
                },
                Children =
                [
                    _menu = new UIMenu
                    {
                        Mode = MenuMode.Inline,
                        Theme = MenuTheme.Light,
                        Style = new UpdateUIStyle
                        {
                            Width = "100%",
                        },
                        IconFontFamily = UIFontManager.Get("IconFontExample"),
                        SelectedKeys = ["home"],
                        Items = new List<MenuItem>
                        {
                            new("home", "组件总览") { Icon = "&#xe7d4;" },
                            MenuItem.Group("group-universal", "通用", new List<MenuItem>
                            {
                                MenuItem.Divider("group-universal-divider-top"),
                                new("button", "按钮"){ Icon = "&#xe690;" },
                                new("floatbutton", "悬浮按钮") { Icon = "&#xe649;"},
                                new("icon", "Icon 图标") { Icon = "&#xe60a;" },
                                new("label", "文本") { Icon = "&#xe651;"},
                                new("glass", "CSS") { Icon = "&#xe6d5;" },
                            }),
                            MenuItem.Group("group-layer-navigation", "布局", new List<MenuItem>
                            {
                                MenuItem.Divider("group-navigation-divider-top"),
                                new("splitter", "分隔面板") { Icon = "&#xe6cc;" },
                            }),
                            MenuItem.Group("group-navigation", "导航", new List<MenuItem>
                            {
                                MenuItem.Divider("group-navigation-divider-top"),
                                new("anchor", "锚点") { Icon = "&#xe7d4;" },
                                new("menu", "导航菜单") { Icon = "&#xe607;"},
                                new("pagination", "分页") { Icon = "&#xe697;" },
                                new ("dropdown", "下拉菜单") { Icon = "&#xe695;" },
                                new ("tabs", "标签页") { Icon = "&#xe6d4;" ,Badge = new UIBadge { CountText = "更新", ShowOutline = false, BadgeColor = ColorHelper.ParseColor("#28b5ec") } },
                            }),
                            MenuItem.Group("group-data-entry", "数据录入", new List<MenuItem>
                            {
                                MenuItem.Divider("group-data-entry-divider-top"),
                                new("slider", "滑动条") { Icon = "&#xe6d1;" },
                                new("select", "选择器") { Icon = "&#xe70b;"},
                                new("treeSelect", "树选择器") { Icon = "&#xe67b;"},
                                new("cascader", "级联选择") { Icon = "&#xe61a;" },
                                new("checkbox", "多选框") { Icon = "&#xe66d;" },
                                new("radio", "单选框") { Icon = "&#xe71f;" },
                                new("datepicker", "日期选择框") { Icon = "&#xe629;"  },
                                new("timePicker", "时间选择框") { Icon = "&#xe7ec;" },
                                new("colorPicker", "颜色选择器") { Icon = "&#xe615;" },
                                new("switch", "开关") { Icon = "&#xed5f;" },
                                new("input", "输入框") { Icon = "&#xe790;", Badge = new UITag { Text = "Bug修复", Variant = TagVariant.Filled, Style = new DefaultUIStyle{ FontSize= 13, Padding=[2,6], BorderRadius = 10, Color =  ColorHelper.ParseColor("#ff4d4f") } }  },
                                new("autocomplete", "自动完成框") { Icon = "&#xe790;"},
                                new("binding", "Binding") { Icon = "&#xe61d;", Badge = new UIBadge { CountText = "更新", ShowOutline = false, BadgeColor = ColorHelper.ParseColor("#28b5ec") } },
                                new("codeEditor", "代码编辑器") { Icon = "&#xe61d;", Badge = new UITag { Text = "Bug修复", Variant = TagVariant.Filled, Style = new DefaultUIStyle{ FontSize= 13, Padding=[2,6], BorderRadius = 10, Color =  ColorHelper.ParseColor("#ff4d4f") } }},
                            }),
                            MenuItem.Group("group-data-display", "数据展示", new List<MenuItem>
                            {
                                MenuItem.Divider("group-data-display-divider-top"),
                                new("collapse", "折叠面板") { Icon = "&#xe93f;", Badge = new UIBadge { CountText = "NEW", ShowOutline = false, BadgeColor = ColorHelper.ParseColor("#34f50d") }  },
                                new("badge", "徽标数") { Icon = "&#xe61c;"},
                                new("image", "图片") { Icon = "&#xe60d;"},
                                new("virtualScrollView", "虚拟滚动") { Icon = "&#xe610;" },
                                new("tooltip", "文字提示") { Icon = "&#xe6e0;" },
                                new("tag", "标签") { Icon = "&#xe6a7;" },
                                new("table", "表格") { Icon = "&#xe6a9;"},
                                new("timeline", "时间轴") { Icon = "&#xe79c;", Badge = new UIBadge { CountText = "更新", ShowOutline = false, BadgeColor = ColorHelper.ParseColor("#28b5ec") }},
                                new("tree", "树形") { Icon = "&#xe67b;" },
                                new("chart", "图表") { Icon = "&#xe61f;", Badge = new UIBadge { CountText = "NEW", ShowOutline = false, BadgeColor = ColorHelper.ParseColor("#34f50d") } },
                                new ("carousel", "走马灯") { Icon = "&#xeb5c;"},
                                new ("segmented", "分段选择") { Icon = "&#xe61a;"},
                                new("svg", "SVG 矢量图") { Icon = "&#xeba4;"},
                            }),
                            MenuItem.Group("group-feedback", "反馈", new List<MenuItem>
                            {
                                MenuItem.Divider("group-feedback-divider-top"),
                                new("message", "消息") { Icon = "&#xe671;" },
                                new("loading", "加载动画") { Icon = "&#xe614;" },
                                new("notification", "通知提醒") { Icon = "&#xe671;"},
                                new("popconfirm", "气泡确认框") { Icon = "&#xe6ad;" },
                                new("modal", "对话框") { Icon = "&#xe6ad;", Badge = new UIBadge { CountText = "更新", ShowOutline = false, BadgeColor = ColorHelper.ParseColor("#28b5ec") } },
                                new("progress", "进度条") { Icon = "&#xe61e;" },
                                new("watermark", "水印") { Icon = "&#xe62c;"},
                            }),
                            MenuItem.Group("group-other", "其他", new List<MenuItem>
                            {
                                MenuItem.Divider("group-other-divider-top"),
                                new("sdl3", "SDL3 新特性") { Icon = "&#xe61d;" },
                                new("webView", "WebView") { Icon = "&#xe61d;" , Badge = new UIBadge { CountText = "NEW", ShowOutline = false, BadgeColor = ColorHelper.ParseColor("#34f50d") } },
                                new("gamepad", "手柄可视化") { Icon = "&#xe72a;" },
                                new("filePicker", "文件选择") { Icon = "&#xea3e;" },
                                new("usbCamera", "USB 摄像头") { Icon = "&#xe965;" },
                            }),
                            MenuItem.Group("group-account", "账户", new List<MenuItem>
                            {
                                MenuItem.Divider("group-account-divider-top"),
                                new("logout", "退出登录") { Icon = "&#xe7ed;", Danger = true  }
                            })
                        },
                        OnSelect = (keys, item) =>
                        {
                            SelectChange?.Invoke(keys, item);
                        }
                    }
                ]
            };
            var backTop = new UIFloatBackTop
            {
                Target = scrollView,
                Fixed = false,
                Icon = "&#xe649;",
                IconFont = UIFontManager.Get("IconFontExample"),
                VisibilityHeight = 200,
                ShowProgress = true,
            };
            backTop.UpdateStyle(new UpdateUIStyle
            {
                Position = "absolute",
                Right = 24,
                Bottom = 10,
            });

            // 按钮与滚动内容同级，避免随内容滚动或被滚动视口裁剪。
            Children = [scrollView, backTop];
        }

        internal void SelectItem(string key)
        {
            if (_menu.SelectedKeys is [var selectedKey] && selectedKey == key)
                return;

            _menu.SelectedKeys = [key];
        }
    }
}
