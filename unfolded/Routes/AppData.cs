using Aniliberty.Unfolded.Configuration;
using Aniliberty.Unfolded.Models.AppDatas;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Aniliberty.Unfolded.Routes
{

	public static class AppData
	{

		private static AppDataModel m_appData = new AppDataModel();

		internal static AppDataModel Model => m_appData;

		public static void Initialize()
		{
			var path = Path.Combine(GlobalConfig.PathToCache(), "appdata");
			if (File.Exists(path))
			{
				var json = File.ReadAllText(path);
				var serialized = JsonSerializer.Deserialize(json, AppJsonSerializerContext.Default.AppDataModel);
				if (serialized != null) m_appData = serialized;
			}
		}

		public static void Finilize()
		{
			m_appData.LastAppStart = DateTime.Now;
			m_appData.AppStartCounter += 1;
			SaveSettingsSync();
		}

		public static bool IsFirstStart() => m_appData.AppStartCounter == 0;

		public static void RegisterRoutes(WebApplication app)
		{
			app.MapGet("/appdata/hidedreleases", () => Results.Json(m_appData.HidedReleases, AppJsonSerializerContext.Default));
			app.MapGet("/appdata/hidedrelease", ([FromQuery] int id) => Results.Content(m_appData.HidedReleases.Contains(id) ? "true" : "false"));
			app.MapGet("/appdata/cinemahall", () => Results.Json(m_appData.Cinemahall, AppJsonSerializerContext.Default));
			app.MapPost("/appdata/hidedreleases/{action}", ([FromRoute] string action, [FromBody] IEnumerable<int> ids) => EditHidedReleases(action, ids));
			app.MapPost("/appdata/cinemahall/{action}", ([FromRoute] string action, [FromBody] IEnumerable<int> ids) => EditCinemahall(action, ids));
			app.MapPost("/appdata/watchrelease", ([FromQuery] int id) => WatchRelease(id));
			app.MapPost("/appdata/watchvideorelease", ([FromQuery] int id, [FromQuery] string episode, [FromQuery] long time) => WatchVideoRelease(id, episode, time));
			app.MapGet("/appdata/watchvideorelease", ([FromQuery] int id) => GetWatchVideoRelease(id));
			app.MapGet("/appdata/lastwatchvideorelease", GetLastWatchVideoRelease);
		}

		private static async Task<IResult> WatchRelease(int id)
		{
			if (m_appData.HistoryWatch.TryGetValue(id, out var _))
			{
				m_appData.HistoryWatch[id] = DateTime.Now;
			}
			else
			{
				m_appData.HistoryWatch.Add(id, DateTime.Now);
			}

			try
			{
				await SaveSettings();
			}
			catch
			{
			}

			return Results.Ok();
		}

		private static async Task<IResult> WatchVideoRelease(int id, string episode, long time)
		{
			if (m_appData.HistoryWatchVideo.TryGetValue(id, out var _))
			{
				m_appData.HistoryWatchVideo[id] = new AppDataModelWatchVideoModel { Hit = DateTime.Now, VideoId = episode, Time = time };
			}
			else
			{
				m_appData.HistoryWatchVideo.Add(id, new AppDataModelWatchVideoModel { Hit = DateTime.Now, VideoId = episode, Time = time });
			}

			try
			{
				await SaveSettings();
			}
			catch
			{
			}

			return Results.Ok();
		}

		private static IResult GetWatchVideoRelease(int id)
		{

			if (m_appData.HistoryWatchVideo.TryGetValue(id, out var item))
			{
				return Results.Json(item, AppJsonSerializerContext.Default);
			}

			return Results.Content("null", "application/json");
		}

		private static IResult GetLastWatchVideoRelease()
		{
			if (!m_appData.HistoryWatchVideo.Any()) return Results.Content("null", "application/json");

			var item = m_appData.HistoryWatchVideo.OrderByDescending(a => a.Value.Hit).First().Value;
			var videoReleaseId = Releases.GetEpisodeRelease(item.VideoId);
			if (videoReleaseId == -1) return Results.Content("null", "application/json");

			return Results.Json(
				new AppDataModelWatchReleaseVideoModel
				{
					Hit = item.Hit,
					Time = item.Time,
					VideoId = item.VideoId,
					ReleaseId = videoReleaseId
				},
				AppJsonSerializerContext.Default
			);
		}

		public static async Task<IResult> EditHidedReleases(string action, IEnumerable<int> ids)
		{
			if (ids is null || !ids.Any()) return Results.NoContent();

			var lowerAction = action.ToLowerInvariant();
			if (lowerAction == "add")
			{
				var newIds = ids.Except(m_appData.HidedReleases);
				foreach (var newId in newIds) m_appData.HidedReleases.Add(newId);
			}
			if (lowerAction == "remove")
			{
				foreach (var removeId in ids) m_appData.HidedReleases.Remove(removeId);
			}

			await SaveSettings();

			return Results.StatusCode(200);
		}

		public static async Task<IResult> EditCinemahall(string action, IEnumerable<int> ids)
		{
			if (ids is null || !ids.Any()) return Results.NoContent();

			var lowerAction = action.ToLowerInvariant();
			if (lowerAction == "add")
			{
				var newIds = ids.Except(m_appData.Cinemahall);
				m_appData.Cinemahall.AddRange(newIds);
			}
			if (lowerAction == "remove") m_appData.Cinemahall = m_appData.Cinemahall.Where(a => !ids.Contains(a)).ToList();

			await SaveSettings();

			return Results.StatusCode(200);
		}

		private static async Task SaveSettings()
		{
			var path = Path.Combine(GlobalConfig.PathToCache(), "appdata");
			var json = JsonSerializer.Serialize(m_appData, AppJsonSerializerContext.Default.AppDataModel);
			await File.WriteAllTextAsync(path, json);
		}

		private static void SaveSettingsSync() {
			var path = Path.Combine(GlobalConfig.PathToCache(), "appdata");
			var json = JsonSerializer.Serialize(m_appData, AppJsonSerializerContext.Default.AppDataModel);
			File.WriteAllText(path, json);
		}

		public static bool InHidedReleases(int id) => m_appData.HidedReleases.Contains(id);

		public static bool InCinemahall(int id) => m_appData.Cinemahall.Contains(id);

		public static bool IsNeedToUpdateCommonThings() => m_appData.AppStartCounter % 3 == 0;

		public static bool IsInWatchHistory(int id) => m_appData.HistoryWatch.ContainsKey(id) || m_appData.HistoryWatchVideo.ContainsKey(id);

		public static DateTime? GetDateWatchReleaseHistory(int id)
		{
			if (m_appData.HistoryWatchVideo.ContainsKey(id))
			{
				return m_appData.HistoryWatchVideo[id].Hit;
			}
			if (m_appData.HistoryWatch.ContainsKey(id))
			{
				return m_appData.HistoryWatch[id];
			}

			return null;
		}

		public static int GetCinemahallOrder(int id)
		{
			var index = m_appData.Cinemahall.IndexOf(id);
			return index == -1 ? 99999 : index;
		}

		public static bool IsInOnlyWatchHistory(int id) => m_appData.HistoryWatch.ContainsKey(id);

		public static DateTime? GetDateOnlyWatchHistory(int id)
		{
			if (m_appData.HistoryWatch.ContainsKey(id))
			{
				return m_appData.HistoryWatch[id];
			}

			return null;
		}

		public static bool IsInOnlyWatchVideoHistory(int id) => m_appData.HistoryWatchVideo.ContainsKey(id);

		public static DateTime? GetDateOnlyWatchVideoHistory(int id)
		{
			if (m_appData.HistoryWatchVideo.ContainsKey(id))
			{
				return m_appData.HistoryWatchVideo[id].Hit;
			}

			return null;
		}

		internal static async Task RemoveCinemahall(IEnumerable<int> result)
		{
			var ids = m_appData.Cinemahall.ToHashSet();
			foreach (int deleteId in result)
			{
				if (ids.Contains(deleteId)) m_appData.Cinemahall.Remove(deleteId);
			}

			await SaveSettings();
		}

		internal static async Task RemoveAllCinemahall()
		{
			m_appData.Cinemahall.Clear();
			await SaveSettings();
		}

		internal static async Task ChangeOrderInCinemahall(int movedReleaseId, int dropReleaseId)
		{
			var list = m_appData.Cinemahall.ToList();
			var isLess = list.IndexOf(movedReleaseId) < list.IndexOf(dropReleaseId);
			list.Remove(movedReleaseId);
			var dropIndex = list.IndexOf(dropReleaseId);
			list.Insert(dropIndex + (isLess ? 1 : 0), movedReleaseId);

			m_appData.Cinemahall = list;

			await SaveSettings();
		}

	}

}
