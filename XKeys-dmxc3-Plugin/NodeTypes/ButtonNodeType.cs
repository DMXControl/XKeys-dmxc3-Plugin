using LumosLIB.Kernel.Plugin;
using LumosProtobuf.Input;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using XKeysSharp;
using XKeysSharp.Devices;
using T = LumosLIB.Tools.I18n.DummyT;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// The node type "X-keys Button" with a key of a device and its LEDs. The user selects the device and then one of its keys.
    /// Each LED can be switched on and set to flash instead of being steadily on.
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

        protected override IEnumerable<PluginNodeElement> CreateElements(IDevice device)
        {
            var containerID = GetContainerID(device);
            return GetButtons(device).OrderBy(button => button.Number)
                .Select(button => new PluginNodeElement(CreateElementID(device, button.Number), $"Button {button.Number}", containerID: containerID));
        }

        protected override void OnDeviceAttached(IDevice device)
        {
            foreach (var button in GetButtons(device))
            {
                var elementID = CreateElementID(device, button.Number);
                SetOutputValue(elementID, PRESSED_PORT_ID, IsPressed(button));
                ObserveProperties(device, button, propertyName =>
                {
                    if (propertyName == nameof(IButton.ButtonState))
                        SetOutputValue(elementID, PRESSED_PORT_ID, IsPressed(button));
                });
            }
        }

        protected override void ApplyInput(IDevice device, string elementID, string portID)
        {
            var button = GetButtons(device).FirstOrDefault(button => CreateElementID(device, button.Number) == elementID);
            switch (portID)
            {
                case BLUE_LED_PORT_ID:
                case BLUE_LED_FLASH_PORT_ID:
                    if (button is IButtonWithBlueLED buttonWithBlueLED)
                        buttonWithBlueLED.SetBlueLEDState(GetLEDState(GetBoolInput(elementID, BLUE_LED_PORT_ID), GetBoolInput(elementID, BLUE_LED_FLASH_PORT_ID)));
                    break;
                case RED_LED_PORT_ID:
                case RED_LED_FLASH_PORT_ID:
                    if (button is IButtonWithRedLED buttonWithRedLED)
                        buttonWithRedLED.SetRedLEDState(GetLEDState(GetBoolInput(elementID, RED_LED_PORT_ID), GetBoolInput(elementID, RED_LED_FLASH_PORT_ID)));
                    break;
            }
        }

        protected override void AddLegacyMappings(PluginNodeTypeBuilder builder, IDevice device)
        {
            foreach (var button in GetButtons(device))
            {
                var elementID = CreateElementID(device, button.Number);
                builder.AddLegacyMapping(CreateLegacyID(device, $"Button:{button.Number}"), false, elementID, PRESSED_PORT_ID)
                    .AddLegacyMapping(CreateLegacyID(device, $"Button{button.Number}-SetBlueLED"), true, elementID, BLUE_LED_PORT_ID)
                    .AddLegacyMapping(CreateLegacyID(device, $"Button{button.Number}-SetRedLED"), true, elementID, RED_LED_PORT_ID);
            }
        }

        private static IEnumerable<IButton> GetButtons(IDevice device)
        {
            return (device as IDeviceWithButtons<IButton>)?.Buttons ?? Enumerable.Empty<IButton>();
        }

        private static bool IsPressed(IButton button) => button.ButtonState == EButtonState.Down;

        private static PluginNodeTypeBuilder CreateBuilder(IPlugin plugin)
        {
            return PluginNodeTypeBuilder.Create(plugin, TYPE_ID, "X-keys Button")
                .WithDescription("A key of an X-keys device with its LEDs")
                .WithContainer(T._("Device"))
                .AddOutput(PRESSED_PORT_ID, "Pressed", EWellKnownInputType.Bool)
                .AddInput(BLUE_LED_PORT_ID, "Blue LED", EWellKnownInputType.Bool)
                .AddInput(BLUE_LED_FLASH_PORT_ID, "Blue LED Flash", EWellKnownInputType.Bool)
                .AddInput(RED_LED_PORT_ID, "Red LED", EWellKnownInputType.Bool)
                .AddInput(RED_LED_FLASH_PORT_ID, "Red LED Flash", EWellKnownInputType.Bool);
        }
    }
}
