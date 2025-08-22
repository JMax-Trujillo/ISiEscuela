using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ISiEscuela.App.Config;

namespace ISiEscuela.App.Config
{
    internal class Program
    {
        [STAThread]
        static void Main()
        {
            var cfg = AppConfig.Load();

            ApplicationConfiguration.Initialize(); // habilita DPI y fuentes modernas
            if (cfg.UI.HighDpi)
            {
                Application.SetHighDpiMode(HighDpiMode.SystemAware);
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new UI.Forms.LoginForm(cfg));
        }
    }
}
