using NAudio.CoreAudioApi;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Voxora.Behaviors
{
    public static class SliderBehavior
    {
        public static readonly DependencyProperty InputVolumeChangedProperty =
            DependencyProperty.RegisterAttached(
                "InputVolumeChanged",
                typeof(int),
                typeof(SliderBehavior),
                new PropertyMetadata(-1, InputVolumeChangedCallback));

        public static int GetInputVolumeChanged(DependencyObject d)
        {
            return (int)d.GetValue(InputVolumeChangedProperty);
        }

        public static void SetInputVolumeChanged(DependencyObject d, int value)
        {
            d.SetValue(InputVolumeChangedProperty, value);
        }

        private static void InputVolumeChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Slider slider)
                return;

            slider.RemoveHandler(UIElement.PreviewMouseLeftButtonUpEvent, (MouseButtonEventHandler)InputVolumeChangedHandler);

            if (e.NewValue is int)
            {
                slider.AddHandler(UIElement.PreviewMouseLeftButtonUpEvent, (MouseButtonEventHandler)InputVolumeChangedHandler, true);
            }
        }

        private static void InputVolumeChangedHandler(object sender, MouseButtonEventArgs e)
        {
            if (sender is not Slider slider)
                return;
        }
    }
}
