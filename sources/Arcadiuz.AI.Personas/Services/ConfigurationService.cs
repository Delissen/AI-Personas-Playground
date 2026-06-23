using Arcadiuz.AI.Personas.Config;
using Microsoft.Extensions.Configuration;
using System;
using System.Diagnostics;

namespace Arcadiuz.AI.Personas.Services
{
    /// <summary>
    /// Arcadiuz AI Personas Playground
    ///
    /// Author: Maarten Delissen
    /// Senior Microsoft 365 Consultant
    ///
    /// Central configuration service responsible for
    /// loading application settings from JSON files.
    ///
    /// Configuration sources:
    /// - appsettings.json
    /// - appsettings.Development.json
    ///
    /// The loaded settings are exposed through the
    /// static Settings property and are available
    /// throughout the application lifecycle.
    ///
    /// This service demonstrates:
    /// - Configuration management
    /// - Environment specific settings
    /// - Strongly typed configuration objects
    /// - Separation of concerns
    ///
    /// Created as part of the Arcadiuz AI Personas Playground.
    /// </summary>
    public static class ConfigurationService
    {
        /// <summary>
        /// Strongly typed application settings.
        /// Available after calling Load().
        /// </summary>
        public static AppSettings Settings { get; private set; } = new();

        /// <summary>
        /// Loads application configuration from disk
        /// and maps it to the AppSettings model.
        ///
        /// The development configuration file is optional
        /// and can be used to override local settings.
        /// </summary>
        public static void Load()
        {
            try
            {
                Debug.WriteLine(
                    "Loading application configuration...");

                IConfiguration configuration =
                    new ConfigurationBuilder()
                        .SetBasePath(
                            AppDomain.CurrentDomain.BaseDirectory)
                        .AddJsonFile(
                            "Config/appsettings.json",
                            optional: false)
                        .AddJsonFile(
                            "Config/appsettings.Development.json",
                            optional: true)
                        .Build();

                Settings =
                    configuration.Get<AppSettings>()
                    ?? new AppSettings();

                Debug.WriteLine(
                    "Configuration loaded successfully.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Error loading configuration:");

                Debug.WriteLine(ex.Message);

                Debug.WriteLine(ex.StackTrace);

                throw;
            }
        }
    }
}
