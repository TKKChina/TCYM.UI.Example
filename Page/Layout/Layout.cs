using TCYM.UI.Core;
using TCYM.UI.Core.Routing;
using TCYM.UI.Elements;
using TCYM.UI.Elements.Message;
using TCYM.UI.Example.Page.component.Home;

namespace TCYM.UI.Example.Page.Layout
{
    /// <summary>承载主菜单和组件示例内容。</summary>
    internal class Layout : UIView
    {
        internal Layout()
        {
            var router = Router.Create();
            ClassName = "main-view";
            var menu = new Menu
            {
                SelectChange = (_, item) =>
                {
                    if (item.Key == "logout")
                        Logout();
                    else if (ComponentOverviewCatalog.FindPath(item.Key) is { } path)
                        UIRouterNavigator.Navigate(path);
                }
            };
            router.OnRouteChanged += args =>
            {
                if (ComponentOverviewCatalog.FindMenuKey(args.ToPath) is { } key)
                    menu.SelectItem(key);
            };
            Children =
            [
                menu,
                new UIRouterView(router)
                {
                    ClassName = "router-view"
                }
            ];
        }

        /// <summary>退出登录，并在登录页显示后释放尚未使用的图表预加载页。</summary>
        private void Logout()
        {
            UISystem.Manager?.GetElementById<UICaptionBar>("demo-caption-bar")?.AddClass("login-caption-bar");
            UIRouterNavigator.NavigateById("login", replace: true);
            UIDispatcher.Post(() => UIRouterNavigator.DiscardPreloadedById("charts"));
            UISystem.SetWindowSize(1200, 800);
            UIMessage.Info("已退出登录");
        }
    }
}
