using LumosLIB.Kernel.Plugin;
using LumosProtobuf.Input;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using XKeysSharp.Devices;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// The node type "X-keys Device" with the LEDs and the backlight of a device. Each LED can be switched on and set to flash instead of being steadily on.
    /// </summary>
    public sealed class DeviceNodeType : XKeysNodeType
    {
        public const string TYPE_ID = "Device";
        public const string GREEN_LED_PORT_ID = "GreenLED";
        public const string GREEN_LED_FLASH_PORT_ID = "GreenLEDFlash";
        public const string RED_LED_PORT_ID = "RedLED";
        public const string RED_LED_FLASH_PORT_ID = "RedLEDFlash";
        public const string FLASH_SPEED_PORT_ID = "FlashSpeed";
        public const string BLUE_BACKLIGHT_PORT_ID = "BlueBacklight";
        public const string RED_BACKLIGHT_PORT_ID = "RedBacklight";

        public DeviceNodeType(IPlugin plugin) : base(CreateBuilder(plugin))
        {
        }

        protected override IEnumerable<PluginNodeElement> CreateElements(IDevice device)
        {
            return new[] { CreateDeviceElement(device) };
        }

        private static PluginNodeTypeBuilder CreateBuilder(IPlugin plugin)
        {
            return PluginNodeTypeBuilder.Create(plugin, TYPE_ID, "X-keys Device")
                .WithDescription("The LEDs and the backlight of an X-keys device")
                .AddInput(GREEN_LED_PORT_ID, "Green LED", EWellKnownInputType.Bool)
                .AddInput(GREEN_LED_FLASH_PORT_ID, "Green LED Flash", EWellKnownInputType.Bool)
                .AddInput(RED_LED_PORT_ID, "Red LED", EWellKnownInputType.Bool)
                .AddInput(RED_LED_FLASH_PORT_ID, "Red LED Flash", EWellKnownInputType.Bool)
                .AddInput(FLASH_SPEED_PORT_ID, "Flash Speed", EWellKnownInputType.Numeric, 0.0, 1.0)
                .AddInput(BLUE_BACKLIGHT_PORT_ID, "Blue Backlight", EWellKnownInputType.Numeric, 0.0, 1.0)
                .AddInput(RED_BACKLIGHT_PORT_ID, "Red Backlight", EWellKnownInputType.Numeric, 0.0, 1.0);
        }
    }
}
