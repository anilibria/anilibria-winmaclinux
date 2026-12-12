namespace Aniliberty.Unfolded.Models.Settings {

	public class ApplicationSettingsMaintenanceModel {

		public int ApiAddress { get; set; }

		public string AppAddressCustom { get; set; } = "";

		public int PosterAddress { get; set; }

		public string PosterAddressCustom { get; set; } = "";

		public bool EnableWebView { get; set; } = false;

	}

}
