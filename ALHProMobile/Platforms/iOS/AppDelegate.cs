using System;
using Foundation;
using UIKit;
using ALHProMobile.Services;

namespace ALHProMobile;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
	protected override MauiApp CreateMauiApp()
	{
		try
		{
			StartupTrace.Write("CreateMauiApp enter");
			var app = MauiProgram.CreateMauiApp();
			StartupTrace.Write("CreateMauiApp built");
			return app;
		}
		catch (Exception ex)
		{
			StartupTrace.Write("CreateMauiApp EX: " + ex);
			throw;
		}
	}

	public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
	{
		StartupTrace.Write("FinishedLaunching enter");
		try
		{
			CrashCatcher.Install();
		}
		catch (Exception ex)
		{
			StartupTrace.Write("CrashCatcher.Install EX: " + ex);
		}
		try
		{
			NcnnEnv.Ensure();
		}
		catch (Exception ex)
		{
			StartupTrace.Write("NcnnEnv.Ensure EX: " + ex);
		}
		try
		{
			bool ok = base.FinishedLaunching(application, launchOptions);
			StartupTrace.Write("FinishedLaunching ok " + ok);
			return ok;
		}
		catch (Exception ex)
		{
			StartupTrace.Write("FinishedLaunching EX: " + ex);
			throw;
		}
	}
}
