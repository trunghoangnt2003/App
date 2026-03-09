using ContactsApp.Controls;
using Microsoft.Maui.Handlers;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContactsApp.PlatformHandlers
{
    public partial class CustomButtonHandler : ButtonHandler
    {
        public static readonly IPropertyMapper<CustomButton, CustomButtonHandler> CustomMapper
            = new PropertyMapper<CustomButton, CustomButtonHandler>(ButtonHandler.Mapper)
            {
                [nameof(CustomButton.IsAllCaps)] = MapIsAllCaps, //wrapper
            };

        public static readonly CommandMapper<CustomButton, CustomButtonHandler> CustomCommandMapper
            = new(ButtonHandler.CommandMapper)
            {
                [nameof(CustomButton.Shake)] = MapShake, //wrapper
            };

        public CustomButtonHandler() : base(CustomMapper, CustomCommandMapper) { }

        static void MapIsAllCaps(CustomButtonHandler handler, CustomButton view)
            => MapIsAllCapsPlatform(handler, view);

        static void MapShake(CustomButtonHandler handler, CustomButton view, object? args)
            => MapShakePlatform(handler, view, args);
        static partial void MapIsAllCapsPlatform(CustomButtonHandler handler, CustomButton view);
        static partial void MapShakePlatform(CustomButtonHandler handler, CustomButton view, object? args);
    }
}
