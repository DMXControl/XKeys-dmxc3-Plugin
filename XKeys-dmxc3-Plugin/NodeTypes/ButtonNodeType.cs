using LumosLIB.Kernel.Plugin;
using LumosProtobuf.Input;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using XKeysSharp;
using XKeysSharp.Devices;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// The node type "X-keys Button" with a key of a device and its LEDs. Each LED can be switched on and set to flash instead of being steadily on.
    /// </summary>
    public sealed class ButtonNodeType : XKeysNodeType
    {
        public const string TYPE_ID = "Button";
        public const string PRESSED_PORT_ID = "Pressed";
        public const string BLUE_LED_PORT_ID = "BlueLED";
        public const string BLUE_LED_FLASH_PORT_ID = "BlueLEDFlash";
        public const string RED_LED_PORT_ID = "RedLED";
        public const string RED_LED_FLASH_PORT_ID = "RedLEDFlash";

        public ButtonNodeType(IPlugin plugin) : base(CreateBuilder(plugin))
        {
        }

        public static string GetElementID(IDevice device, IButton button) => $"{device.SerialNumber}:{button.Number}";

        protected override IEnumerable<PluginNodeElement> CreateElements(IDevice device)
        {
            if (device is not IDeviceWithButtons<IButton> { Buttons: { } buttons })
                return Enumerable.Empty<PluginNodeElement>();

            var deviceName = GetDeviceName(device);
            return buttons.OrderBy(button => button.Number)
                .Select(button => new PluginNodeElement(GetElementID(device, button), $"{deviceName} Button {button.Number}"));
        }

        private static PluginNodeTypeBuilder CreateBuilder(IPlugin plugin)
        {
            return PluginNodeTypeBuilder.Create(plugin, TYPE_ID, "X-keys Button")
                .WithDescription("A key of an X-keys device with its LEDs")
                .AddOutput(PRESSED_PORT_ID, "Pressed", EWellKnownInputType.Bool)
                .AddInput(BLUE_LED_PORT_ID, "Blue LED", EWellKnownInputType.Bool)
                .AddInput(BLUE_LED_FLASH_PORT_ID, "Blue LED Flash", EWellKnownInputType.Bool)
                .AddInput(RED_LED_PORT_ID, "Red LED", EWellKnownInputType.Bool)
                .AddInput(RED_LED_FLASH_PORT_ID, "Red LED Flash", EWellKnownInputType.Bool);
        }
    }
}
