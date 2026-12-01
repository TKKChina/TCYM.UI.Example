using TCYM.UI.Core;
using TCYM.UI.Core.Routing;
using TCYM.UI.Elements;
using TCYM.UI.Elements.Input;
using TCYM.UI.Events;
using TCYM.UI.WebView;

namespace TCYM.UI.Example.Page.component.WebView;

/// <summary>同一份完整前端工程的目录 / 内嵌 ZIP 演示；路由不保活，资源读取器由每个原生会话拥有。</summary>
internal sealed class UIWebViewProjectDemo : UIScrollView, IUIRouteLifecycle, IDisposable
{
    private const string ZipResource = "TCYM.UI.Example.WebViewFrontend.zip";
    private readonly CancellationTokenSource _lifetime;
    private readonly CancellationToken _token;
    private readonly Queue<string> _messages = new();
    private UIWebViewSite _site;
    private bool _zip = true, _busy, _disposed;

    /// <summary>声明式构造元素，默认使用单份程序集 ZIP；全部资源请求保持站点内路径。</summary>
    internal UIWebViewProjectDemo()
    {
        UISystem.LoadStyleFile("res://TCYM.UI.Example/Page.component.WebView.style.css");
        Id = "webview-project-page";
        ClassName = "webview-demo-view";
        _lifetime = CancellationTokenSource.CreateLinkedTokenSource(LifetimeToken);
        _token = _lifetime.Token;
        _site = CreateSite(zip: true);
        Children =
        [
            new UILabel { Text = "WebView 前端工程", ClassName = "webview-demo-title" },
            new UILabel
            {
                Text = "同一份静态工程，包含独立 HTML、ES Modules、CSS、SVG、JSON、History 路由和双向消息。",
                ClassName = "webview-demo-description",
            },
            new UILabel
            {
                Text = "默认从内嵌 ZIP 直接读取资源，不解压、不启动 HTTP 服务。目录模式读取应用旁的 WebViewFrontend。",
                ClassName = "webview-demo-hint",
            },
            new UIView
            {
                ClassName = "webview-demo-card",
                Children =
                [
                    new UIView
                    {
                        ClassName = "webview-demo-toolbar",
                        Children =
                        [
                            Button("zip", "内嵌 ZIP 模式", (_, token) => SwitchModeAsync(true, token)),
                            Button("directory", "目录模式", (_, token) => SwitchModeAsync(false, token)),
                            Button("home", "工程首页", (_, token) => Browser().NavigateAsync(_site.StartUri, token)),
                            Button("notes", "便笺路由", (_, token) => Browser().NavigateAsync(_site.GetUri("notes"), token)),
                            Button("back", "后退", (_, token) => Browser().GoBackAsync(token)),
                            Button("forward", "前进", (_, token) => Browser().GoForwardAsync(token)),
                            Button("reload", "刷新当前路由", (_, token) => Browser().ReloadAsync(token)),
                            Button("stop", "停止", (_, token) => Browser().StopAsync(token)),
                        ],
                    },
                    new UILabel { Id = "webview-project-mode", Text = "模式：程序集内嵌 ZIP", ClassName = "webview-demo-status" },
                    new UILabel { Id = "webview-project-status", Text = "等待原生网页初始化……", ClassName = "webview-demo-metadata" },
                    new UIView
                    {
                        Id = "webview-project-slot", ClassName = "webview-demo-browser-shell",
                        Children = [CreateBrowser(_site)],
                    },
                ],
            },
            new UIView
            {
                ClassName = "webview-demo-card",
                Children =
                [
                    new UILabel { Text = "宿主脚本与消息", ClassName = "webview-demo-section-title" },
                    new UIInput
                    {
                        Id = "webview-project-message", ClassName = "webview-demo-input",
                        Value = "你好，完整前端工程！", MaxLength = 1024,
                    },
                    new UIView
                    {
                        ClassName = "webview-demo-toolbar",
                        Children =
                        [
                            Button("send", "发送给网页", SendAsync),
                            Button("script", "读取工程状态", ReadProjectAsync),
                        ],
                    },
                    new UILabel { Id = "webview-project-result", Text = "脚本返回 JSON 文本。", ClassName = "webview-demo-output" },
                    new UILabel { Id = "webview-project-log", Text = "等待网页消息……", ClassName = "webview-demo-log" },
                ],
            },
        ];
    }

    /// <summary>不同模式使用不同来源，演示站点 Cookie/localStorage 隔离；目录位置固定在应用目录。</summary>
    private static UIWebViewSite CreateSite(bool zip)
    {
        var options = new UIWebViewSiteOptions
        {
            HostName = zip ? "zip.demo.tcym.invalid" : "directory.demo.tcym.invalid",
            EntryPath = "index.html", EnableSpaFallback = true,
        };
        return zip ? UIWebViewSite.FromEmbeddedZip(typeof(UIWebViewProjectDemo).Assembly, ZipResource, options)
            : UIWebViewSite.FromDirectory(Path.Combine(AppContext.BaseDirectory, "WebViewFrontend"), options);
    }

    private static UIWebView CreateBrowser(UIWebViewSite site) => new(new UIWebViewOptions
    {
        LocalSite = site,
        UseSoftwareRenderingOnLinux = OperatingSystem.IsLinux(),
    })
    {
        Id = "webview-project-browser", ClassName = "webview-demo-browser",
    };

    /// <summary>按钮使用当前 sender；不捕获声明阶段的网页控件引用。</summary>
    private UIButton Button(string id, string text, Func<UIButton, CancellationToken, Task> action) => new()
    {
        Id = "webview-project-" + id, Text = text, ClassName = "webview-demo-button",
        Events = new() { ClickAsync = value => RunAsync(value, action) },
    };

    private bool IsActive => !_disposed && !_token.IsCancellationRequested;

