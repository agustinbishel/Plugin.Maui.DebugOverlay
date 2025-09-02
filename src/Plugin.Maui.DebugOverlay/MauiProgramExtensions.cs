using Microsoft.Maui.Graphics;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.LifecycleEvents;
using System.Diagnostics;

namespace Plugin.Maui.DebugOverlay;
public static class MauiProgramExtensions
{
        public static MauiAppBuilder UseDeveloperRibbon(this MauiAppBuilder builder, Color ribbonColor = null, bool enableInRelease = false, bool enableDiagnostics = false, string releaseRibbonLabel = "BETA")
        {
                builder.ConfigureMauiHandlers(handlers =>
                {
#if DEBUG
                        WindowHandler.Mapper.AppendToMapping("AddDeveloperOverlay", (handler, view) =>
            {
                Debug.WriteLine("Adding DeveloperOverlay");
                var overlay = new DeveloperOverlay(handler.VirtualView, ribbonColor);
                handler.VirtualView.AddOverlay(overlay);

            });
#else
                        if (enableInRelease)
                        {
                                WindowHandler.Mapper.AppendToMapping("AddDeveloperOverlay", (handler, view) =>
                                {
                                        Debug.WriteLine("Adding DeveloperOverlay in release");
                                        var overlay = new DeveloperOverlay(handler.VirtualView, ribbonColor, enableDiagnostics, releaseRibbonLabel);
                                        handler.VirtualView.AddOverlay(overlay);

                                });
                        }
#endif

                });


                return builder;
        }
}