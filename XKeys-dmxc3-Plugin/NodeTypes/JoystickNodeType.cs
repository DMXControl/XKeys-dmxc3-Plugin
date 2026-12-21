using LumosLIB.Kernel.Plugin;
using LumosProtobuf.Input;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using XKeysSharp.Devices;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// The node type "X-keys Joystick" with the axes of the joystick of a device. X and Y are 0 in the middle, Z is the rotation.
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

        protected override void OnDeviceAttached(IDevice device)
        {
            if (device is not IDeviceWithJoystick deviceWithJoystick)
                return;

            var elementID = GetDeviceElementID(device);
            ObserveProperties(device, deviceWithJoystick, propertyName =>
            {
                switch (propertyName)
                {
                    case nameof(IDeviceWithJoystick.JoystickX) when deviceWithJoystick.JoystickX is { } x:
                        SetOutputValue(elementID, X_PORT_ID, ToAxisValue(x));
                        break;
                    case nameof(IDeviceWithJoystick.JoystickY) when deviceWithJoystick.JoystickY is { } y:
                        SetOutputValue(elementID, Y_PORT_ID, ToAxisValue(y));
                        break;
                    case nameof(IDeviceWithJoystick.JoystickZ) when deviceWithJoystick.JoystickZ is { } z:
                        SetOutputValue(elementID, Z_PORT_ID, z / byte.MaxValue);
                        break;
                }
            });
        }

        protected override void AddLegacyMappings(PluginNodeTypeBuilder builder, IDevice device)
        {
            if (device is not IDeviceWithJoystick)
                return;

            var elementID = GetDeviceElementID(device);
            builder.AddLegacyMapping(CreateLegacyID(device, "Joystick-X"), false, elementID, X_PORT_ID)
                .AddLegacyMapping(CreateLegacyID(device, "Joystick-Y"), false, elementID, Y_PORT_ID)
                .AddLegacyMapping(CreateLegacyID(device, "Joystick-Z"), false, elementID, Z_PORT_ID);
        }

        /// <param name="value">The byte of the device, which is a signed value</param>
        private static double ToAxisValue(double value) => Math.Clamp((sbyte)(byte)value / (double)sbyte.MaxValue, -1.0, 1.0);

        private static PluginNodeTypeBuilder CreateBuilder(IPlugin plugin)
        {
            return PluginNodeTypeBuilder.Create(plugin, TYPE_ID, "X-keys Joystick")
                .WithDescription("The joystick of an X-keys device")
                .AddOutput(X_PORT_ID, "X", EWellKnownInputType.Numeric, -1.0, 1.0)
                .AddOutput(Y_PORT_ID, "Y", EWellKnownInputType.Numeric, -1.0, 1.0)
                .AddOutput(Z_PORT_ID, "Z", EWellKnownInputType.Numeric, 0.0, 1.0);
        }
    }
}
