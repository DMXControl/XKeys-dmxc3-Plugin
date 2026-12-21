using LumosLIB.Kernel.Plugin;
using LumosProtobuf.Input;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using XKeysSharp.Devices;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// The node type "X-keys Joystick" with the axes of the joystick of a device
    /// </summary>
    public sealed class JoystickNodeType : XKeysNodeType
    {
        public const string TYPE_ID = "Joystick";
        public const string X_PORT_ID = "X";
        public const string Y_PORT_ID = "Y";
        public const string Z_PORT_ID = "Z";

        public JoystickNodeType(IPlugin plugin) : base(CreateBuilder(plugin))
        {
        }

        protected override IEnumerable<PluginNodeElement> CreateElements(IDevice device)
        {
            return device is IDeviceWithJoystick ? new[] { CreateDeviceElement(device) } : Enumerable.Empty<PluginNodeElement>();
        }

        private static PluginNodeTypeBuilder CreateBuilder(IPlugin plugin)
        {
            return PluginNodeTypeBuilder.Create(plugin, TYPE_ID, "X-keys Joystick")
                .WithDescription("The joystick of an X-keys device")
                .AddOutput(X_PORT_ID, "X", EWellKnownInputType.Numeric, 0.0, 1.0)
                .AddOutput(Y_PORT_ID, "Y", EWellKnownInputType.Numeric, 0.0, 1.0)
                .AddOutput(Z_PORT_ID, "Z", EWellKnownInputType.Numeric, 0.0, 1.0);
        }
    }
}
