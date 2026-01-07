namespace SuitSystem.Core.Web.Models.JSON
{
    public class EntityFileModel
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public string FileName { get; set; }
        public bool HideIsPublic { get; set; }
        public bool IsPublic { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdateDate { get; set; }
        public string Url { get; set; }
        public string EntityId { get; set; }
        public string EntityType { get; set; }
    }
}