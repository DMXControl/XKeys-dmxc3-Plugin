using LumosLIB.Kernel.Plugin;
using LumosProtobuf.Input;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using XKeysSharp.Devices;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// The node type "X-keys LCD" with the text rows and the backlight of the display of a device. The backlight is on, until it is switched off.
    /// </summary>
    public sealed class LcdNodeType : XKeysNodeType
    {
        public const string TYPE_ID = "LCD";
        public const string TOP_ROW_PORT_ID = "TopRow";
        public const string BOTTOM_ROW_PORT_ID = "BottomRow";
        public const string BACKLIGHT_PORT_ID = "Backlight";

        public LcdNodeType(IPlugin plugin) : base(CreateBuilder(plugin))
        {
        }

        protected override IEnumerable<PluginNodeElement> CreateElements(IDevice device)
        {
            return device is IDeviceWithLCD ? new[] { CreateDeviceElement(device) } : Enumerable.Empty<PluginNodeElement>();
        }

        protected override void ApplyInput(IDevice device, string elementID, string portID)
        {
            if (device is not IDeviceWithLCD deviceWithLCD)
                return;

            // The device sets the backlight with each text
            var isBacklightOn = GetBoolInput(elementID, BACKLIGHT_PORT_ID, true);
            if (portID is TOP_ROW_PORT_ID or BACKLIGHT_PORT_ID)
                deviceWithLCD.SetLCDTopText(GetTextInput(elementID, TOP_ROW_PORT_ID), isBacklightOn);
            if (portID is BOTTOM_ROW_PORT_ID or BACKLIGHT_PORT_ID)
                deviceWithLCD.SetLCDBottomText(GetTextInput(elementID, BOTTOM_ROW_PORT_ID), isBacklightOn);
        }

        protected override void AddLegacyMappings(PluginNodeTypeBuilder builder, IDevice device)
        {
            if (device is not IDeviceWithLCD)
                return;

            var elementID = GetDeviceElementID(device);
            builder.AddLegacyMapping(CreateLegacyID(device, "Set-Row-0-LCDText"), true, elementID, TOP_ROW_PORT_ID)
                .AddLegacyMapping(CreateLegacyID(device, "Set-Row-1-LCDText"), true, elementID, BOTTOM_ROW_PORT_ID)
                .AddLegacyMapping(CreateLegacyID(device, "Set-LCDBacklight"), true, elementID, BACKLIGHT_PORT_ID);
        }

        private static PluginNodeTypeBuilder CreateBuilder(IPlugin plugin)
        {
            return PluginNodeTypeBuilder.Create(plugin, TYPE_ID, "X-keys LCD")
                .WithDescription("The display of an X-keys device")
                .AddInput(TOP_ROW_PORT_ID, "Top Row", EWellKnownInputType.String)
                .AddInput(BOTTOM_ROW_PORT_ID, "Bottom Row", EWellKnownInputType.String)
                .AddInput(BACKLIGHT_PORT_ID, "Backlight", EWellKnownInputType.Bool);
        }
    }
}
