namespace SuitSystem.Core.Service.eFileTexas
{
    public class CourtFilingComponentInfo : IEFileTexasCode
    {
        public bool AllowMultiple { get; set; }
        public bool Required { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
}