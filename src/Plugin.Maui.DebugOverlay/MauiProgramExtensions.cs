using Microsoft.Maui.Handlers;
using Microsoft.Maui.LifecycleEvents;
using System.Diagnostics;

namespace Plugin.Maui.DebugOverlay;
public static class MauiProgramExtensions
{
        public static MauiAppBuilder UseDebugRibbon(this MauiAppBuilder builder, Color ribbonColor = null, bool showInRelease = false, bool enableDiagnosticsInRelease = false, string releaseLabel = "BETA")
        {
                builder.ConfigureMauiHandlers(handlers =>
                {
#if DEBUG
                        WindowHandler.Mapper.AppendToMapping("AddDebugOverlay", (handler, view) =>
            {
                Debug.WriteLine("Adding DebugOverlay");
                var overlay = new DebugOverlay(handler.VirtualView, ribbonColor);
                handler.VirtualView.AddOverlay(overlay);

            });
#else
                        if (showInRelease)
                        {
                                WindowHandler.Mapper.AppendToMapping("AddDebugOverlay", (handler, view) =>
                                {
                                        Debug.WriteLine("Adding DebugOverlay in release");
                                        var overlay = new DebugOverlay(handler.VirtualView, ribbonColor, enableDiagnosticsInRelease, releaseLabel);
                                        handler.VirtualView.AddOverlay(overlay);

                                });
                        }
#endif

                });


                return builder;
        }
}