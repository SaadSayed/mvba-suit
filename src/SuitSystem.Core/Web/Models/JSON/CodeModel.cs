namespace SuitSystem.Core.Web.Models.JSON
{

    public class CodeModel
    {
        public Alert Alert { get; set; } = Alert.Success("");

        public bool Required { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public int Id { get; set; }
    }
}