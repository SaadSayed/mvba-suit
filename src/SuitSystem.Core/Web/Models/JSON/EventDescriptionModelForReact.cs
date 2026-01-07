using JetBrains.Annotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class EventDescriptionModelForReact
    {
        [UsedImplicitly]
        public EventDescriptionModelForReact()
        {
        }

        public EventDescriptionModelForReact(string description)
        {
            Description = description;
        }

        public EventDescriptionModelForReact(string pageId, string itemId, string description)
        {
            PageId = pageId;
            ItemId = itemId;
            Description = description;
        }

        public string ItemId { get; set; }
        public string Description { get; set; }
        public string PageId { get; set; }
        public bool IsComment { get; set; }
    }
}