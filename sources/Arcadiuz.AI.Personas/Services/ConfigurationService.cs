using Arcadiuz.AI.Personas.Config;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Arcadiuz.AI.Personas.Services
{
    public static class ConfigurationService
    {
        public static AppSettings Settings { get; private set; } = new();

        public static void Load()
        {
            IConfiguration configuration =
                new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("Config/appsettings.json", optional: false)
                    .AddJsonFile("Config/appsettings.Development.json", optional: true)
                    .Build();

            Settings = configuration.Get<AppSettings>() ?? new AppSettings();
        }
    }
}
