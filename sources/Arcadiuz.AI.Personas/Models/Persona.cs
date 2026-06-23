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
    /// Represents an AI persona loaded from SharePoint.
    ///
    /// Persona configuration is managed entirely through
    /// SharePoint, allowing non-technical users to create
    /// and maintain AI personas without code changes.
    ///
    /// The persona is used by the PromptBuilder to generate
    /// dynamic system prompts for Azure OpenAI.
    ///
    /// Created as part of the Arcadiuz AI Personas Playground.
    /// </summary>
    public class Persona
    {
        /// <summary>
        /// Unique SharePoint list item identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Display name of the persona.
        /// Example:
        /// Einstein
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Role or profession of the persona.
        /// Example:
        /// Physicist
        /// </summary>
        public string Role { get; set; } = string.Empty;

        /// <summary>
        /// Persona age used as contextual information
        /// for prompt generation.
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// Personality traits that influence
        /// the conversational style.
        /// </summary>
        public string Personality { get; set; } = string.Empty;

        /// <summary>
        /// Educational or conversational objective
        /// of the persona.
        /// </summary>
        public string Goal { get; set; } = string.Empty;

        /// <summary>
        /// Target audience for the persona.
        /// Example:
        /// Children
        /// Students
        /// Professionals
        /// </summary>
        public string Audience { get; set; } = string.Empty;

        /// <summary>
        /// Additional instructions that are injected
        /// into the generated system prompt.
        /// </summary>
        public string PersonalInstructions { get; set; } = string.Empty;

        /// <summary>
        /// Preferred language for the persona.
        /// Examples:
        /// nl-NL
        /// en-US
        /// en-GB
        /// de-DE
        /// </summary>
        public string Language { get; set; } = "nl-NL";

        /// <summary>
        /// Image filename stored in the SharePoint
        /// persona image library.
        /// </summary>
        public string ImageFile { get; set; } = string.Empty;

        /// <summary>
        /// Indicates whether the persona is available
        /// for use within the application.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Determines display order in persona
        /// selection screens.
        /// </summary>
        public int SortOrder { get; set; }
    }

}
