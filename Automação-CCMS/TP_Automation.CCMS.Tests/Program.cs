using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using TP_Automation.CCMS.Tests.Forms;

namespace TP_Automation.CCMS.Tests
{
    public class Program
    {
        private static void Main(string[] args)
        {
            if (Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly()?.Location)).Count() > 1) return;

            Application.EnableVisualStyles();
            Application.Run(new frmConfirmaLeituraMensagens());
        }
    }
}
