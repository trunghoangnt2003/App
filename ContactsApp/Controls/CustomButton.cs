using System;
using System.Collections.Generic;
using System.Text;

namespace ContactsApp.Controls
{
    public class CustomButton : Button
    {
        public static readonly BindableProperty IsAllCapsProperty =
            BindableProperty.Create(
                nameof(IsAllCaps),
                typeof(bool),
                typeof(CustomButton),
                true);

        public bool IsAllCaps
        {
            get => (bool)GetValue(IsAllCapsProperty);
            set => SetValue(IsAllCapsProperty, value);
        }
        public void Shake()
            => Handler?.Invoke(nameof(Shake), null);
    }
}
