using Android;
using Android.Content;
using Android.Content.PM;
using Android.Provider;
using AndroidX.Activity.Result;
using AndroidX.Activity.Result.Contract;
using AndroidX.AppCompat.App;
using AndroidX.Core.Content;
using Avalonia.Android;
using AlertDialog = AndroidX.AppCompat.App.AlertDialog;

namespace LRReader.Avalonia.Android;

[Activity(
	Label = "LRReader",
	Theme = "@style/MyTheme.NoActionBar",
	Icon = "@drawable/icon",
	MainLauncher = true)]
public class PermissionGateActivity : AppCompatActivity, IActivityResultCallback
{
	private ActivityResultLauncher? _permissionLauncher;
	private AlertDialog? _rationaleDialog;
	private bool _hasRequestedOnce;

	protected override void OnCreate(Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);

		_permissionLauncher = RegisterForActivityResult(
			new ActivityResultContracts.RequestPermission(),
			this);
	}

	protected override void OnResume()
	{
		base.OnResume();

		if (!OperatingSystem.IsAndroidVersionAtLeast(37) || ContextCompat.CheckSelfPermission(this, Manifest.Permission.AccessLocalNetwork) == Permission.Granted)
		{
			_rationaleDialog?.Dismiss();
			StartAvaloniaApp();
			return;
		}

		if (!_hasRequestedOnce)
		{
			_hasRequestedOnce = true;
			_permissionLauncher?.Launch(Manifest.Permission.AccessLocalNetwork);
		}
		else if (_rationaleDialog is not { IsShowing: true })
		{
			ShowPermissionRequiredDialog();
		}
	}

	public void OnActivityResult(Java.Lang.Object? result)
	{
		if (result is Java.Lang.Boolean b && b.BooleanValue())
			StartAvaloniaApp();
		else
			ShowPermissionRequiredDialog();
	}

	private void ShowPermissionRequiredDialog()
	{
		if (!OperatingSystem.IsAndroidVersionAtLeast(37))
			return;

		bool canAskAgain = ShouldShowRequestPermissionRationale(Manifest.Permission.AccessLocalNetwork);

		var builder = new AlertDialog.Builder(this)
			.SetTitle("Local Network Access Required")!
			.SetMessage("This app needs access to your local network.")!
			.SetCancelable(false)!
			.SetNegativeButton("Exit", (_, _) => FinishAffinity());

		if (canAskAgain)
			builder.SetPositiveButton("Try Again", (_, _) =>
			{
				if (!OperatingSystem.IsAndroidVersionAtLeast(37))
					return;
				_permissionLauncher?.Launch(Manifest.Permission.AccessLocalNetwork);
			});
		else
			builder.SetPositiveButton("Open Settings", (_, _) =>
			{
				var intent = new Intent(Settings.ActionApplicationDetailsSettings);
				intent.SetData(global::Android.Net.Uri.FromParts("package", PackageName, null));
				StartActivity(intent);
			});

		_rationaleDialog = builder.Show();
	}

	private void StartAvaloniaApp()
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
