using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using LRReader.Avalonia.Extensions;

namespace LRReader.Avalonia.Views.Controls;

[PseudoClasses(":isbutton", ":pressed")]
public sealed partial class ModernInput : ContentControl
{
	public ModernInput()
	{
	}

	protected override void OnLoaded(RoutedEventArgs e)
	{
		base.OnLoaded(e);

		this.SetRepositionAnimation();
	}

	protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
	{
		base.OnApplyTemplate(e);

		PseudoClasses.Set(":isbutton", IsButton);
		PseudoClasses.Set(":pressed", false);
	}

	public Thickness TextMargin
	{
		get => GetValue(TextMarginProperty);
		set => SetValue(TextMarginProperty, value);
	}

	public bool IsButton
	{
		get => GetValue(IsButtonProperty);
		set => SetValue(IsButtonProperty, IsTabStop = value);
	}

	public GridLength RightColumnWidth
	{
		get => GetValue(RightColumnWidthProperty);
		set => SetValue(RightColumnWidthProperty, value);
	}

	public event EventHandler<RoutedEventArgs>? Click
	{
		add => AddHandler(ClickEvent, value);
		remove => RemoveHandler(ClickEvent, value);
	}

	public static readonly StyledProperty<Thickness> TextMarginProperty = AvaloniaProperty.Register<ModernInput, Thickness>("TextMargin", new Thickness(0));
	public static readonly StyledProperty<bool> IsButtonProperty = AvaloniaProperty.Register<ModernInput, bool>("IsButton");
	public static readonly StyledProperty<GridLength> RightColumnWidthProperty = AvaloniaProperty.Register<ModernInput, GridLength>("RightColumnWidth", GridLength.Auto);
	public static readonly RoutedEvent<RoutedEventArgs> ClickEvent = RoutedEvent.Register<ModernInput, RoutedEventArgs>(nameof(Click), RoutingStrategies.Bubble);
}
