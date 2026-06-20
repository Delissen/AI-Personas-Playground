using System;
using System.Collections.Generic;
using System.Text;

namespace Arcadiuz.AI.Personas.Models
{
    /// <summary>
    /// Represents a chatbot persona loaded from SharePoint.
    /// </summary>
    public class Persona
    {

        /*
         * Id                   : Unique SharePoint item identifier.
         * Name                 : Display name of the persona.
         * Role                 : Role or profession of the persona.
         * Age                  : Age of the persona.
         * Personality          : Character traits.
         * Goal                 : Educational or conversational goal.
         * Audience             : Intended audience.
         * WelcomeMessage       : First message shown when chat starts.
         * PersonalInstructions : Additional instructions for the AI.
         * ImageFile            : Image file name in SharePoint.
         * Active               : Indicates whether persona is available.
         * SortOrder            : Display order in selection screens.
         */

        public int Id { get; set; }

        public string Name { get; set; }

        public string Role { get; set; }

        public int Age { get; set; }

        public string Personality { get; set; }

        public string Goal { get; set; }

        public string Audience { get; set; }

        public string WelcomeMessage { get; set; }

        public string PersonalInstructions { get; set; }

        public string ImageFile { get; set; }

        public bool Active { get; set; }

        public int SortOrder { get; set; }

        
    }


}
