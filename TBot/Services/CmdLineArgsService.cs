using System.Linq;
using Tbot.Includes;

namespace Tbot.Services {
	public static class CmdLineArgsService {
		public static void DoParse(string[] args) {
			int argLen = args.Length;

			for (int i = 0; i < argLen; i++) {
				string cArg = args.ElementAt(i);
				if(cArg == "--help") {
					printHelp = true;
                                } else if (cArg.Contains("--settings")) {
                                        string userInput = GetUserValue(cArg);
                                        if (userInput.Length > 0) {
                                                settingsPath.Set(userInput);
                                        }
                                } else if (cArg.Contains("--settings-provider")) {
                                        string userInput = GetUserValue(cArg);
                                        if (userInput.Length > 0) {
                                                settingsProvider.Set(userInput);
                                        }
                                } else if (cArg.Contains("--settings-postgres-connection")) {
                                        string userInput = GetUserValue(cArg);
                                        if (userInput.Length > 0) {
                                                postgresConnection.Set(userInput);
                                        }
                                } else if (cArg.Contains("--settings-postgres-table")) {
                                        string userInput = GetUserValue(cArg);
                                        if (userInput.Length > 0) {
                                                postgresTable.Set(userInput);
                                        }
                                } else if (cArg.Contains("--settings-key")) {
                                        string userInput = GetUserValue(cArg);
                                        if (userInput.Length > 0) {
                                                settingsKey.Set(userInput);
                                        }
                                } else if (cArg.Contains("--log")) {
                                        string userInput = GetUserValue(cArg);
                                        if (userInput.Length > 0) {
                                                logPath.Set(userInput);
                                        }
				}
			}
		}

		private static string GetUserValue(string argument) {
			string value = "";
			string[] splitted = argument.Split('=');
			if (splitted.Length == 2) {
				value = splitted[1];
			}
			return value;
		}

                public static bool printHelp = false;
                public static Optional<string> settingsPath = Optional<string>.Empty();
                public static Optional<string> settingsProvider = Optional<string>.Empty();
                public static Optional<string> postgresConnection = Optional<string>.Empty();
                public static Optional<string> postgresTable = Optional<string>.Empty();
                public static Optional<string> settingsKey = Optional<string>.Empty();
                public static Optional<string> logPath = Optional<string>.Empty();

                public static string helpStr = @"
                        --help Prints this help
                        --settings=<settings filepath>
                        --settings-provider=<file|postgres>
                        --settings-key=<settings identifier>
                        --settings-postgres-connection=<connection string>
                        --settings-postgres-table=<table name>
                        --log=<logpath>
                ";
        }
}

