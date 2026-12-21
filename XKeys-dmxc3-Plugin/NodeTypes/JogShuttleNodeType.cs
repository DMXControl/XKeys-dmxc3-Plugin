using LumosLIB.Kernel.Plugin;
using LumosProtobuf.Input;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using XKeysSharp.Devices;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// The node type "X-keys Jog/Shuttle" with the jog wheel and the shuttle ring of a device.
    /// The jog counts the steps of the wheel, up when it is turned clockwise and down otherwise.
    /// </summary>
    public sealed class JogShuttleNodeType : XKeysNodeType
    {
        public const string TYPE_ID = "JogShuttle";
        public const string JOG_PORT_ID = "Jog";
        public const string SHUTTLE_PORT_ID = "Shuttle";

        public JogShuttleNodeType(IPlugin plugin) : base(CreateBuilder(plugin))
        {
        }

        protected override IEnumerable<PluginNodeElement> CreateElements(IDevice device)
        {
            return device is IDeviceWithJogShuttle ? new[] { CreateDeviceElement(device) } : Enumerable.Empty<PluginNodeElement>();
        }

        protected override void OnDeviceAttached(IDevice device)
        {
            if (device is not IDeviceWithJogShuttle deviceWithJogShuttle)
                return;

            var elementID = GetDeviceElementID(device);
            ObserveProperties(device, deviceWithJogShuttle, propertyName =>
            {
                switch (propertyName)
                {
                    case nameof(IDeviceWithJogShuttle.Jog) when deviceWithJogShuttle.Jog is { } jog:
                        SetOutputValue(elementID, JOG_PORT_ID, (double)jog);
                        break;
                    case nameof(IDeviceWithJogShuttle.Shuttle) when deviceWithJogShuttle.Shuttle is { } shuttle:
                        SetOutputValue(elementID, SHUTTLE_PORT_ID, shuttle);
                        break;
                }
            });
        }

        protected override void AddLegacyMappings(PluginNodeTypeBuilder builder, IDevice device)
        {
            if (device is not IDeviceWithJogShuttle)
                return;

            var elementID = GetDeviceElementID(device);
            builder.AddLegacyMapping(CreateLegacyID(device, "Jog"), false, elementID, JOG_PORT_ID)
                .AddLegacyMapping(CreateLegacyID(device, "Shuttle"), false, elementID, SHUTTLE_PORT_ID);
        }

        private static PluginNodeTypeBuilder CreateBuilder(IPlugin plugin)
        {
            return PluginNodeTypeBuilder.Create(plugin, TYPE_ID, "X-keys Jog/Shuttle")
                .WithDescription("The jog wheel and the shuttle ring of an X-keys device")
                .AddOutput(JOG_PORT_ID, "Jog", EWellKnownInputType.Numeric)
                .AddOutput(SHUTTLE_PORT_ID, "Shuttle", EWellKnownInputType.Numeric, -1.0, 1.0);
        }
    }
}
