using Android;
using Android.Content;
using Android.Content.PM;
using Android.Provider;
using AndroidX.Activity.Result;
using AndroidX.Activity.Result.Contract;
using AndroidX.AppCompat.App;
using AndroidX.Core.Content;
using Avalonia.Android;
using Google.Android.Material.Color;
using Google.Android.Material.Dialog;
using AlertDialog = AndroidX.AppCompat.App.AlertDialog;

namespace LRReader.Avalonia.Android;

[Activity(
	Label = "LRReader",
	Theme = "@style/MyTheme.NoActionBar",
	Icon = "@drawable/icon",
	MainLauncher = true)]
public class NetworkPermissionActivity : AppCompatActivity, IActivityResultCallback
{
	private ActivityResultLauncher? _launcher;
	private AlertDialog? _dialog;
	private bool _hasRequestedOnce;

	protected override void OnCreate(Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);

		DynamicColors.ApplyToActivityIfAvailable(this);

		_launcher = RegisterForActivityResult(
			new ActivityResultContracts.RequestPermission(),
			this);
	}

	protected override void OnResume()
	{
		base.OnResume();

		if (!OperatingSystem.IsAndroidVersionAtLeast(37) || ContextCompat.CheckSelfPermission(this, Manifest.Permission.AccessLocalNetwork) == Permission.Granted)
		{
			_dialog?.Dismiss();
			LaunchAvalonia();
			return;
		}

		if (!_hasRequestedOnce)
		{
			_hasRequestedOnce = true;
			_launcher?.Launch(Manifest.Permission.AccessLocalNetwork);
		}
		else if (_dialog is not { IsShowing: true })
		{
			ShowDialog();
		}
	}

	public void OnActivityResult(Java.Lang.Object? result)
	{
		if (result is Java.Lang.Boolean b && b.BooleanValue())
			LaunchAvalonia();
		else
			ShowDialog();
	}

	private void ShowDialog()
	{
		if (!OperatingSystem.IsAndroidVersionAtLeast(37))
			return;

		bool canAskAgain = ShouldShowRequestPermissionRationale(Manifest.Permission.AccessLocalNetwork);

		var builder = new MaterialAlertDialogBuilder(this)
			.SetTitle("LRReader needs Local Network access permission")!
			.SetMessage("For obvious reasons...")!
			.SetCancelable(false)!
			.SetNegativeButton("Exit", (_, _) => FinishAffinity());

		if (canAskAgain)
			builder.SetPositiveButton("Try Again", (_, _) =>
			{
				if (!OperatingSystem.IsAndroidVersionAtLeast(37))
					return;
				_launcher?.Launch(Manifest.Permission.AccessLocalNetwork);
			});
		else
			builder.SetPositiveButton("Open Settings", (_, _) =>
			{
				var intent = new Intent(Settings.ActionApplicationDetailsSettings);
				intent.SetData(global::Android.Net.Uri.FromParts("package", PackageName, null));
				StartActivity(intent);
			});

		_dialog = builder.Show();
	}

	private void LaunchAvalonia()
	{
		StartActivity(new Intent(this, typeof(MainActivity)));
		Finish();
	}
}

[Activity(
	Label = "LRReader",
	Theme = "@style/MyTheme.NoActionBar",
	Icon = "@drawable/icon",
	ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density | ConfigChanges.FontScale)]
public class MainActivity : AvaloniaMainActivity
{
}
