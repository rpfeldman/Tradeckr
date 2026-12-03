
using GENAP_MAUI.InnerComponents;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace GENAP_MAUI.ControlBehaviours
{
    public sealed class MoneyEntryBehaviour : Behavior<Entry>
    {
        private bool IsFormatting = false;
        private readonly CultureInfo Culture = CultureInfo.CurrentCulture;
        private readonly char DecimalSeparator = CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator[0];

        protected override void OnAttachedTo(Entry bindable)
        {
            base.OnAttachedTo(bindable);

            bindable.TextChanged += Entry_TextChanged;

            // fucking hate samsung keyboard that doesn't recognise ',' as a valid decimal separator
            if (DeviceInfo.Manufacturer.Equals("Samsung", StringComparison.OrdinalIgnoreCase) && DecimalSeparator == ',')
            {
                bindable.Keyboard = Keyboard.Telephone;
            }
        }
        protected override void OnDetachingFrom(Entry bindable)
        {
            base.OnDetachingFrom(bindable);

            bindable.TextChanged -= Entry_TextChanged;
        }

        private void Entry_TextChanged(object? sender, TextChangedEventArgs e)
        { 
            if (IsFormatting) { return; }

            var entry = (Entry)sender!;
            
            if (string.IsNullOrWhiteSpace(e.NewTextValue) || e.NewTextValue[^1] == DecimalSeparator) { return; } // cases in which formatting is not necessary

            IsFormatting = true;

            if (!decimal.TryParse(entry.Text, out decimal value))
            {
                entry.Text = entry.Text[..^1];
                IsFormatting = false;

                return;
            }

            entry.Dispatcher.Dispatch(() =>
            {
                entry.Text = value % 1 == 0 ? value.ToString("N0", Culture) : (value * 10) % 1 == 0 ? value.ToString("N1", Culture) : value.ToString("N2", Culture); 
                IsFormatting = false;
            });
        }
    }
}
