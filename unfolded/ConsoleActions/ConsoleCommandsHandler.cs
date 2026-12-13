using FlowCommandLine;

namespace Aniliberty.Unfolded.ConsoleActions {

	public static class ConsoleCommandsHandler {

		public static ConsoleOptions? Handle(string fileVersion) {
			return CommandLine.Console()
				.Application("AniLiberty.Unfolded application", fileVersion, "Desktop client for Aniliberty.Top", "(c) 2026 EmptyFlow. All rights reserved.", "Aniliberty.Unfolded")
				.AddOption("wc", "windowsconsole", "Enabled console window (only for Windows)", "WindowsConsole", false)
				.AddOption("dwv", "disablewebview", "Disable using WebView event if it enabled in Settings", "DisableWebView", false)
				.RunOptions<ConsoleOptions>();
		}

	}

}
