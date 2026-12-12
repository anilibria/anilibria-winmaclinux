using Aniliberty.Unfolded.Configuration;
using Aniliberty.Unfolded.Models.Settings;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Aniliberty.Unfolded.Routes
{

	public static class Settings
	{

		private static ApplicationSettingsModel m_settings = new ApplicationSettingsModel();

		internal static ApplicationSettingsModel Model => m_settings;

		public static void Initialize()
		{
			var path = Path.Combine(GlobalConfig.PathToCache(), "settings");
			if (File.Exists(path))
			{
				var json = File.ReadAllText(path);
				var serialized = JsonSerializer.Deserialize(json, AppJsonSerializerContext.Default.ApplicationSettingsModel);
				if (serialized != null) m_settings = serialized;
			}
		}

		public static void RegisterRoutes(WebApplication app)
		{
			app.MapGet("/settings/bypage", ([FromQuery] string page) => ByPage(page));
			app.MapPost("/settings/save/releases", ([FromBody] ApplicationSettingsReleasesModel model, CancellationToken cancellationToken) => SaveReleases(model, cancellationToken));
			app.MapPost("/settings/save/videoplayer", ([FromBody] ApplicationSettingsVideoplayerModel model, CancellationToken cancellationToken) => SaveVideoPlayer(model, cancellationToken));
			app.MapPost("/settings/save/torrent", ([FromBody] ApplicationSettingsTorrentModel model, CancellationToken cancellationToken) => SaveTorrent(model, cancellationToken));
			app.MapPost("/settings/save/cinemahall", ([FromBody] ApplicationSettingsCinemaHallModel model, CancellationToken cancellationToken) => SaveCinemaHall(model, cancellationToken));
			app.MapPost("/settings/save/mypage", ([FromBody] ApplicationSettingsMyPageModel model, CancellationToken cancellationToken) => SaveMyPage(model, cancellationToken));
			app.MapPost("/settings/save/series", ([FromBody] ApplicationSettingsSeriesModel model, CancellationToken cancellationToken) => SaveSeries(model, cancellationToken));
			app.MapPost("/settings/save/maintenance", ([FromBody] ApplicationSettingsMaintenanceModel model, CancellationToken cancellationToken) => SaveMaintenance(model, cancellationToken));
		}

		internal static bool EnabledWebView() => Model.Maintenance.EnableWebView;

		private static IResult ByPage(string page)
		{

			switch (page)
			{
				case "releases": return Results.Json(m_settings.Releases, AppJsonSerializerContext.Default);
				case "videoplayer": return Results.Json(m_settings.VideoPlayer, AppJsonSerializerContext.Default);
				case "torrent": return Results.Json(m_settings.Torrent, AppJsonSerializerContext.Default);
				case "cinemahall": return Results.Json(m_settings.Cinamahall, AppJsonSerializerContext.Default);
				case "mypage": return Results.Json(m_settings.MyPage, AppJsonSerializerContext.Default);
				case "series": return Results.Json(m_settings.Series, AppJsonSerializerContext.Default);
				case "maintenance": return Results.Json(m_settings.Maintenance, AppJsonSerializerContext.Default);
				default: return Results.NotFound();
			}
		}

		private static async Task<IResult> SaveMaintenance(ApplicationSettingsMaintenanceModel model, CancellationToken cancellationToken) {
			if (model == null) return Results.StatusCode(400);

			m_settings.Maintenance = model;

			var json = JsonSerializer.Serialize(m_settings, AppJsonSerializerContext.Default.ApplicationSettingsModel);
			var path = Path.Combine(GlobalConfig.PathToCache(), "settings");
			await File.WriteAllTextAsync(path, json, cancellationToken);

			return Results.Ok();
		}

		private static async Task<IResult> SaveSeries(ApplicationSettingsSeriesModel model, CancellationToken cancellationToken) {
			if (model == null) return Results.StatusCode(400);

			m_settings.Series = model;

			var json = JsonSerializer.Serialize(m_settings, AppJsonSerializerContext.Default.ApplicationSettingsModel);
			var path = Path.Combine(GlobalConfig.PathToCache(), "settings");
			await File.WriteAllTextAsync(path, json, cancellationToken);

			return Results.Ok();
		}

		private static async Task<IResult> SaveMyPage(ApplicationSettingsMyPageModel model, CancellationToken cancellationToken)
		{
			if (model == null) return Results.StatusCode(400);

			m_settings.MyPage = model;

			var json = JsonSerializer.Serialize(m_settings, AppJsonSerializerContext.Default.ApplicationSettingsModel);
			var path = Path.Combine(GlobalConfig.PathToCache(), "settings");
			await File.WriteAllTextAsync(path, json, cancellationToken);

			return Results.Ok();
		}

		private static async Task<IResult> SaveCinemaHall(ApplicationSettingsCinemaHallModel model, CancellationToken cancellationToken)
		{
			if (model == null) return Results.StatusCode(400);

			m_settings.Cinamahall = model;

			var json = JsonSerializer.Serialize(m_settings, AppJsonSerializerContext.Default.ApplicationSettingsModel);
			var path = Path.Combine(GlobalConfig.PathToCache(), "settings");
			await File.WriteAllTextAsync(path, json, cancellationToken);

			return Results.Ok();
		}

		private static async Task<IResult> SaveTorrent(ApplicationSettingsTorrentModel model, CancellationToken cancellationToken)
		{
			if (model == null) return Results.StatusCode(400);

			model.PathToDownloads = m_settings.Torrent.PathToDownloads; // path to download changed in another way

			m_settings.Torrent = model;

			var json = JsonSerializer.Serialize(m_settings, AppJsonSerializerContext.Default.ApplicationSettingsModel);
			var path = Path.Combine(GlobalConfig.PathToCache(), "settings");
			await File.WriteAllTextAsync(path, json, cancellationToken);

			return Results.Ok();
		}

		private static async Task<IResult> SaveVideoPlayer(ApplicationSettingsVideoplayerModel model, CancellationToken cancellationToken)
		{
			if (model == null) return Results.StatusCode(400);

			m_settings.VideoPlayer = model;

			var json = JsonSerializer.Serialize(m_settings, AppJsonSerializerContext.Default.ApplicationSettingsModel);
			var path = Path.Combine(GlobalConfig.PathToCache(), "settings");
			await File.WriteAllTextAsync(path, json, cancellationToken);

			return Results.Ok();
		}

		private static async Task<IResult> SaveReleases(ApplicationSettingsReleasesModel model, CancellationToken cancellationToken)
		{
			if (model == null) return Results.StatusCode(400);

			m_settings.Releases = model;

			var json = JsonSerializer.Serialize(m_settings, AppJsonSerializerContext.Default.ApplicationSettingsModel);
			var path = Path.Combine(GlobalConfig.PathToCache(), "settings");
			await File.WriteAllTextAsync(path, json, cancellationToken);

			return Results.Ok();
		}

	}

}
