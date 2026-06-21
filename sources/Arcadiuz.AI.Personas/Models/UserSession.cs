using System;
using System.Collections.Generic;
using System.Text;

namespace Arcadiuz.AI.Personas.Models
{
    public class UserSession
    {
        public string ObjectId { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string EmailAddress { get; set; } = string.Empty;

        public string AccessToken { get; set; } = string.Empty;
    }
}
