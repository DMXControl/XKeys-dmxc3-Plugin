using LumosLIB.Tools;
using org.dmxc.lumos.Kernel.Input.v2;
using org.dmxc.lumos.Kernel.Input.v2.Nodes;
using org.dmxc.lumos.Kernel.Input.v2.PluginNodes;
using System.Collections.Concurrent;
using System.ComponentModel;
using XKeysSharp;
using XKeysSharp.Devices;

namespace XKeys_dmxc3_Plugin.NodeTypes
{
    /// <summary>
    /// A node type of the plugin, whose elements are the connected devices or their parts. For parts, e.g. keys, the user selects the device (container) first.
    /// The elements of a missing device are not offered, so its nodes show that the values are missing.
    /// The last input values are kept, so a device, which is plugged in again, shows them again.
    /// The legacy mappings contain the serial number, so they are added for each new device and its old nodes are converted then.
    /// The values are written one after another, each with the latest values of all ports, so the device always ends with the latest state.
    /// </summary>
    public abstract class XKeysNodeType : IDisposable
    {
        public const string CATEGORY = "X-keys";
        private const char ELEMENT_ID_SEPARATOR = ':';

        private readonly NodeTypeBuilder _builder;
        private readonly IPluginNodeType _type;
        private readonly object _devicesSync = new object();
        private readonly object _applySync = new object();
        private readonly ConcurrentDictionary<(string ElementID, string PortID), object?> _inputValues = new ConcurrentDictionary<(string, string), object?>();
        private readonly Dictionary<IDevice, List<Action>> _unsubscribeActions = new Dictionary<IDevice, List<Action>>();
        private readonly HashSet<string> _mappedSerialNumbers = new HashSet<string>();
        private volatile Dictionary<string, IDevice> _devices = new Dictionary<string, IDevice>();

        protected XKeysNodeType(NodeTypeBuilder builder)
        {
            _builder = builder.WithCategory(CATEGORY);
            _type = InputManager.getInstance().RegisterPluginNodeType(_builder);
            _type.InputChanged += Type_InputChanged;
        }

        public void Dispose()
        {
            _type.InputChanged -= Type_InputChanged;
            SetDevices(Array.Empty<IDevice>());
            _type.Dispose();
        }

        /// <param name="devices">The connected devices, all with a serial number</param>
        public void SetDevices(IReadOnlyCollection<IDevice> devices)
        {
            lock (_devicesSync)
            {
                var removedDevices = _devices.Values.Except(devices).ToList();
                var addedDevices = devices.Except(_devices.Values).ToList();
                _devices = devices.ToDictionary(device => device.SerialNumber!);

                removedDevices.ForEach(DetachDevice);
                addedDevices.ForEach(AttachDevice);
                SetElements(devices);
                AddLegacyMappings(addedDevices);
            }
        }

        private void SetElements(IReadOnlyCollection<IDevice> devices)
        {
            var elements = devices.SelectMany(CreateElements).ToList();

            // Before the elements, which are only offered in a known container. A device without elements could be selected, but has nothing to offer.
            if (_builder.HasContainer)
            {
                var usedContainerIDs = elements.Select(element => element.ContainerID).ToHashSet();
                _type.SetContainers(devices.Select(CreateContainer).Where(container => usedContainerIDs.Contains(container.ID)));
            }

            _type.SetElements(elements);
        }

        /// <summary>
        /// The element of a whole device. Its ID is the serial number, which does not change.
        /// </summary>
        protected static NodeElement CreateDeviceElement(IDevice device) => new NodeElement(GetDeviceElementID(device), GetDeviceName(device));

        protected static string GetDeviceElementID(IDevice device) => device.SerialNumber!;

        /// <summary>
        /// The device as container of its parts, e.g. its keys
        /// </summary>
        private static NodeElementContainer CreateContainer(IDevice device) => new NodeElementContainer(GetContainerID(device), GetDeviceName(device));

        protected static string GetContainerID(IDevice device) => device.SerialNumber!;

        /// <summary>
        /// The ID of the element of a part of a device, e.g. a key
        /// </summary>
        protected static string CreateElementID(IDevice device, uint partNumber) => $"{device.SerialNumber}{ELEMENT_ID_SEPARATOR}{partNumber}";

        /// <summary>
        /// The ID of an input source or sink of older projects
        /// </summary>
        protected static string CreateLegacyID(IDevice device, string partID) => $"XKeys-{device.SerialNumber}-{partID}";

        protected static string GetDeviceName(IDevice device) => $"{device.Name} ({device.SerialNumber})";

