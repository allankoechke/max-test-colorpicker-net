using Autodesk.Max;
using ManagedServices;
using CSharpUtilities;
using System.Drawing;

namespace Max.Adn.Samples
{
    public class TestColorPicker
    {
        static MaxColorPicker? _colorPicker;

        static public void OpenColorPicker()
        {
            CloseOwnedPicker();

            _colorPicker = new MaxColorPicker();
            Log($"Created MaxColorPicker instance");
            Log($"Assembly: {_colorPicker.GetType().Assembly.FullName}");

            _colorPicker.ColorChanged += HandleColorChangedEvent;
            _colorPicker.ColorConfirmed += HandleColorConfirmedEvent;
            _colorPicker.DialogCancelled += HandleDialogCancelledEvent;

            Log("Hooked events");
            Log("Calling ShowModeless()...");

            _colorPicker.ShowModeless();
        }

        static private void CloseOwnedPicker()
        {
            if (_colorPicker != null)
            {
                _colorPicker.ColorChanged -= HandleColorChangedEvent;
                _colorPicker.ColorConfirmed -= HandleColorConfirmedEvent;
                _colorPicker.DialogCancelled -= HandleDialogCancelledEvent;

                _colorPicker.Close();
                _colorPicker.Dispose();
                _colorPicker = null;
            }
        }

        static private void HandleColorChangedEvent(object sender, ValueChangedEventArgs<Color> e)
        {
            Log($"Event name: ColorChanged, \n\t-OLD: {e.OldValue.ToString()} \n\t-NEW: {e.OldValue.ToString()}");
        }

        static private void HandleColorConfirmedEvent(object sender, ValueChangedEventArgs<Color> e)
        {
            Log($"Event name: ColorConfirmed, \n\t-OLD: {e.OldValue.ToString()} \n\t-NEW: {e.OldValue.ToString()}");
            _colorPicker = null;
        }

        static private void HandleDialogCancelledEvent(object sender, EventArgs e)
        {
            Log($"Event name: DialogCancelled");
            _colorPicker = null;
        }

        static private void HandlePickerClosedEvent(object sender, EventArgs e)
        {
            Log($"Picker lifecycle event: {e.GetType().FullName}");
            _colorPicker = null;
        }

        static private void Log(string value)
        {
            // Console.WriteLine(value);
            GlobalInterface.Instance.TheListener.EditStream.Printf(value + "\n");
        }
    }
}
