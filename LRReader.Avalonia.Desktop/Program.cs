using Avalonia;
using LRReader.Avalonia.Extensions;
using LRReader.Shared.Services;
using System;

namespace LRReader.Avalonia.Desktop;

static class Program
{
	// Initialization code. Don't use any Avalonia, third-party APIs or any
	// SynchronizationContext-reliant code before AppMain is called: things aren't initialized
	// yet and stuff might break.
	[STAThread]
	public static void Main(string[] args)
	{
		Init.EarlyInit(new DummyEntryPoint());
		BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
	}

	// Avalonia configuration, don't remove; also used by visual designer.
	public static AppBuilder BuildAvaloniaApp() =>
		AppBuilder.Configure<App>()
		.UsePlatformDetect()
		.UseWaylandWithFallback()
		.UseOpenSans()
		.With(new SkiaOptions
		{
			MaxGpuResourceSizeBytes = 536870912 // 512mib
		})
		.With(new Win32PlatformOptions
		{
			OverlayPopups = true
		})
		.With(new X11PlatformOptions
		{
			RenderingMode = [X11RenderingMode.Vulkan, X11RenderingMode.Glx, X11RenderingMode.Software],
			OverlayPopups = true, // Otherwise teaching tip breaks
			WmClass = "net.guerra24.lrreader"
		})
		.With(new WaylandPlatformOptions
		{
			AppId = "net.guerra24.lrreader"
		})
#if DEBUG
		.WithDeveloperTools()
#endif
		.LogToTrace();
}

internal class DummyEntryPoint : IEntryPoint { }
