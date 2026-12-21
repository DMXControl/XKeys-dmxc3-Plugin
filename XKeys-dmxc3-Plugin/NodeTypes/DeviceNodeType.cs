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

        protected override void ApplyInput(IDevice device, string elementID, string portID)
        {
            switch (portID)
            {
                case GREEN_LED_PORT_ID:
                case GREEN_LED_FLASH_PORT_ID:
                    if (device is IDeviceWithGreenLED deviceWithGreenLED)
                        deviceWithGreenLED.SetGreenLEDState(GetLEDState(GetBoolInput(elementID, GREEN_LED_PORT_ID), GetBoolInput(elementID, GREEN_LED_FLASH_PORT_ID)));
                    break;
                case RED_LED_PORT_ID:
                case RED_LED_FLASH_PORT_ID:
                    if (device is IDeviceWithRedLED deviceWithRedLED)
                        deviceWithRedLED.SetRedLEDState(GetLEDState(GetBoolInput(elementID, RED_LED_PORT_ID), GetBoolInput(elementID, RED_LED_FLASH_PORT_ID)));
                    break;
                case FLASH_SPEED_PORT_ID:
                    // The device flashes faster with a smaller value
                    if (device is IDeviceWithFlashingLEDs deviceWithFlashingLEDs)
                        deviceWithFlashingLEDs.SetFlashFrequency((byte)(byte.MaxValue - ToByte(GetNumericInput(elementID, FLASH_SPEED_PORT_ID))));
                    break;
                case BLUE_BACKLIGHT_PORT_ID:
                case RED_BACKLIGHT_PORT_ID:
                    SetBacklight(device, elementID);
                    break;
            }
        }

        protected override void AddLegacyMappings(PluginNodeTypeBuilder builder, IDevice device)
        {
            var elementID = GetDeviceElementID(device);
            builder.AddLegacyMapping(CreateLegacyID(device, "SetGreenLED"), true, elementID, GREEN_LED_PORT_ID)
                .AddLegacyMapping(CreateLegacyID(device, "SetRedLED"), true, elementID, RED_LED_PORT_ID)
                .AddLegacyMapping(CreateLegacyID(device, "Set-LEDFlashSpeed"), true, elementID, FLASH_SPEED_PORT_ID)
                .AddLegacyMapping(CreateLegacyID(device, "Set-BackgroundLEDIntensity"), true, elementID, BLUE_BACKLIGHT_PORT_ID)
                .AddLegacyMapping(CreateLegacyID(device, "Set-BlueBackgroundLEDIntensity"), true, elementID, BLUE_BACKLIGHT_PORT_ID)
                .AddLegacyMapping(CreateLegacyID(device, "Set-RedBackgroundLEDIntensity"), true, elementID, RED_BACKLIGHT_PORT_ID);
        }

        private void SetBacklight(IDevice device, string elementID)
        {
            var blueIntensity = ToByte(GetNumericInput(elementID, BLUE_BACKLIGHT_PORT_ID));
            if (device is IDeviceWithBlueAndRedBacklightLEDs deviceWithBlueAndRedBacklight)
                deviceWithBlueAndRedBacklight.SetBacklightIntensity(blueIntensity, ToByte(GetNumericInput(elementID, RED_BACKLIGHT_PORT_ID)));
            else if (device is IDeviceWithBlueBacklightLEDs deviceWithBlueBacklight)
                deviceWithBlueBacklight.SetBacklightIntensity(blueIntensity);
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
