using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;

namespace ISiEscuela.App.Config
{
    public class AppConfig
    {
        public AppSection App { get; set; } = new();
        public StorageSection Storage { get; set; } = new();
        public BackendSection Backend { get; set; } = new();
        public UiSection UI { get; set; } = new();

        public static AppConfig Load()
        {
            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            var root = builder.Build();

            var cfg = new AppConfig();
            root.Bind(cfg);
            return cfg;
        }
    }

    public class AppSection { public string Nombre { get; set; } = ""; public string Version { get; set; } = ""; }
    public class StorageSection { public string SQLitePath { get; set; } = ""; }
    public class BackendSection { public string BaseUrl { get; set; } = ""; public int TimeoutSeconds { get; set; } }
    public class UiSection { public string Tema { get; set; } = "Claro"; public bool HighDpi { get; set; } = true; }

}
