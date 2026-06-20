using System;
using System.Collections.Generic;
using System.Text;

namespace Arcadiuz.AI.Personas.Config
{

    ///
    /// Root application configuration loaded from appsettings.json.
    ///
    public class AppSettings
    {
        public AzureAdSettings AzureAd { get; set; } = new();

        public SharePointSettings SharePoint { get; set; } = new();

        public OpenAISettings OpenAI { get; set; } = new();
    }

    /// <summary>
    /// Azure AD application registration settings.
    /// </summary>
    public class AzureAdSettings
    {
        public string TenantId { get; set; } = string.Empty;

        public string ClientId { get; set; } = string.Empty;
    }

    /// <summary>
    /// SharePoint configuration settings.
    /// </summary>
    public class SharePointSettings
    {
        public string SiteUrl { get; set; } = string.Empty;

        public string SiteId { get; set; } = string.Empty;

        public string PersonaListName { get; set; } = string.Empty;

        public string ImageLibraryName { get; set; } = string.Empty;

        public string ChatLogListName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Azure OpenAI configuration settings.
    /// </summary>
    public class OpenAISettings
    {
        public string Endpoint { get; set; } = string.Empty;

        public string DeploymentName { get; set; } = string.Empty;

        public string ModelName { get; set; } = string.Empty;
    }

}
