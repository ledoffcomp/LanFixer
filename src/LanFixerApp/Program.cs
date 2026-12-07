using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Windows;

namespace LanFixerApp;

public class Program
{
	[DllImport("user32.dll")]
	private static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

	[STAThread]
	public static void Main(string[] args)
	{
		try
		{
			SetProcessDpiAwarenessContext(new IntPtr(-4));
		}
		catch
		{
		}
		string text = null;
		for (int i = 0; i < args.Length; i++)
		{
			if (args[i] == "--preview-shot" && i + 1 < args.Length)
			{
				text = args[i + 1];
			}
		}
		if (text == null && !IsAdministrator())
		{
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(Assembly.GetExecutingAssembly().Location);
				processStartInfo.Verb = "runas";
				processStartInfo.UseShellExecute = true;
				ProcessStartInfo startInfo = processStartInfo;
				Process.Start(startInfo);
				return;
			}
			catch
			{
				return;
			}
		}
		Application application = new Application();
		application.ShutdownMode = ShutdownMode.OnMainWindowClose;
		MainWindow mainWindow = (MainWindow)(application.MainWindow = new MainWindow(text));
		if (text != null)
		{
			mainWindow.Show();
			application.Run();
		}
		else
		{
			mainWindow.ShowDialog();
		}
	}

	private static bool IsAdministrator()
	{
		try
		{
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			WindowsPrincipal windowsPrincipal = new WindowsPrincipal(current);
			return windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}
}
