using System;
using Foundation;
using UIKit;
using ALHProMobile.Services;

namespace ALHProMobile;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

	public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
	{
		try
		{
			CrashCatcher.Install();
		}
		catch
		{
		}
		try
		{
			NcnnEnv.Ensure();
		}
		catch
		{
		}
		return base.FinishedLaunching(application, launchOptions);
	}
}
