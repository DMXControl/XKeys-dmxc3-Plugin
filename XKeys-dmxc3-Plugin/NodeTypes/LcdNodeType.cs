using LumosLIB.Kernel.Plugin;
using LumosProtobuf.Input;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using XKeysSharp.Devices;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// The node type "X-keys LCD" with the text rows and the backlight of the display of a device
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
