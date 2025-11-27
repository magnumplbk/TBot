using System.Threading.Tasks;

namespace Tbot.Common.Settings {
        public interface ISettingsStorage {
                Task<string> ReadAsync(string location);
                Task WriteAsync(string location, string content);
        }
}
