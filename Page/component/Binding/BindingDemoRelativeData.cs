using SkiaSharp;
using TCYM.UI.Binding;

namespace TCYM.UI.Example.Page.component.Binding;

/// <summary>用于区分控件自身与局部父级的数据上下文；替换实例与修改属性均可观察。</summary>
internal sealed class BindingDemoContextModel : ObservableObject
{
    private string _caption = string.Empty;
    private string? _initialCaption;
    private int _changeCount;

    /// <summary>由标签绑定显示的当前值；变化时发布 Caption 的 PropertyChanged。</summary>
    public string Caption { get => _caption; set => SetProperty(ref _caption, value); }

    /// <summary>修改当前实例的属性，显示明确次数，便于与替换整个上下文的动作区分。</summary>
    internal void ChangeCaption()
    {
        _initialCaption ??= Caption;
        Caption = $"{_initialCaption}（属性已修改 {++_changeCount} 次）";
    }
}

/// <summary>Self.Value 的只读投影：空值灰色，非空值蓝色。</summary>
internal sealed class BindingDemoInputColorConverter : IBindingValueConverter
{
    public static BindingDemoInputColorConverter Instance { get; } = new();
    public object Convert(object? value, Type targetType, object? parameter)
        => string.IsNullOrEmpty(value as string) ? SKColors.Gray : new SKColor(22, 119, 255);
    public object ConvertBack(object? value, Type sourceType, object? parameter) => BindingValue.Unset;
}

