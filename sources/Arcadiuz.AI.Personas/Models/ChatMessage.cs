using System;
using System.Collections.Generic;
using System.Text;

namespace Arcadiuz.AI.Personas.Models
{
    public class ChatMessage
    {
        public string Role { get; set; }

        public string Content { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
