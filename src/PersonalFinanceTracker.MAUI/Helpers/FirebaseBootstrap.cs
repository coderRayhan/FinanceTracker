using Microsoft.Maui.LifecycleEvents;
#if IOS
using Plugin.Firebase.Core.Platforms.iOS;
#elif ANDROID
using Microsoft.Maui.ApplicationModel;
using Plugin.Firebase.Core.Platforms.Android;
#endif

namespace PersonalFinanceTracker.MAUI.Helpers;

/// <summary>
/// Initialises the native Firebase SDKs at app start. This is the only place that knows about
/// platform lifecycle; the rest of the app talks to Firebase through Infrastructure.
/// Uses the Plugin.Firebase.Core init API (no CrossFirebaseSettings: that type only exists in the
/// all-in-one Plugin.Firebase package).
/// </summary>
public static class FirebaseBootstrap
{
    public static MauiAppBuilder RegisterFirebase(this MauiAppBuilder builder)
    {
        builder.ConfigureLifecycleEvents(events =>
        {
#if IOS
            events.AddiOS(ios => ios.WillFinishLaunching((_, _) =>
            {
                CrossFirebase.Initialize();
                return false;
            }));
#elif ANDROID
            events.AddAndroid(android => android.OnCreate((activity, _) =>
                CrossFirebase.Initialize(activity, () => Platform.CurrentActivity!)));
#endif
        });
        return builder;
    }
}