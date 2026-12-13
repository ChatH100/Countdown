using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using ClassIsland.Core.Abstractions.Controls;
using Countdown.Models;

namespace Countdown;

public partial class CountdownSettingsControl : ComponentBase<CountdownSettings>
{
    private bool _isBound;

    public CountdownSettingsControl()
    {
        InitializeComponent();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (_isBound || Settings is null)
        {
            return;
        }

        _isBound = true;

        // 直接绑定到设置对象，不依赖 DataContext：
        // ClassIsland 的设置页会把宿主的 DataContext 提供给设置控件，导致相对绑定找不到 Settings。
        ExamNameBox.Bind(TextBox.TextProperty,
            new Binding(nameof(CountdownSettings.ExamName)) { Source = Settings, Mode = BindingMode.TwoWay });
        ExamDatePicker.Bind(DatePicker.SelectedDateProperty,
            new Binding(nameof(CountdownSettings.ExamDate)) { Source = Settings, Mode = BindingMode.TwoWay });
        NextExamNameBox.Bind(TextBox.TextProperty,
            new Binding(nameof(CountdownSettings.NextExamName)) { Source = Settings, Mode = BindingMode.TwoWay });
        NextExamDatePicker.Bind(DatePicker.SelectedDateProperty,
            new Binding(nameof(CountdownSettings.NextExamDate)) { Source = Settings, Mode = BindingMode.TwoWay });
        CarouselIntervalBox.Bind(NumericUpDown.ValueProperty,
            new Binding(nameof(CountdownSettings.CarouselIntervalSeconds)) { Source = Settings, Mode = BindingMode.TwoWay });
    }
}
