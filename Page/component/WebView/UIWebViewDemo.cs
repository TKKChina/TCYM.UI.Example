using TCYM.UI.Core;
using TCYM.UI.Core.Routing;
using TCYM.UI.Elements;
using TCYM.UI.Elements.Message;
using TCYM.UI.Elements.Tabs;
using TCYM.UI.WebView;

namespace TCYM.UI.Example.Page.component.WebView;

/// <summary>
/// WebView 统一入口：基础用法与完整前端工程按需挂载，同一时刻仅保留当前示例。
/// 子示例仍使用声明式元素树；本页负责转发路由生命周期和切换时的拥有型释放。
/// </summary>
internal sealed class UIWebViewDemo : UIView, IUIRouteLifecycle, IDisposable
{
    private readonly CancellationTokenSource _lifetime;
    private readonly CancellationToken _token;
    private string? _activeKey;
    private bool _entered, _switching, _disposed;

    /// <summary>单一路由展示两类示例，默认打开基础用法，工程内容通过页内标签进入。</summary>
    internal UIWebViewDemo()
    {
        _lifetime = CancellationTokenSource.CreateLinkedTokenSource(LifetimeToken);
        _token = _lifetime.Token;
        Id = "webview-examples-page";
        Style = new DefaultUIStyle
        {
            Width = "100%", Height = "100%", Display = "flex",
            FlexDirection = "column", Overflow = "hidden",
        };
        Children =
        [
            new UITabBar
            {
                Id = "webview-examples-tabs",
                ActiveKey = "basic",
                Style = new DefaultUIStyle
                {
                    Width = "100%",
                    Height = 40,
                    Display = "flex",
                    FlexDirection = "row",
                    AlignItems = "center",
                    FlexShrink = 0,
                },
                Items = [
                    new("basic", "基础用法"),
                    new("project", "前端工程（ZIP / 目录）")
                ],
                OnTabClickAsync = item => SwitchAsync(item.Key as string),
            },
            new UIView
            {
                Id = "webview-examples-content",
                Style = new DefaultUIStyle
                {
                    Width = "100%", FlexGrow = 1, FlexBasis = UnitValue.FromPx(0.01f),
                    MinHeight = 0, Overflow = "hidden",
                },
            },
        ];
    }

    private bool IsActive => !_disposed && !_token.IsCancellationRequested;

    /// <summary>挂载后通过全局 Id 查询，并核对父链，防止旧异步操作命中新路由同名控件。</summary>
    private T? Find<T>(string id) where T : UIElement
    {
        if (UISystem.Manager?.GetElementById<T>(id) is not { } element) return null;
        for (UIElement? parent = element; parent != null; parent = parent.Parent)
            if (ReferenceEquals(parent, this)) return element;
        return null;
    }

    /// <summary>先挂载并注册 Id，再转发进入通知；子页可在首次原生布局前订阅浏览器事件。</summary>
    private void Mount(UIView content, string key)
    {
        UIElement page = key == "project" ? new UIWebViewProjectDemo() : new UIWebViewBasicDemo();
        content.AddChild(page);
        _activeKey = key;
        if (Find<UITabBar>("webview-examples-tabs") is { } tabs) tabs.ActiveKey = key;
        ((IUIRouteLifecycle)page).OnRouteEnter(null);
    }

    /// <summary>
    /// 先停止旧页业务，再等待原生会话关闭，最后拆树并创建新页。
    /// 串行门与取消令牌共同防止连续点击、离页后的延迟回调重复挂载浏览器。
    /// </summary>
    private async Task SwitchAsync(string? key)
    {
        if (!IsActive || !_entered || _switching || key is not ("basic" or "project") || _activeKey == key) return;
        if (Find<UIView>("webview-examples-content") is not { } content) return;
        _switching = true;
        try
        {
            var previous = content.Children.FirstOrDefault();
            var browser = Find<UIWebView>(_activeKey == "project" ? "webview-project-browser" : "webview-demo-browser");
            if (previous is IUIRouteLifecycle lifecycle) lifecycle.OnRouteLeave(null);
            if (browser != null) await browser.DisposeAsync();
            _token.ThrowIfCancellationRequested();
            if (!IsActive) return;
            if (previous != null) content.RemoveChildAndDispose(previous);
            _activeKey = null;
            Mount(content, key);
        }
        catch (OperationCanceledException) when (_token.IsCancellationRequested) { }
        catch (Exception exception)
        {
            ShowFailure(content, exception);
        }
        finally { _switching = false; }
    }

    /// <summary>首次进入和切换失败使用同一提示；保留标签可重试，离页后不显示迟到错误。</summary>
    private void ShowFailure(UIView content, Exception exception)
    {
        if (!IsActive) return;
        _activeKey = null;
        foreach (var child in content.Children.ToArray()) content.RemoveChildAndDispose(child);
        content.AddChild(new UILabel { Text = "无法打开示例，请重新选择标签：" + exception.Message });
        UIMessage.Error("无法打开 WebView 示例：" + exception.Message);
    }

    /// <summary>路由器只通知顶层页，当前子示例的进入通知由本页显式转发。</summary>
    public void OnRouteEnter(string? fromPath)
    {
        if (!IsActive || _entered || Find<UIView>("webview-examples-content") is not { } content) return;
        _entered = true;
        try { Mount(content, "basic"); }
        catch (Exception exception) { ShowFailure(content, exception); }
    }

    public void OnRouteLeave(string? toPath) => Dispose();

    /// <summary>离页先关闭子页业务接收门，原生控件及元素资源随后由路由拥有型拆树流程释放。</summary>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _lifetime.Cancel();
        if (Find<UIView>("webview-examples-content")?.Children.FirstOrDefault() is IUIRouteLifecycle lifecycle)
            lifecycle.OnRouteLeave(null);
        _lifetime.Dispose();
    }
}
