using org.dmxc.lumos.Kernel.Input.v2;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using XKeysSharp.Devices;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// A node type of the plugin, whose elements are the connected devices or their parts.
    /// The elements of a missing device are not offered, so its nodes show that the values are missing.
    /// </summary>
    public abstract class XKeysNodeType : IDisposable
    {
        public const string CATEGORY = "X-keys";

        private readonly IPluginNodeType _type;

        protected XKeysNodeType(PluginNodeTypeBuilder builder)
        {
            _type = InputManager.getInstance().RegisterPluginNodeType(builder.WithCategory(CATEGORY));
        }

        public void Dispose() => _type.Dispose();

        /// <param name="devices">The connected devices, all with a serial number</param>
        public void SetDevices(IEnumerable<IDevice> devices)
        {
            _type.SetElements(devices.SelectMany(CreateElements).ToList());
        }

        /// <summary>
        /// The element of a whole device. Its ID is the serial number, which does not change.
        /// </summary>
        protected static PluginNodeElement CreateDeviceElement(IDevice device) => new PluginNodeElement(device.SerialNumber!, GetDeviceName(device));

        protected static string GetDeviceName(IDevice device) => $"{device.Name} ({device.SerialNumber})";

        /// <returns>No elements, if the device does not have the parts of the type</returns>
        protected abstract IEnumerable<PluginNodeElement> CreateElements(IDevice device);
    }
}
