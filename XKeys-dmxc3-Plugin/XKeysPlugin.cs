using LumosLIB.Kernel.Log;
using Microsoft.Extensions.Logging;
using org.dmxc.lumos.Kernel.Plugin;
using XKeys_dmxc3_Plugin.NodeTypes;
using XKeys_dmxc3_Plugin.Plugin.Logging;
using XKeysSharp;
using XKeysSharp.Devices;
using XKeys = XKeysSharp.XKeysSharp;

namespace XKeys_dmxc3_Plugin
{
    public class XKeysPlugin : KernelPluginBase
    {
        internal static readonly ILumosLog Log = LumosLogger.getInstance(nameof(XKeysPlugin));

        private readonly object _devicesSync = new object();
        private readonly List<IDevice> _devices = new List<IDevice>();
        private readonly List<XKeysNodeType> _nodeTypes = new List<XKeysNodeType>();

        public XKeysPlugin() : base("{a21635df-3aa1-46f9-9430-564dbae08314}", "XKeys-Plugin")
        {
            Tools.LoggerFactory = new LoggerFactory();
            Tools.LoggerFactory.AddProvider(new LumosLogWrapperProvider(nameof(XKeysPlugin)));
        }

        protected override void initializePlugin()
        {
            Log.Info("Initialize");
        }

        protected override void startupPlugin()
        {
            Log.Info("Startup");
            lock (_devicesSync)
            {
                _nodeTypes.Add(new ButtonNodeType(this));
                _nodeTypes.Add(new JogShuttleNodeType(this));
                _nodeTypes.Add(new TBarNodeType(this));
                _nodeTypes.Add(new JoystickNodeType(this));
                _nodeTypes.Add(new DeviceNodeType(this));
                _nodeTypes.Add(new LcdNodeType(this));
            }

            XKeys.Instance.Connected += XKeys_Connected;
            XKeys.Instance.Disconnected += XKeys_Disconnected;
            foreach (var device in XKeys.Instance.Devices)
                AddDevice(device);
        }

        protected override void shutdownPlugin()
        {
            Log.Info("Shutdown");
            XKeys.Instance.Connected -= XKeys_Connected;
            XKeys.Instance.Disconnected -= XKeys_Disconnected;
            lock (_devicesSync)
            {
                _nodeTypes.ForEach(nodeType => nodeType.Dispose());
                _nodeTypes.Clear();
                _devices.Clear();
            }
        }

        private void XKeys_Connected(object? sender, IDevice device) => AddDevice(device);

        private void XKeys_Disconnected(object? sender, IDevice device) => RemoveDevice(device);

        private void AddDevice(IDevice device)
        {
            // The serial number identifies the elements of the device
            if (string.IsNullOrEmpty(device.SerialNumber))
            {
                Log.Warn($"Ignore {device.Name} without serial number");
                return;
            }

            lock (_devicesSync)
            {
                if (_devices.Contains(device))
                    return;

                Log.Info($"Connect to {device.Name} SN:{device.SerialNumber}");
                _devices.Add(device);
                UpdateElements();
            }
        }

        private void RemoveDevice(IDevice device)
        {
            lock (_devicesSync)
            {
                if (!_devices.Remove(device))
                    return;

                Log.Info($"Disconnect from {device.Name} SN:{device.SerialNumber}");
                UpdateElements();
            }
        }

        private void UpdateElements()
        {
            foreach (var nodeType in _nodeTypes)
                nodeType.SetDevices(_devices);
        }
    }
}
