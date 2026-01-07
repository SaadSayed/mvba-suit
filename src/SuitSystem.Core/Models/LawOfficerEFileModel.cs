namespace SuitSystem.Core.Models
{
    public class LawOfficerEFileModel : IUIModel
    {
        public LawOfficerEFileModel(string name, bool inactive, string countyName, string lawOfficerType)
        {
            Name = name;
            Inactive = inactive;
            CountyName = countyName;
            LawOfficerType = lawOfficerType;
        }

        public string Name { get; set; }
        public bool Inactive { get; set; }
        public string CountyName { get; set; }
        public string LawOfficerType { get; set; }
    }
}