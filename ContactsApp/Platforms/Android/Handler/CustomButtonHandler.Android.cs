using Android.Views.Animations;
using ContactsApp.Controls;

namespace ContactsApp.PlatformHandlers
{
    public partial class CustomButtonHandler
    {
        static partial void MapIsAllCapsPlatform(CustomButtonHandler handler, CustomButton view)
        {
            handler.PlatformView?.SetAllCaps(view.IsAllCaps);
        }

        static partial void MapShakePlatform(CustomButtonHandler handler, CustomButton view, object? args)
        {
            if (handler.PlatformView == null) return;

            var anim = new TranslateAnimation(0, 12, 0, 0)
            {
                Duration = 60,
                RepeatMode = RepeatMode.Reverse,
                RepeatCount = 5
            };

            handler.PlatformView.StartAnimation(anim);
        }
    }
}
