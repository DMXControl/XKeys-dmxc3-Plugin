using LumosLIB.Kernel.Plugin;
using LumosProtobuf.Input;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using XKeysSharp.Devices;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// The node type "X-keys T-Bar" with the T-bar of a device
    /// </summary>
    public sealed class TBarNodeType : XKeysNodeType
    {
        public const string TYPE_ID = "TBar";
        public const string POSITION_PORT_ID = "Position";

        public TBarNodeType(IPlugin plugin) : base(CreateBuilder(plugin))
        {
        }

        protected override IEnumerable<PluginNodeElement> CreateElements(IDevice device)
        {
            return device is IDeviceWithTBar ? new[] { CreateDeviceElement(device) } : Enumerable.Empty<PluginNodeElement>();
        }

        protected override void OnDeviceAttached(IDevice device)
        {
            if (device is not IDeviceWithTBar deviceWithTBar)
                return;

            var elementID = GetDeviceElementID(device);
            ObserveProperties(device, deviceWithTBar, propertyName =>
            {
                // The device sends the position as byte
                if ((propertyName == nameof(IDeviceWithTBar.TBarPosition)) && (deviceWithTBar.TBarPosition is { } position))
                    SetOutputValue(elementID, POSITION_PORT_ID, position / byte.MaxValue);
            });
        }

        protected override void AddLegacyMappings(PluginNodeTypeBuilder builder, IDevice device)
        {
            if (device is IDeviceWithTBar)
                builder.AddLegacyMapping(CreateLegacyID(device, "TBar"), false, GetDeviceElementID(device), POSITION_PORT_ID);
        }

        private static PluginNodeTypeBuilder CreateBuilder(IPlugin plugin)
        {
            return PluginNodeTypeBuilder.Create(plugin, TYPE_ID, "X-keys T-Bar")
                .WithDescription("The T-bar of an X-keys device")
                .AddOutput(POSITION_PORT_ID, "Position", EWellKnownInputType.Numeric, 0.0, 1.0);
        }
    }
}
