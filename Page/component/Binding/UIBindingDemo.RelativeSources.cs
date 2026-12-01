using TCYM.UI.Binding;
using TCYM.UI.Core;
using TCYM.UI.Elements;
using TCYM.UI.Elements.Collapse;
using TCYM.UI.Elements.Input;

namespace TCYM.UI.Example.Page.component.Binding;

internal sealed partial class UIBindingDemo
{
    /// <summary>同时展示本地、直接父级和跨过本地覆盖的页面上下文，以及运行时替换。</summary>
    private UIView CreateRelativeContextCard()
    {
        var localModel = new BindingDemoContextModel { Caption = "局部上下文 #1" };
        var selfModel = new BindingDemoContextModel { Caption = "控件自己的上下文" };
        int version = 1;
        var scope = new UIView
        {
            BindingContext = localModel,
            ClassName = "binding-relative-scope",
            Children =
            [
                new UILabel
                {
                    BindingContext = selfModel,
                    ClassName = "binding-result binding-result-neutral",
                    Binding = [new()
                    {
                        TargetProperty = UILabel.TextProperty,
                        Source = RelativeBindingSource.SelfContext,
                        SourceProperty = (BindingDemoContextModel vm) => vm.Caption,
                        StringFormat = "SelfContext：{0}"
                    }]
                },
                new UILabel
                {
                    // 子控件故意设置不同的本地上下文，ParentContext 仍选中父级 scope。
                    BindingContext = selfModel,
                    ClassName = "binding-result binding-result-success",
                    Binding = [new()
                    {
                        TargetProperty = UILabel.TextProperty,
                        Source = RelativeBindingSource.ParentContext,
                        SourceProperty = (BindingDemoContextModel vm) => vm.Caption,
                        StringFormat = "ParentContext：{0}"
                    }]
                },
                new UILabel
                {
                    BindingContext = selfModel,
                    ClassName = "binding-result binding-result-primary",
                    Binding = [new()
                    {
                        TargetProperty = UILabel.TextProperty,
                        Source = RelativeBindingSource.AncestorContext<UIBindingDemo>(),
                        SourceProperty = (BindingDemoViewModel vm) => vm.InputText,
                        StringFormat = "AncestorContext<UIBindingDemo>：{0}"
                    }]
                }
            ]
        };
        return Card(
            "自身与祖先 BindingContext",
            "前两个按钮修改当前实例的 Caption，标签显示修改次数；后两个按钮替换整个上下文。SelfContext 读取自身，ParentContext 读取直接父级，AncestorContext<T> 跨过局部覆盖读取指定祖先。",
            scope,
            new UIView
            {
                ClassName = "binding-action-row",
                Children =
                [
                    ActionButton("修改自身上下文", "binding-action-default", () => selfModel.ChangeCaption()),
                    ActionButton("修改父级数据", "binding-action-default", () => localModel.ChangeCaption()),
                    ActionButton("替换父级上下文", "binding-action-default", () =>
                    {
                        localModel = new BindingDemoContextModel { Caption = $"局部上下文 #{++version}" };
                        scope.BindingContext = localModel;
                    }),
                    ActionButton("替换页面上下文", "binding-action-primary", () =>
                        BindingContext = BindingDemoData.CreateModel(++_contextVersion))
                ]
            });
    }

    /// <summary>Self 选择控件本身；显式 Source 演示控件之间的实时联动，无需另建 ViewModel。</summary>
    private UIView CreateElementSourceCard()
    {
        var input = new UIInput
        {
            Value = "编辑我，下面的镜像立即变化",
            Placeholder = "清空后文字颜色变灰",
            ClassName = "binding-explicit-input",
            Binding = [new()
            {
                TargetProperty = UIInput.InputTextColorProperty,
                Source = RelativeBindingSource.Self,
                SourceProperty = (UIInput control) => control.Value,
                Converter = BindingDemoInputColorConverter.Instance
            }]
        };
        return Card(
            "控件属性作为 Source",
            "输入框以 Self.Value 决定自己的文字颜色；Label 以输入框为显式 Source。控件的值变化直接驱动绑定，清空和程序赋值同样生效。",
            input,
            new UILabel
            {
                ClassName = "binding-result binding-result-primary",
                Binding = [new()
                {
                    TargetProperty = UILabel.TextProperty,
                    Source = input,
                    SourceProperty = (UIInput control) => control.Value,
                    StringFormat = "源控件 Value：{0}"
                }]
            },
            ActionButton("程序修改源控件 Value", "binding-action-default", () => input.Value = $"程序赋值 {DateTime.Now:HH:mm:ss}"));
    }

    /// <summary>对应自定义 Header 图标场景；只读 IsExpanded 变化后通过内联 Convert 保留基础类并增加展开类。</summary>
    private UIView CreateCollapseAncestorCard()
    {
        var panel = new UICollapsePanel
        {
            ItemKey = "binding-camera",
            Header = new UIView
            {
                ClassName = "binding-collapse-header",
                Children =
                [
                    new UIIcon
                    {
                        Content = "&#xeb04;",
                        Binding = [new()
                        {
                            TargetProperty = UIIcon.ClassNameProperty,
                            Source = RelativeBindingSource.Ancestor<UICollapsePanel>(),
                            SourceProperty = (UICollapsePanel owner) => owner.IsExpanded,
                            // Convert 为普通委托，可直接内联条件判断，无需另建 Converter 类。
                            Convert = static (object? value, Type targetType, object? parameter) => value is true
                                ? "binding-collapse-icon binding-collapse-icon-expanded"
                                : "binding-collapse-icon"
                        }]
                    },
                    new UILabel { Text = "相机参数：展开后左侧自定义图标旋转并变绿" }
                ]
            },
            Content = new UILabel { Text = "此图标读取祖先面板 IsExpanded，状态提交后立即通知 Binding，不依赖手写 OnChange。" }
        };
        var collapse = new UICollapse { Items = [panel] };
        return Card(
            "祖先控件只读状态与 ClassName",
            "Ancestor<UICollapsePanel>() 自动跨越 Header 内部包装节点。SourceProperty 保持属性路径，条件判断直接写入 Convert lambda。",
            collapse,
            ActionButton("程序切换展开状态", "binding-action-default", () => collapse.Toggle(panel.ItemKey)));
    }
}
