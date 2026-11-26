namespace LRReader.UWP.Views.Controls;

[ContentProperty(Name = "Control")]
public sealed partial class ModernInput : ContentControl
{
	public ModernInput()
	{
		this.DefaultStyleKey = typeof(ModernInput);
		IsEnabledChanged += ModernInput_IsEnabledChanged;
	}

	private void ModernInput_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if ((bool)e.NewValue)
			VisualStateManager.GoToState(this, "Normal", true);
		else
			VisualStateManager.GoToState(this, "Disabled", true);
	}

	[GeneratedDependencyProperty]
	public partial object? Control { get; set; }

	[GeneratedDependencyProperty(DefaultValueCallback = "GetDefaultThickness")]
	public partial Thickness TextMargin { get; set; }

	private static object GetDefaultThickness() => new Thickness(0);

	[GeneratedDependencyProperty]
	public partial bool IsButton { get; set; }

	partial void OnIsButtonChanged(bool newValue) => IsTabStop = newValue;

	[GeneratedDependencyProperty(DefaultValueCallback = "GetDefaultRightColumnWidth")]
	public partial GridLength RightColumnWidth { get; set; }

	private static object GetDefaultRightColumnWidth() => GridLength.Auto;

	public event RoutedEventHandler? Click;

}