        protected static ELEDState GetLEDState(bool isOn, bool isFlashing) => isOn ? (isFlashing ? ELEDState.FLASH : ELEDState.ON) : ELEDState.OFF;

        /// <param name="value">0 to 1</param>
        protected static byte ToByte(double value) => (byte)Math.Round(Math.Clamp(value, 0.0, 1.0) * byte.MaxValue);

        /// <returns>No elements, if the device does not have the parts of the type</returns>
        protected abstract IEnumerable<NodeElement> CreateElements(IDevice device);

        /// <summary>
        /// Adds the mappings of the input sources and sinks of older projects, which belong to the device
        /// </summary>
        protected abstract void AddLegacyMappings(NodeTypeBuilder builder, IDevice device);

        /// <summary>
        /// Called for a new device. The output values are set here and follow the changes of the device, see <see cref="ObserveProperties"/>.
        /// </summary>
        protected virtual void OnDeviceAttached(IDevice device)
        {
        }

        /// <summary>
        /// Writes the value of the input of the element into the device. Called for each change and for the kept values of a new device.
        /// </summary>
        protected virtual void ApplyInput(IDevice device, string elementID, string portID)
        {
        }

        /// <summary>
        /// Calls the action for each changed property of the source, until the device is removed
        /// </summary>
        protected void ObserveProperties(IDevice device, INotifyPropertyChanged source, Action<string?> propertyChanged)
        {
            void Source_PropertyChanged(object? sender, PropertyChangedEventArgs args)
            {
                try
                {
                    propertyChanged(args.PropertyName);
                }
                catch (Exception ex)
                {
                    XKeysPlugin.Log.ErrorOrDebug(ex);
                }
            }

            source.PropertyChanged += Source_PropertyChanged;
            if (!_unsubscribeActions.TryGetValue(device, out var unsubscribeActions))
                _unsubscribeActions[device] = unsubscribeActions = new List<Action>();

            unsubscribeActions.Add(() => source.PropertyChanged -= Source_PropertyChanged);
        }

        protected void SetOutputValue(string elementID, string portID, object value) => _type.SetOutputValue(elementID, portID, value);

        protected bool GetBoolInput(string elementID, string portID, bool defaultValue = false)
        {
            return _inputValues.TryGetValue((elementID, portID), out var value) && LumosTools.TryConvertToBool(value, out var boolValue) ? boolValue : defaultValue;
        }

        protected double GetNumericInput(string elementID, string portID)
        {
            return _inputValues.TryGetValue((elementID, portID), out var value) && LumosTools.TryConvertToDouble(value, out var numericValue) ? numericValue : 0.0;
        }

        protected string GetTextInput(string elementID, string portID)
        {
            return _inputValues.TryGetValue((elementID, portID), out var value) ? value?.ToString() ?? string.Empty : string.Empty;
        }

        private static string GetSerialNumber(string elementID) => elementID.Split(ELEMENT_ID_SEPARATOR)[0];

        private void AddLegacyMappings(IEnumerable<IDevice> devices)
        {
            var newDevices = devices.Where(device => _mappedSerialNumbers.Add(device.SerialNumber!)).ToList();
            if (newDevices.Count == 0)
                return;

            newDevices.ForEach(device => AddLegacyMappings(_builder, device));
            _type.UpdateDescription(_builder);
        }

        private void AttachDevice(IDevice device)
        {
            OnDeviceAttached(device);
            foreach (var (elementID, portID) in _inputValues.Keys.Where(key => GetSerialNumber(key.ElementID) == device.SerialNumber))
                ApplyInputSafely(device, elementID, portID);
        }

        private void DetachDevice(IDevice device)
        {
            if (_unsubscribeActions.Remove(device, out var unsubscribeActions))
                unsubscribeActions.ForEach(unsubscribe => unsubscribe());
        }

        private void Type_InputChanged(object? sender, PluginNodeInputEventArgs args)
        {
            _inputValues[(args.ElementID, args.PortID)] = args.Value;
            if (_devices.TryGetValue(GetSerialNumber(args.ElementID), out var device))
                ApplyInputSafely(device, args.ElementID, args.PortID);
        }

        private void ApplyInputSafely(IDevice device, string elementID, string portID)
        {
            lock (_applySync)
            {
                try
                {
                    ApplyInput(device, elementID, portID);
                }
                catch (Exception ex)
                {
                    XKeysPlugin.Log.ErrorOrDebug(ex);
                }
            }
        }
    }
}
