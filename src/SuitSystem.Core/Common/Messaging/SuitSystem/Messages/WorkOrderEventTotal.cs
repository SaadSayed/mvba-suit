using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{
    [Serializable]
    public class WorkOrderEventTotal
    {
        public int PropertyCount { get; set; }
        public int LetterCount { get; set; }
        public int EnvelopeCount { get; set; }
        public string SubjurisdictionCode { get; set; }
        public decimal TotalBaseTax { get; set; }
        public decimal TotalCalculatedTax { get; set; }
        public List<int> LetterNumbers { get; set; }
        public List<int> EnvelopeNumbers { get; set; }
        public List<string> EnterprisePropertyAccountIds { get; set; }
    }
}