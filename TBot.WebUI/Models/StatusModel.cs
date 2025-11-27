using System.Collections.Generic;

namespace TBot.WebUI.Models {
        public class StatusModel {
                public string SettingsProvider { get; set; } = string.Empty;
                public string SettingsLocation { get; set; } = string.Empty;
                public string LogsPath { get; set; } = string.Empty;
                public List<string> Instances { get; set; } = new();
                public string? LoadError { get; set; }

                public int InstanceCount => Instances?.Count ?? 0;
        }
}
