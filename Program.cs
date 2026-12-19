using FleetGuard.Data;
using FleetGuard.Forms;
using FleetGuard.Services;

namespace FleetGuard;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Last line of defense: unexpected errors are logged and shown, the app does not crash
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnexpected(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex) Logger.Error(ex);
        };

        try
        {
            Database.Initialize();
            DataSeeder.SeedIfEmpty();
        }
        catch (Exception ex)
        {
            Logger.Error(ex);
            MessageBox.Show("Veritabanı başlatılamadı:\n" + ex.Message,
                "Kritik hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm());
    }

    private static void ShowUnexpected(Exception ex)
    {
        Logger.Error(ex);
        MessageBox.Show("Beklenmeyen bir hata oluştu. Ayrıntılar error.log dosyasına yazıldı.\n\n" + ex.Message,
            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}