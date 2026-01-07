using JetBrains.Annotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EventDescriptionModelForAngular
    {
        [UsedImplicitly]
        public EventDescriptionModelForAngular()
        {
        }

        public EventDescriptionModelForAngular(string description)
        {
            Description = description;
        }

        public EventDescriptionModelForAngular(string url, string description)
        {
            Url = url;
            Description = description;
        }

        public string Description { get; set; }
        public string Url { get; set; }
        public bool IsComment { get; set; }
    }
}