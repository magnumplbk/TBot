using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Tbot.Common.Settings {
        public class FileSettingsStorage : ISettingsStorage {
                public async Task<string> ReadAsync(string location) {
                        if (File.Exists(location) == false) {
                                throw new Exception($"{location} does not exist.");
                        }

                        return await File.ReadAllTextAsync(location);
                }

                public async Task WriteAsync(string location, string content) {
                        await File.WriteAllTextAsync(location, content, Encoding.Default);
                }
        }
}
