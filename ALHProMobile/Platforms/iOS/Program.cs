using System;
using ALHProMobile.Services;
using ObjCRuntime;
using UIKit;

namespace ALHProMobile;

public class Program
{
	private static void Main(string[] args)
	{
		EarlyLog.Write("== Program.Main enter");
		EarlyLog.Install();
		try
		{
			Runtime.MarshalManagedException += (s, e) =>
				EarlyLog.Write("!! MarshalManagedException mode=" + e.ExceptionMode + " " + e.Exception);
		}
		catch (Exception ex)
		{
			EarlyLog.Write("!! hook MarshalManagedException failed: " + ex.Message);
		}
		try
		{
			UIApplication.Main(args, null, typeof(AppDelegate));
			EarlyLog.Write("== UIApplication.Main returned");
		}
		catch (Exception ex2)
		{
			EarlyLog.Write("== UIApplication.Main EX: " + ex2);
			throw;
		}
	}
}
