using Microsoft.AspNetCore.Mvc;
using Tbot.Common.Settings;
using TBot.WebUI.Models;
using System.IO;
using System.Threading.Tasks;

namespace TBot.WebUI.Controllers {
        public class StatusController : Controller {
                private static string NormalizeLocation(string location) {
                        if (SettingsService.ProviderType == SettingsProviderType.File) {
                                return Path.GetFullPath(location);
                        }

                        return location;
                }

                private static void AddInstanceAlias(StatusModel model, string alias) {
                        if (string.IsNullOrWhiteSpace(alias))
                                return;

                        if (model.Instances.Contains(alias) == false) {
                                model.Instances.Add(alias);
                        }
                }

                private async Task<StatusModel> BuildModelAsync() {
                        var status = new StatusModel {
                                SettingsProvider = SettingsService.ProviderType.ToString(),
                                SettingsLocation = NormalizeLocation(SettingsService.GlobalSettingsPath),
                                LogsPath = SettingsService.ProviderType == SettingsProviderType.File
                                        ? Path.GetFullPath(SettingsService.LogsPath)
                                        : SettingsService.LogsPath
                        };

                        try {
                                var settings = await SettingsService.GetSettings(SettingsService.GlobalSettingsPath);

                                if (SettingsService.IsSettingSet(settings, "Instances")) {
                                        foreach (var instance in settings.Instances) {
                                                var alias = SettingsService.IsSettingSet(instance, "Alias") ? (string) instance.Alias : "";
                                                AddInstanceAlias(status, alias);
                                        }
                                } else {
                                        AddInstanceAlias(status, "MAIN");
                                }
                        } catch (Exception ex) {
                                status.LoadError = ex.Message;
                        }

                        return status;
                }

                [HttpGet]
                public async Task<IActionResult> Index() {
                        var model = await BuildModelAsync();
                        return View(model);
                }
        }
}
