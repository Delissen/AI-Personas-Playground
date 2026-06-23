using Arcadiuz.AI.Personas.Config;
using Arcadiuz.AI.Personas.Models;
using Microsoft.Identity.Client;
using System.Diagnostics;

namespace Arcadiuz.AI.Personas.Services
{
    /// <summary>
    /// Arcadiuz AI Personas Playground
    ///
    /// Author: Maarten Delissen
    /// Senior Microsoft 365 Consultant
    ///
    /// Responsible for authenticating users against
    /// Microsoft Entra ID using MSAL.
    ///
    /// This service:
    /// - Performs interactive user sign-in
    /// - Acquires Microsoft Graph access tokens
    /// - Creates and initializes UserSession objects
    /// - Supports token acquisition for Azure OpenAI
    ///
    /// Created as part of the Arcadiuz AI Personas Playground.
    /// </summary>
    public class AuthenticationService
    {
        private readonly AppSettings _settings;

        /// <summary>
        /// Initializes the authentication service.
        /// </summary>
        /// <param name="settings">
        /// Application configuration settings.
        /// </param>
        public AuthenticationService(AppSettings settings)
        {
            _settings = settings;
        }

        /// <summary>
        /// Microsoft Graph permissions required by the application.
        ///
        /// User.Read      : Retrieve current user profile.
        /// Sites.Read.All : Read SharePoint site content.
        /// Files.Read.All : Read persona images from SharePoint.
        /// </summary>
        private readonly string[] _scopes =
        {
            "User.Read",
            "Sites.Read.All",
            "Files.Read.All"
        };

        /// <summary>
        /// Performs interactive Microsoft Entra ID authentication.
        ///
        /// After successful authentication a UserSession
        /// object is created containing:
        ///
        /// - Access token
        /// - User account information
        /// - MSAL account reference
        /// - MSAL application reference
        ///
        /// The session can subsequently be used by:
        /// - GraphService
        /// - SharePointService
        /// - OpenAI authentication flows
        /// </summary>
        /// <returns>
        /// Authenticated user session.
        /// </returns>
        public async Task<UserSession> LoginAsync()
        {
            try
            {
                var app = PublicClientApplicationBuilder
                .Create(_settings.AzureAd.ClientId)
                .WithTenantId(_settings.AzureAd.TenantId)
                .WithDefaultRedirectUri()
                .Build();

                var result = await app
                    .AcquireTokenInteractive(_scopes)
                    .ExecuteAsync();

                return new UserSession
                {
                    AccessToken = result.AccessToken,
                    DisplayName = result.Account?.Username ?? string.Empty,
                    UserName = result.Account?.Username ?? string.Empty,
                    EmailAddress = result.Account?.Username ?? string.Empty,

                     Account = result.Account,
                    Application = app

                };
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);

                throw;
            }
        }

    }
}
