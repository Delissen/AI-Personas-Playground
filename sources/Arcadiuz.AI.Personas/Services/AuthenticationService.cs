using System;
using System.Collections.Generic;
using System.Text;
using Arcadiuz.AI.Personas.Config;
using Arcadiuz.AI.Personas.Models;
using Microsoft.Identity.Client;

namespace Arcadiuz.AI.Personas.Services
{
    public class AuthenticationService
    {
        private readonly AppSettings _settings;

        public AuthenticationService(AppSettings settings)
        {
            _settings = settings;
        }

        // Microsoft Graph permissions required by the application.
        private readonly string[] _scopes =
        {
            "User.Read",
            "Sites.Read.All",
            "Files.Read.All"
        };

        /// <summary>
        /// Authenticates the user using Microsoft Entra ID
        /// and returns a UserSession containing
        /// profile information and an access token.
        /// </summary>
        public async Task<UserSession> LoginAsync()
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
                EmailAddress = result.Account?.Username ?? string.Empty

            };
        }
    }
}
