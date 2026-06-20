using Arcadiuz.AI.Personas.Config;
using Arcadiuz.AI.Personas.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Arcadiuz.AI.Personas.Services
{
    /// <summary>
    /// Arcadiuz AI Personas
    /// Author: Maarten Delissen
    /// Created: 19-06-2026
    ///
    /// SharePoint service responsible for:
    /// - Retrieving personas from SharePoint lists
    /// - Downloading persona images from document libraries
    /// - Communicating with Microsoft Graph
    /// - Mapping SharePoint data to domain models
    /// </summary>
    public class SharePointService
    {
        #region Fields

        private readonly AppSettings _settings;
        private readonly UserSession _session;

        private string? _siteId;
        private string? _personaListId;
        private string? _imageLibraryDriveId;

        #endregion

        #region Constructor

        public SharePointService(
            AppSettings settings,
            UserSession session)
        {
            _settings = settings;
            _session = session;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Retrieves all active personas from the configured SharePoint list
        /// using Microsoft Graph and maps them to Persona objects.
        /// </summary>
        /// <returns>
        /// A collection of personas sorted by their configured sort order.
        /// </returns>
        /// <remarks>
        /// The method:
        /// - Retrieves the SharePoint Site Id.
        /// - Retrieves the Personas List Id.
        /// - Queries Microsoft Graph for all list items.
        /// - Maps SharePoint fields to Persona objects.
        /// - Returns the personas sorted by SortOrder.
        /// </remarks>
        public async Task<List<Persona>> GetPersonasAsync()
        {
            string siteId =
                await GetSiteIdAsync();

            string listId =
                await GetPersonaListIdAsync();

            HttpClient client =
                CreateGraphClient();

            string requestUrl =
                $"https://graph.microsoft.com/v1.0/sites/{siteId}/lists/{listId}/items?expand=fields";

            string json =
                await client.GetStringAsync(requestUrl);

            List<Persona> personas =
                new List<Persona>();

            using JsonDocument document =
                JsonDocument.Parse(json);

            JsonElement items =
                document.RootElement.GetProperty("value");

            foreach (JsonElement item in items.EnumerateArray())
            {
                JsonElement fields =
                    item.GetProperty("fields");

                #region Debug SharePoint Fields
                // Debug helper:
                // Uncomment to inspect SharePoint field names returned by Graph.
                //
                // foreach (JsonProperty property in fields.EnumerateObject())
                // {
                //    Debug.WriteLine("ColumnName: " + property.Name);
                // }
                #endregion

                Persona persona =
                    new Persona
                    {
                        Id = int.Parse(item.GetProperty("id").GetString()!),
                        Name = GetStringValue(fields, "Title"),
                        Role = GetStringValue(fields, "Role"),
                        Age = GetIntValue(fields, "Age"),
                        Personality = GetStringValue(fields, "Personality"),
                        Goal = GetStringValue(fields, "Goal"),
                        Audience = GetStringValue(fields, "Audience"),
                        WelcomeMessage = GetStringValue(fields, "WelcomeMessage"),
                        PersonalInstructions = GetStringValue(fields, "PersonalInstructions"),
                        ImageFile = GetStringValue(fields, "ImageFile"),
                        Active = GetBooleanValue(fields, "Active"),
                        SortOrder = GetIntValue(fields, "Sortorder")
                    };

                personas.Add(persona);
            }

            return personas
                .OrderBy(p => p.SortOrder)
                .ToList();
        }

        /// <summary>
        /// Downloads a persona image from the SharePoint image library
        /// using the current user's Microsoft Graph access token.
        ///
        /// This method is required because SharePoint images are protected
        /// resources and cannot always be loaded directly through a public URL.
        ///
        /// The image is downloaded as a byte array and converted to a
        /// System.Drawing.Image instance that can be displayed in a PictureBox.
        /// </summary>
        /// <param name="fileName">
        /// The image file name stored in the Persona list
        /// (for example: "piet-piraat.jpg").
        /// </param>
        /// <returns>
        /// The downloaded image.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown when the image cannot be downloaded.
        /// </exception>
        /// 
        public async Task<Image> GetPersonaImageAsync(
              string fileName)
        {
            string siteId =
                await GetSiteIdAsync();

            string driveId =
                await GetImageLibraryDriveIdAsync();

            HttpClient client =
                CreateGraphClient();

            string requestUrl =
                $"https://graph.microsoft.com/v1.0/sites/{siteId}/drives/{driveId}/root:/{fileName}:/content";

            byte[] imageBytes =
                await client.GetByteArrayAsync(requestUrl);

            using MemoryStream stream =
                new MemoryStream(imageBytes);

            return Image.FromStream(stream);
        }

        #endregion

        #region Microsoft Graph Helpers

        /// <summary>
        /// Retrieves the SharePoint Site Id of the AI Personas site.
        /// The Site Id is required for subsequent Microsoft Graph calls
        /// to access lists, libraries, and other site resources.
        /// </summary>
        /// <returns>
        /// The unique SharePoint Site Id.
        /// </returns>
        private async Task<string> GetSiteIdAsync()
        {
            if (!string.IsNullOrEmpty(_siteId))
            {
                return _siteId;
            }

            HttpClient client =
                CreateGraphClient();

            string requestUrl =
                $"https://graph.microsoft.com/v1.0/sites/{_settings.SharePoint.SiteUrl}";
            Debug.WriteLine("SITEURL: " + _settings.SharePoint.SiteUrl);
            Debug.WriteLine("REQUEST: " + requestUrl);

            string json =
                await client.GetStringAsync(requestUrl);

            using JsonDocument document =
                JsonDocument.Parse(json);

            _siteId =
                document.RootElement
                .GetProperty("id")
                .GetString()!;

            return _siteId;
        }

        /// <summary>
        /// Retrieves the SharePoint List Id of the configured Personas list.
        /// The List Id is cached after the first request to avoid
        /// unnecessary Microsoft Graph calls.
        /// </summary>
        /// <returns>
        /// The unique SharePoint List Id.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown when the configured Personas list cannot be found.
        /// </exception>
        private async Task<string> GetPersonaListIdAsync()
        {
            if (!string.IsNullOrEmpty(_personaListId))
            {
                return _personaListId;
            }

            string siteId =
                await GetSiteIdAsync();

            HttpClient client =
                CreateGraphClient();

            string requestUrl =
                $"https://graph.microsoft.com/v1.0/sites/{siteId}/lists";

            string json =
                await client.GetStringAsync(requestUrl);

            using JsonDocument document =
                JsonDocument.Parse(json);

            JsonElement lists =
                document.RootElement.GetProperty("value");

            foreach (JsonElement list in lists.EnumerateArray())
            {
                string displayName =
                    list.GetProperty("displayName").GetString()!;

                if (displayName ==
                    _settings.SharePoint.PersonaListName)
                {
                    _personaListId =
                       list.GetProperty("id")
                           .GetString()!;

                    return _personaListId;
                }
            }

            throw new Exception(
                $"List '{_settings.SharePoint.PersonaListName}' not found.");
        }

        /// <summary>
        /// Retrieves the Microsoft Graph Drive Id of the configured
        /// SharePoint image library.
        ///
        /// The Drive Id is required to download persona images
        /// through Microsoft Graph.
        ///
        /// The value is cached after the first lookup.
        /// </summary>
        /// <returns>
        /// The unique Drive Id of the image library.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown when the configured image library
        /// cannot be found.
        /// </exception>
        private async Task<string> GetImageLibraryDriveIdAsync()
        {
            if (!string.IsNullOrEmpty(_imageLibraryDriveId))
            {
                return _imageLibraryDriveId;
            }

            string siteId =
                await GetSiteIdAsync();

            HttpClient client =
                CreateGraphClient();

            string requestUrl =
                $"https://graph.microsoft.com/v1.0/sites/{siteId}/drives";

            string json =
                await client.GetStringAsync(requestUrl);

            using JsonDocument document =
                JsonDocument.Parse(json);

            JsonElement drives =
                document.RootElement.GetProperty("value");

            foreach (JsonElement drive in drives.EnumerateArray())
            {
                string name =
                    drive.GetProperty("name").GetString()!;

                if (name ==
                    _settings.SharePoint.ImageLibraryName)
                {
                    _imageLibraryDriveId =
                        drive.GetProperty("id").GetString()!;

                    return _imageLibraryDriveId;
                }
            }

            throw new Exception(
                $"Document library '{_settings.SharePoint.ImageLibraryName}' not found.");
        }


        /// <summary>
        /// Creates an authenticated HttpClient for
        /// Microsoft Graph requests using the current
        /// user's access token.
        /// </summary>
        private HttpClient CreateGraphClient()
        {
            HttpClient client = new HttpClient();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    _session.AccessToken);

            return client;
        }

        #endregion

        #region JSON Parsing Helpers

        /// <summary>
        /// Safely retrieves a string property from a
        /// SharePoint fields collection.
        /// </summary>
        private string GetStringValue(
            JsonElement fields,
            string propertyName)
        {
            if (fields.TryGetProperty(propertyName, out JsonElement value))
            {
                return value.GetString() ?? string.Empty;
            }

            return string.Empty;
        }

        /// <summary>
        /// Safely retrieves a int property from a
        /// SharePoint fields collection.
        /// </summary>
        private int GetIntValue(
            JsonElement fields,
            string propertyName)
        {
            if (fields.TryGetProperty(propertyName, out JsonElement value))
                    {
                        if (value.ValueKind == JsonValueKind.Number)
                        {
                            return (int)value.GetDouble();
                }
                    }

            return 0;
        }

        /// <summary>
        /// Safely retrieves a bool property from a
        /// SharePoint fields collection.
        /// </summary>
        private bool GetBooleanValue(
            JsonElement fields,
            string propertyName)
        {
            if (fields.TryGetProperty(propertyName, out JsonElement value))
                    {
                        if (value.ValueKind == JsonValueKind.True)
                        {
                            return true;
                        }

                        if (value.ValueKind == JsonValueKind.False)
                        {
                            return false;
                        }
                    }

            return false;
        }

        #endregion

    }
}
