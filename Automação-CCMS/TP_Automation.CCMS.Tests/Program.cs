using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Serilog;
using TP_Automation.CCMS.Tests.Forms;

namespace TP_Automation.CCMS.Tests
{
    public class Program
    {
        private static void Main(string[] args)
        {
            if (Process.GetProcessesByName(Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly()?.Location)).Count() > 1) return;

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.File(
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LOGS", "robot-.log"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();

            try
            {
                Log.Information("Aplicacao iniciada - versao {Versao}", Application.ProductVersion);
                Application.EnableVisualStyles();
                Application.Run(new frmConfirmaLeituraMensagens());
                Log.Information("Aplicacao encerrada");
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Erro fatal na aplicacao");
                throw;
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
