using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class RulesModel
    {
        public IList<string> DependsOnProperty { get; set; }
        public bool IsRequired { get; set; }
        public bool NumbersOnly { get; set; }
        public int? MaxLength { get; set; }
        public int? MaxValue { get; set; }
        public int? MinLength { get; set; }
        public DateTime? MinDate { get; set; }
        public DateTime? MaxDate { get; set; }
        public int? MinValue { get; set; }
        public string ValidationType { get; set; }
    }
}