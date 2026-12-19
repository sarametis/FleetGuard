namespace FleetGuard.Services;

public static class Logger
{
    private static readonly string LogPath = Path.Combine(AppContext.BaseDirectory, "error.log");

    public static void Error(Exception ex)
    {
        try
        {
            File.AppendAllText(LogPath,
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch
        {
            // Loglama uygulamayı asla çökertmemeli
        }
    }
}