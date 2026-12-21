using LumosLIB.Kernel.Plugin;
using LumosProtobuf.Input;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using XKeysSharp.Devices;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// The node type "X-keys Jog/Shuttle" with the jog wheel and the shuttle ring of a device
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

        private static PluginNodeTypeBuilder CreateBuilder(IPlugin plugin)
        {
            return PluginNodeTypeBuilder.Create(plugin, TYPE_ID, "X-keys Jog/Shuttle")
                .WithDescription("The jog wheel and the shuttle ring of an X-keys device")
                .AddOutput(JOG_PORT_ID, "Jog", EWellKnownInputType.Numeric)
                .AddOutput(SHUTTLE_PORT_ID, "Shuttle", EWellKnownInputType.Numeric, 0.0, 1.0);
        }
    }
}
