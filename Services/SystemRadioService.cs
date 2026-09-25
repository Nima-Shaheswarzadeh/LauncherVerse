using System;
using System.Linq;
using System.Threading.Tasks;
using Windows.Devices.Radios;

namespace LauncherVerse.Services
{
    public static class SystemRadioService
    {
        public static async Task<bool?> IsEnabledAsync(RadioKind kind)
        {
            if (await Radio.RequestAccessAsync() != RadioAccessStatus.Allowed) return null;
            Radio? radio = (await Radio.GetRadiosAsync()).FirstOrDefault(item => item.Kind == kind);
            return radio is null ? null : radio.State == RadioState.On;
        }

        public static async Task<bool> SetEnabledAsync(RadioKind kind, bool enabled)
        {
            if (await Radio.RequestAccessAsync() != RadioAccessStatus.Allowed) return false;
            Radio? radio = (await Radio.GetRadiosAsync()).FirstOrDefault(item => item.Kind == kind);
            if (radio is null) return false;
            return await radio.SetStateAsync(enabled ? RadioState.On : RadioState.Off) == RadioAccessStatus.Allowed;
        }
    }
}
