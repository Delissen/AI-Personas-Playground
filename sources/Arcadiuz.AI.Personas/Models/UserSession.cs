using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Arcadiuz.AI.Personas.Models
{
    /// <summary>
    /// Arcadiuz AI Personas Playground
    ///
    /// Author: Maarten Delissen
    /// Senior Microsoft 365 Consultant
    ///
    /// Represents the authenticated user session
    /// throughout the application.
    ///
    /// The session is created after successful
    /// Microsoft Entra ID authentication and enriched
    /// with Microsoft Graph profile information.
    ///
    /// This model is shared between:
    /// - AuthenticationService
    /// - GraphService
    /// - SharePointService
    /// - ChatForm
    /// - PersonaSelectionForm
    ///
    /// Created as part of the Arcadiuz AI Personas Playground.
    /// </summary>
    public class UserSession
    {
        /// <summary>
        /// Unique Microsoft Entra ID object identifier.
        /// </summary>
        public string ObjectId { get; set; } = string.Empty;

        /// <summary>
        /// User principal name (UPN).
        /// Example:
        /// maarten.delissen@arcadiuz.nl
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Full display name retrieved from Microsoft Graph.
        /// Example:
        /// Maarten Delissen
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// User first name extracted from the profile.
        /// Used for personalized AI conversations.
        /// Example:
        /// Maarten
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Primary email address.
        /// </summary>
        public string EmailAddress { get; set; } = string.Empty;

        /// <summary>
        /// Microsoft Graph access token obtained during
        /// authentication.
        /// Used by SharePointService and GraphService.
        /// </summary>
        public string AccessToken { get; set; } = string.Empty;

        /// <summary>
        /// Authenticated MSAL account.
        /// Enables silent token acquisition and
        /// account identification.
        /// </summary>
        public IAccount? Account { get; set; }

        /// <summary>
        /// MSAL public client application instance.
        /// Used for token acquisition and authentication flows.
        /// </summary>
        public IPublicClientApplication? Application { get; set; }
    }
}