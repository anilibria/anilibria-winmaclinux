using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Aniliberty.Unfolded.Configuration
{

	public static class GlobalConfig
	{

		private static int m_applicationPort = 8689;

		private static string m_pathToCache = "";

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ApplicationPort() => m_applicationPort;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string PathToCache() => m_pathToCache;

		public static void Initialize(WebApplication app)
		{
			//var availablePort = GetAvailablePort(8689);
			var localDataFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			m_pathToCache = Path.Combine(localDataFolder, "AnilibertyUnfolded");
			if (!Directory.Exists(m_pathToCache)) Directory.CreateDirectory(m_pathToCache);

			//m_applicationPort = availablePort;

			app.Urls.Add("http://localhost:" + m_applicationPort);

			Console.WriteLine("Path to cache: " + m_pathToCache);
		}

		public static string GetApplicationUrl(bool needWelcome) {
			var url = "http://localhost:" + m_applicationPort;
			if (needWelcome) url += "/static/welcome.html";

			return url;
		}

		private static void SaveEmbeddedWebViewLibrary(string filename) {
			var assembly = Assembly.GetExecutingAssembly();

			var dict = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

			foreach (var resName in assembly.GetManifestResourceNames()) {
				Console.WriteLine(resName);
				if (resName != filename) continue;

				using var stream = assembly.GetManifestResourceStream(resName);
				if (stream == null) continue;

#if DEBUG
				filename = Path.Combine(System.AppContext.BaseDirectory, filename);
#endif
				using var file = File.OpenWrite(filename);
				stream.CopyTo(file);
				file.Flush();
				file.Close();
			}
		}

		public static void InstallWebView() {
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) {
				SaveEmbeddedWebViewLibrary("webview.dll");
				SaveEmbeddedWebViewLibrary("WebView2Loader.dll");
				
			}
			else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) {
				SaveEmbeddedWebViewLibrary("libwebview.so");
			}
			else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX)) {
				SaveEmbeddedWebViewLibrary("libwebview.dylib");
			}
		}

		public static void OpenUrl(bool needWelcome)
		{
			var url = "http://localhost:" + m_applicationPort;
			if (needWelcome) url += "/static/welcome.html";

			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
			}
			else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
			{
				Process.Start("xdg-open", url);
			}
			else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
			{
				Process.Start("open", url);
			}
		}

		public static void OpenPathInSystem(string path)
		{
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true });
			}
			else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
			{
				Process.Start("xdg-open", path);
			}
			else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
			{
				Process.Start("open", path);
			}
		}

		private static int GetAvailablePort(int startingPort)
		{
			var properties = IPGlobalProperties.GetIPGlobalProperties();

			var closedPorts = properties.GetActiveTcpConnections()
				.Where(n => n.LocalEndPoint.Port >= startingPort)
				.Select(n => n.LocalEndPoint.Port)
				.Union(
					properties.GetActiveTcpListeners()
						.Where(n => n.Port >= startingPort)
						.Select(n => n.Port)
				)
				.Union(
					properties.GetActiveUdpListeners()
						.Where(n => n.Port >= startingPort)
						.Select(n => n.Port)
				);

			return Enumerable.Range(startingPort, ushort.MaxValue)
				.FirstOrDefault(i => !closedPorts.Contains(i));
		}

	}

}