    /// <summary>Id 查询再验证父链，旧页面的迟到回调不能更新新路由同名元素。</summary>
    private T? Find<T>(string id) where T : UIElement
    {
        if (UISystem.Manager?.GetElementById("webview-project-" + id) is not T element) return null;
        for (UIElement? parent = element; parent != null; parent = parent.Parent)
            if (ReferenceEquals(parent, this)) return element;
        return null;
    }

    private UIWebView Browser() => Find<UIWebView>("browser") ?? throw new InvalidOperationException("当前工程浏览器已离开页面。");

    private async Task RunAsync(UIMouseEvent value, Func<UIButton, CancellationToken, Task> action)
    {
        if (!IsActive || _busy || value.Element is not UIButton button || button.Disabled) return;
        _busy = true;
        try { await action(button, _token); }
        catch (OperationCanceledException) when (_token.IsCancellationRequested) { }
        catch (Exception exception) { if (IsActive) Log("操作失败：" + exception.Message); }
        finally { if (IsActive) { _busy = false; UpdateControls(); } }
    }

    /// <summary>创建配置不可变；切换模式先退休旧会话，再挂载新控件，确保请求及 Id 均不串页。</summary>
    private async Task SwitchModeAsync(bool zip, CancellationToken token)
    {
        if (_zip == zip) return;
        var site = CreateSite(zip);
        var previous = Browser();
        Unsubscribe(previous);
        await previous.DisposeAsync();
        token.ThrowIfCancellationRequested();
        if (!IsActive || Find<UIView>("slot") is not { } slot) return;
        slot.RemoveChildAndDispose(previous);
        _site = site;
        _zip = zip;
        slot.Children = [CreateBrowser(site)];
        Subscribe(Browser());
        _messages.Clear();
        Find<UILabel>("mode")!.Text = zip ? "模式：程序集内嵌 ZIP" : "模式：应用目录 WebViewFrontend";
        Log("切换站点，新会话正在初始化。");
    }

    private void Subscribe(UIWebView browser)
    {
        browser.StateChanged += OnState;
        browser.Initialized += OnInitialized;
        browser.WebMessageReceived += OnMessage;
        browser.Error += OnError;
    }

    private void Unsubscribe(UIWebView browser)
    {
        browser.StateChanged -= OnState;
        browser.Initialized -= OnInitialized;
        browser.WebMessageReceived -= OnMessage;
        browser.Error -= OnError;
    }

    private void OnInitialized(UIWebView browser) { if (IsActive) { Log("原生引擎：" + browser.RuntimeVersion); UpdateControls(); } }
    private void OnState(UIWebView browser, UIWebViewState state)
    {
        if (!IsActive || !ReferenceEquals(Find<UIWebView>("browser"), browser)) return;
        Find<UILabel>("status")!.Text = (state.IsLoading ? "正在加载：" : "地址：") + state.Source;
        UpdateControls();
    }

    private bool IsLocalUri(string? source) => Uri.TryCreate(source, UriKind.Absolute, out var uri)
        && Uri.TryCreate(_site.StartUri, UriKind.Absolute, out var origin)
        && uri.Scheme == origin.Scheme && uri.Host == origin.Host && uri.Port == origin.Port;

    private void OnMessage(UIWebView browser, UIWebViewMessageEventArgs message)
    {
        if (IsActive && ReferenceEquals(Find<UIWebView>("browser"), browser) && IsLocalUri(message.Source)) Log("网页：" + message.Json);
    }

    private void OnError(UIWebView browser, UIWebViewErrorEventArgs error)
    {
        if (IsActive && ReferenceEquals(Find<UIWebView>("browser"), browser))
        {
            Find<UILabel>("status")!.Text = "网页错误：" + error.Exception.Message;
            Log(error.Operation + ": " + error.Exception.Message);
            UpdateControls();
        }
    }

    private Task SendAsync(UIButton sender, CancellationToken token) => Browser().PostWebMessageAsStringAsync(Find<UIInput>("message")!.Value ?? string.Empty, token);

    private async Task ReadProjectAsync(UIButton sender, CancellationToken token)
    {
        string json = await Browser().ExecuteScriptAsync("({ title: document.title, path: location.pathname, project: window.tcymProject })", token);
        if (IsActive && Find<UILabel>("result") is { } result) result.Text = json;
    }

    private void UpdateControls()
    {
        if (!IsActive || Find<UIWebView>("browser") is not { } browser) return;
        bool ready = browser.IsInitialized && !browser.IsDisposed;
        foreach (string id in new[] { "home", "notes", "reload" }) if (Find<UIButton>(id) is { } button) button.Disabled = !ready;
        if (Find<UIButton>("back") is { } back) back.Disabled = !ready || !browser.CanGoBack;
        if (Find<UIButton>("forward") is { } forward) forward.Disabled = !ready || !browser.CanGoForward;
        if (Find<UIButton>("stop") is { } stop) stop.Disabled = !ready || !browser.IsLoading;
        foreach (string id in new[] { "send", "script" }) if (Find<UIButton>(id) is { } button) button.Disabled = !ready || !IsLocalUri(browser.Source);
    }

    private void Log(string message)
    {
        _messages.Enqueue(message.Length <= 1200 ? message : message[..1200] + "…");
        while (_messages.Count > 24) _messages.Dequeue();
        if (Find<UILabel>("log") is { } log) log.Text = string.Join('\n', _messages);
    }

    public void OnRouteEnter(string? fromPath) { Subscribe(Browser()); UpdateControls(); }
    public void OnRouteLeave(string? toPath) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _lifetime.Cancel();
        if (Find<UIWebView>("browser") is { } browser) { Unsubscribe(browser); browser.Dispose(); }
        _lifetime.Dispose();
    }
}
