namespace TCYM.UI.Example.Page.component.Home;

internal sealed record ComponentOverviewEntry(
    string Key, string Name, string Title, string Path);

internal sealed record ComponentOverviewGroup(string Name, IReadOnlyList<ComponentOverviewEntry> Entries);

internal static class ComponentOverviewCatalog
{
    internal const string HomePath = "/demo/home";
    internal const string AppHomePath = "/app" + HomePath;

    internal static IReadOnlyList<ComponentOverviewGroup> Groups { get; } =
    [
        new("通用",
        [
            Demo("button", "按钮", "Button"),
            Demo("floatbutton", "悬浮按钮", "FloatButton", "float-button"),
            Demo("icon", "图标", "Icon"),
            Demo("label", "文本", "Label"),
            Demo("glass", "玻璃样式", "CSS Glass"),
        ]),
        new("布局",
        [
            Demo("splitter", "分隔面板", "Splitter"),
        ]),
        new("导航",
        [
            Demo("anchor", "锚点", "Anchor"),
            Demo("menu", "导航菜单", "Menu"),
            Demo("pagination", "分页", "Pagination"),
            Demo("dropdown", "下拉菜单", "Dropdown"),
            Demo("tabs", "标签页", "Tabs"),
        ]),
        new("数据录入",
        [
            Demo("slider", "滑动条", "Slider"),
            Demo("select", "选择器", "Select"),
            Demo("treeSelect", "树选择器", "TreeSelect", "tree-select"),
            Demo("cascader", "级联选择", "Cascader"),
            Demo("checkbox", "多选框", "Checkbox"),
            Demo("radio", "单选框", "Radio"),
            Demo("datepicker", "日期选择框", "DatePicker"),
            Demo("timePicker", "时间选择框", "TimePicker", "time-picker"),
            Demo("colorPicker", "颜色选择器", "ColorPicker", "color-picker"),
            Demo("switch", "开关", "Switch"),
            Demo("input", "输入框", "Input"),
            Demo("autocomplete", "自动完成框", "Autocomplete"),
            Demo("binding", "数据绑定", "Binding"),
            Demo("codeEditor", "代码编辑器", "CodeEditor", "code-editor"),
        ]),
        new("数据展示",
        [
            Demo("collapse", "折叠面板", "Collapse"),
            Demo("badge", "徽标数", "Badge"),
            Demo("image", "图片", "Image"),
            Demo("virtualScrollView", "虚拟滚动", "VirtualScrollView", "virtual-scroll-view"),
            Demo("tooltip", "文字提示", "Tooltip"),
            Demo("tag", "标签", "Tag"),
            Demo("table", "表格", "Table"),
            Demo("timeline", "时间轴", "Timeline"),
            Demo("tree", "树形", "Tree"),
            new("chart", "图表", "Chart", "/charts"),
            Demo("carousel", "走马灯", "Carousel"),
            Demo("segmented", "分段选择", "Segmented"),
            Demo("svg", "矢量图", "SVG"),
        ]),
        new("反馈",
        [
            Demo("message", "消息", "Message"),
            Demo("loading", "加载动画", "ControlLoading"),
            Demo("notification", "通知提醒", "Notification"),
            Demo("popconfirm", "气泡确认框", "Popconfirm"),
            Demo("modal", "对话框", "Modal"),
            Demo("progress", "进度条", "Progress"),
            Demo("watermark", "水印", "Watermark"),
        ]),
        new("其他",
        [
            Demo("sdl3", "SDL3 新特性", "SDL3"),
            Demo("webView", "网页视图", "WebView", "web-view"),
            Demo("gamepad", "手柄可视化", "Gamepad"),
            Demo("filePicker", "文件选择", "FilePicker", "file-picker"),
            Demo("usbCamera", "USB 摄像头", "UsbCamera", "usb-camera"),
        ]),
    ];

    internal static string? FindMenuKey(string path)
    {
        if (string.Equals(path, HomePath, StringComparison.OrdinalIgnoreCase))
            return "home";

        return Groups.SelectMany(group => group.Entries)
            .FirstOrDefault(entry => string.Equals(entry.Path, path, StringComparison.OrdinalIgnoreCase))?.Key;
    }

    internal static string? FindPath(string key) =>
        key == "home" ? HomePath : Groups.SelectMany(group => group.Entries)
            .FirstOrDefault(entry => entry.Key == key)?.Path;

    private static ComponentOverviewEntry Demo(string key, string name, string title, string? routeSegment = null)
        => new(key, name, title, $"/demo/{routeSegment ?? key}");
}
