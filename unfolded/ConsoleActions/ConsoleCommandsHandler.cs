using FlowCommandLine;

namespace Aniliberty.Unfolded.ConsoleActions {

	public static class ConsoleCommandsHandler {

		public static ConsoleOptions? Handle(string fileVersion) {
			return CommandLine.Console()
				.Application("AniLiberty.Unfolded application", fileVersion, "Desktop client for Aniliberty.Top", "(c) 2026 EmptyFlow. All rights reserved.", "Aniliberty.Unfolded")
				.AddOptions([
					FlowCommandParameter.CreateDefault("windowsconsole", "wc", "Enabled console window (only for Windows)"),
					FlowCommandParameter.CreateDefault("disablewebview", "dwv", "Disable using WebView event if it enabled in Settings"),
				])
				.RunOptions<ConsoleOptions>();
		}

	}

}
