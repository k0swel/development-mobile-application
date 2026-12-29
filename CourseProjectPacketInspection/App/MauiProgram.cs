using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;
using zoft.MauiExtensions.Controls;
using CommunityToolkit.Maui;
namespace App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>().UseZoftAutoCompleteEntry()
                .UseMauiCommunityToolkit()
#if WINDOWS
                .ConfigureMauiHandlers(handlers =>
                    handlers.AddHandler<Controls.PacketTable, PacketTableHandler>())
#endif
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
