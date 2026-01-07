using System;

namespace SuitSystem.Core.Service
{

    [Serializable]
    public class SubjurisdictionModel
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public string ContractSortName { get; set; }
        public string SubjurisdictionCode { get; set; }
        public string DisplayName => $"{SubjurisdictionCode}: {ContractSortName}";
        public int DisplayOrderNumber { get; set; }
        public bool Active { get; set; }
        public bool IsSelectForProcessing { get; set; }
    }
}