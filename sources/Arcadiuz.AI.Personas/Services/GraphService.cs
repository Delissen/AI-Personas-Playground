using System;
using System.Collections.Generic;
using System.Text;
using Arcadiuz.AI.Personas.Models;
using Azure.Core;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions.Authentication;

namespace Arcadiuz.AI.Personas.Services
{
    /// <summary>
    /// Arcadiuz AI Personas Playground
    ///
    /// Author: Maarten Delissen
    /// Senior Microsoft 365 Consultant
    ///
    /// Microsoft Graph service responsible for retrieving user profile
    /// information from Microsoft Entra ID and Microsoft 365.
    ///
    /// This service demonstrates:
    /// - Microsoft Graph integration
    /// - Entra ID authentication
    /// - User profile retrieval
    /// - Strong separation of concerns
    ///
    /// Created as part of the AI Personas Playground portfolio project.
    /// </summary>
    public class GraphService
    {
        private readonly UserSession _session;
        private readonly GraphServiceClient _graphClient;

        /// <summary>
        /// Creates a new GraphService instance.
        /// </summary>
        /// <param name="session">
        /// Current authenticated user session.
        /// </param>
        public GraphService(
            UserSession session)
        {
            _session = session;

            _graphClient =
                CreateGraphClient();
        }

        /// <summary>
        /// Retrieves profile information for the currently
        /// authenticated Microsoft 365 user.
        ///
        /// The returned information is mapped to the
        /// application's UserSession model.
        /// </summary>
        /// <returns>
        /// Updated UserSession containing profile information.
        /// </returns>
        public async Task<UserSession> GetCurrentUserAsync()
        {
            User? me =
                await _graphClient.Me.GetAsync();

            string displayName =
                me?.DisplayName ?? string.Empty;

            return new UserSession
            {
                AccessToken =
                    _session.AccessToken,

                ObjectId =
                    me?.Id ?? string.Empty,

                DisplayName =
                    displayName,

                FirstName =
                    GetFirstName(displayName),

                UserName =
                    me?.UserPrincipalName ?? string.Empty,

                EmailAddress =
                    me?.Mail ??
                    me?.UserPrincipalName ??
                    string.Empty
            };
        }

        /// <summary>
        /// Retrieves the raw Microsoft Graph User object.
        ///
        /// Useful for future extensions such as:
        /// - Department
        /// - Job Title
        /// - Office Location
        /// - Manager
        /// - Profile Photo
        /// </summary>
        /// <returns>
        /// Microsoft Graph User object.
        /// </returns>
        public async Task<User?> GetMeAsync()
        {
            return await _graphClient.Me.GetAsync();
        }

        #region Helpers

        /// <summary>
        /// Creates a Microsoft Graph client using
        /// the current access token.
        /// </summary>
        /// <returns>
        /// Configured GraphServiceClient.
        /// </returns>
        private GraphServiceClient CreateGraphClient()
        {
            AccessTokenCredential credential =
                new AccessTokenCredential(
                    _session.AccessToken);

            return new GraphServiceClient(
                credential);
        }

        /// <summary>
        /// Extracts the first name from a display name.
        ///
        /// Example:
        /// Maarten Delissen -> Maarten
        /// </summary>
        /// <param name="displayName">
        /// Full display name.
        /// </param>
        /// <returns>
        /// First name.
        /// </returns>
        private static string GetFirstName(
            string displayName)
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                return string.Empty;
            }

            return displayName
                .Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault()
                ?? string.Empty;
        }

        #endregion
    }

    /// <summary>
    /// Simple credential wrapper around an existing
    /// Entra ID access token.
    /// </summary>
    internal class AccessTokenCredential
        : TokenCredential
    {
        private readonly string _accessToken;

        public AccessTokenCredential(
            string accessToken)
        {
            _accessToken =
                accessToken;
        }

        public override AccessToken GetToken(
            TokenRequestContext requestContext,
            CancellationToken cancellationToken)
        {
            return new AccessToken(
                _accessToken,
                DateTimeOffset.UtcNow.AddHours(1));
        }

        public override ValueTask<AccessToken> GetTokenAsync(
            TokenRequestContext requestContext,
            CancellationToken cancellationToken)
        {
            return ValueTask.FromResult(
                new AccessToken(
                    _accessToken,
                    DateTimeOffset.UtcNow.AddHours(1)));
        }
    }
}