using Aniliberty.Unfolded.Configuration;
using Aniliberty.Unfolded.ConsoleActions;
using Aniliberty.Unfolded.Extras;
using Aniliberty.Unfolded.Middlewares;
using Aniliberty.Unfolded.Routes;
using WebApplaud.WebViewBinding;
using System.Runtime.InteropServices;
using System.Reflection;

#if DEBUG
using Microsoft.Extensions.FileProviders;
#else
using Microsoft.AspNetCore.StaticFiles;
#endif

namespace Aniliberty.Unfolded {
	public class Program {

#if !DEBUG
		private static Dictionary<string, byte[]> GetEmbeddedResources()
		{
			var assembly = Assembly.GetExecutingAssembly();
			var embeddedFolder = "HTMLPages";
			var defaultNamespace = assembly.GetName().Name ?? "";
			var prefix = $"{defaultNamespace}.{embeddedFolder}.";

			var dict = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

			foreach (var resName in assembly.GetManifestResourceNames())
			{
				if (!resName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;

				var onlyRelativePath = resName.Substring(prefix.Length);
				var extension = onlyRelativePath[onlyRelativePath.LastIndexOf('.')..];
				var path = onlyRelativePath[..(onlyRelativePath.LastIndexOf('.'))];
				var relativePath = path.Replace('.', '/') + extension;

				using var stream = assembly.GetManifestResourceStream(resName);
				if (stream == null) continue;

				using var ms = new MemoryStream();
				stream.CopyTo(ms);
				dict[relativePath] = ms.ToArray();
			}

			return dict;
		}


		public static string? GetContentType(string path) {
			var provider = new FileExtensionContentTypeProvider();
			if (provider.TryGetContentType(path, out var contentType)) return contentType;

			return null;
		}
#endif

		[STAThread]
		public static void Main(string[] args) {
			Version? version = Assembly.GetEntryAssembly()?.GetName().Version;
			string fileVersion = version is not null ? $"{version.Major}.{version.Minor}.{version.Build}" : "";

			Console.WriteLine("AniLiberty.Unfolded application");
			Console.WriteLine($"version {fileVersion}\n");

			ConsoleOptions? commandLineOptions = null;
			if (Environment.GetCommandLineArgs().Length > 1) commandLineOptions = ConsoleCommandsHandler.Handle(fileVersion);

			ThreadPool.SetMinThreads(workerThreads: 200, completionPortThreads: 200);

			var builder = WebApplication.CreateSlimBuilder(args);
			builder.WebHost.UseShutdownTimeout(TimeSpan.FromSeconds(2));
			builder.WebHost.ConfigureKestrel(serverOptions => {
				serverOptions.Limits.MaxConcurrentConnections = 10000;
				serverOptions.Limits.MaxConcurrentUpgradedConnections = 5000;
			});
			//TODO: try to use!!!
			//builder.WebHost.UseSockets();
			builder.Services.ConfigureHttpJsonOptions(options => {
				options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
			});
			// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
			builder.Services.AddOpenApi();
			builder.Services.AddHttpClient();
			builder.Services.AddResponseCompression(options => {
				options.EnableForHttps = true;
			});
			builder.Services.AddCors(options => {
				options.AddPolicy("AllowAll", policy => {
					policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
				});
			});
			builder.Services.AddProblemDetails();
			builder.Services.AddExceptionHandler<GlobalExceptionMiddleware>();

			builder.Services.AddHostedService<TorrentBackgroundService>();

			var app = builder.Build();
			app.UseCors("AllowAll");
			app.UseWebSockets();
			app.MapOpenApi();
			app.UseResponseCompression();
#if DEBUG
			app.UseStaticFiles(
				new StaticFileOptions {
					ServeUnknownFileTypes = true,
					FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "HTMLPages")),
					RequestPath = new PathString("/static")
				}
			);
#else
			var contents = GetEmbeddedResources();
			app.MapGet("/static/{*path}", async (HttpContext ctx, string? path) =>
			{
				path ??= "";
				path = path.TrimStart('/');

				if (contents.TryGetValue(path, out var bytes))
				{
					return Results.File(bytes, contentType: GetContentType(path) ?? "application/octet-stream");
				}

				return Results.NotFound();
			}).ExcludeFromDescription();
#endif

			app.UseExceptionHandler();

			app.MapGet("/", () => Results.Redirect("/static/releases.html"));

			GlobalConfig.Initialize(app);
			AppData.Initialize();
			Settings.Initialize();
			Releases.Initialize();
			MySelection.Initialize();
			TorrentClient.Initialize();

			var notDisableCommandLine = commandLineOptions is not null && commandLineOptions.WindowsConsole;
#if DEBUG
			notDisableCommandLine = true;
#endif
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) {
				if (notDisableCommandLine) {
					WindowsExtras.ShowConsoleWindow();
				}
				else {
					WindowsExtras.HideConsoleWindow();
				}
			}

			Settings.RegisterRoutes(app);
			Synchronize.RegisterRoutes(app);
			Releases.RegisterRoutes(app);
			VideoProxy.RegisterRoutes(app);
			MainMenu.RegisterRoutes(app);
			Authorize.RegisterRoutes(app);
			WebSocketHub.RegisterRoutes(app);
			TorrentClient.RegisterRoutes(app);
			CinemaHall.RegisterRoutes(app);
			MySelection.RegisterRoutes(app);
			Series.RegisterRoutes(app);
			Maintenance.RegisterRoutes(app);
			AppData.RegisterRoutes(app);

			var disabledWebView = commandLineOptions is not null && commandLineOptions.DisableWebView;
			if (!disabledWebView && Settings.EnabledWebView()) {
				// install webview library
				GlobalConfig.InstallWebView();
				try {
					using var webview = new Webview(debug: true, interceptExternalLinks: false);

					webview.SetTitle("Anilibert.Unfolded");
					webview.SetSize(1024, 768, WebviewHint.Default);
					webview.SetSize(800, 600, WebviewHint.Minimum);
					/*webview.RunScriptWithReturn("evalTest", (id, req) => {
						Console.WriteLine(req);
						webview.Return(id, RPCResult.Success, "{ \"result\": 42 }");
					});*/
					webview.OpenUrl(GlobalConfig.GetApplicationUrl(Releases.IsEmptyData() || AppData.IsFirstStart()));
					app.Start();
					webview.Run();
				}
				catch (Exception ex) {
					Console.WriteLine("Error while open WebView: " + ex.Message);
				}
			}
			else {
#if !DEBUG
				// open url in browser
				GlobalConfig.OpenUrl(Releases.IsEmptyData() || AppData.IsFirstStart());
#endif

				app.Run();
			}

			AppData.Finilize();
			WebSocketHub.Finilize();
		}
	}

}
