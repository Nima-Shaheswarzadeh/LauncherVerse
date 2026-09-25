using System;
using System.Runtime.InteropServices;

namespace LauncherVerse.Services
{
    public static class SystemVolumeService
    {
        public static float GetVolumePercent()
        {
            WithEndpoint(endpoint =>
            {
                Marshal.ThrowExceptionForHR(endpoint.GetMasterVolumeLevelScalar(out float level));
                _lastLevel = level;
            });
            return Math.Clamp(_lastLevel * 100f, 0f, 100f);
        }

        public static void SetVolumePercent(double value)
        {
            float scalar = (float)Math.Clamp(value / 100d, 0d, 1d);
            WithEndpoint(endpoint => Marshal.ThrowExceptionForHR(endpoint.SetMasterVolumeLevelScalar(scalar, Guid.Empty)));
            _lastLevel = scalar;
        }

        private static float _lastLevel;

        private static void WithEndpoint(Action<IAudioEndpointVolume> action)
        {
            IMMDeviceEnumerator enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
            try
            {
                Marshal.ThrowExceptionForHR(enumerator.GetDefaultAudioEndpoint(EDataFlow.Render, ERole.Multimedia, out IMMDevice device));
                try
                {
                    Guid iid = typeof(IAudioEndpointVolume).GUID;
                    Marshal.ThrowExceptionForHR(device.Activate(ref iid, ClsContext.All, IntPtr.Zero, out object endpointObject));
                    IAudioEndpointVolume endpoint = (IAudioEndpointVolume)endpointObject;
                    try
                    {
                        action(endpoint);
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(endpoint);
                    }
                }
                finally
                {
                    Marshal.ReleaseComObject(device);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("System volume error: " + ex.Message);
            }
            finally
            {
                Marshal.ReleaseComObject(enumerator);
            }
        }

        private enum EDataFlow { Render, Capture, All }
        private enum ERole { Console, Multimedia, Communications }

        [Flags]
        private enum ClsContext : uint
        {
            InprocServer = 0x1,
            InprocHandler = 0x2,
            LocalServer = 0x4,
            RemoteServer = 0x10,
            All = InprocServer | InprocHandler | LocalServer | RemoteServer
        }

        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
        private class MMDeviceEnumeratorComObject { }

        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            [PreserveSig] int EnumAudioEndpoints(EDataFlow dataFlow, uint stateMask, out IntPtr devices);
            [PreserveSig] int GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice device);
            [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IMMDevice device);
            [PreserveSig] int RegisterEndpointNotificationCallback(IntPtr client);
            [PreserveSig] int UnregisterEndpointNotificationCallback(IntPtr client);
        }

        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [PreserveSig] int Activate(ref Guid iid, ClsContext context, IntPtr activationParams, [MarshalAs(UnmanagedType.IUnknown)] out object instance);
            [PreserveSig] int OpenPropertyStore(uint access, out IntPtr properties);
            [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);
            [PreserveSig] int GetState(out uint state);
        }

        [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioEndpointVolume
        {
            [PreserveSig] int RegisterControlChangeNotify(IntPtr notify);
            [PreserveSig] int UnregisterControlChangeNotify(IntPtr notify);
            [PreserveSig] int GetChannelCount(out uint channelCount);
            [PreserveSig] int SetMasterVolumeLevel(float levelDb, Guid eventContext);
            [PreserveSig] int SetMasterVolumeLevelScalar(float level, Guid eventContext);
            [PreserveSig] int GetMasterVolumeLevel(out float levelDb);
            [PreserveSig] int GetMasterVolumeLevelScalar(out float level);
            [PreserveSig] int SetChannelVolumeLevel(uint channel, float levelDb, Guid eventContext);
            [PreserveSig] int SetChannelVolumeLevelScalar(uint channel, float level, Guid eventContext);
            [PreserveSig] int GetChannelVolumeLevel(uint channel, out float levelDb);
            [PreserveSig] int GetChannelVolumeLevelScalar(uint channel, out float level);
            [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool mute, Guid eventContext);
            [PreserveSig] int GetMute(out bool mute);
            [PreserveSig] int GetVolumeStepInfo(out uint step, out uint stepCount);
            [PreserveSig] int VolumeStepUp(Guid eventContext);
            [PreserveSig] int VolumeStepDown(Guid eventContext);
            [PreserveSig] int QueryHardwareSupport(out uint mask);
            [PreserveSig] int GetVolumeRange(out float minDb, out float maxDb, out float incrementDb);
        }
    }
}
