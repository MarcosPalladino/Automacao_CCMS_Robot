using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using TP_Automation.CCMS.Tests.Forms;

namespace TP_Automation.CCMS.Tests
{
    public class Program
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool FreeConsole();

        private static void Main(string[] args)
        {
            if (Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly()?.Location)).Count() > 1) return;

            FreeConsole(); // Console desaparece COMPLETAMENTE

            Application.EnableVisualStyles();
            Application.Run(new frmConfirmaLeituraMensagens());
        }
    }
}
