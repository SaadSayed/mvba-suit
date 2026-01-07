using System;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class EFilingApi : NamedConstant<EFilingApi>
    {
        [DefaultKey]
        public static readonly EFilingApi EFileTexas = new EFilingApi("efiletexas", "EFileTexas", ".eft");
        public static readonly EFilingApi USLegalPro = new EFilingApi("uslegalpro", "US Legal Pro", ".ulp");

        private EFilingApi(string key, string description, string sourceSuffix)
        {
            Description = description;
            SourceSuffix = sourceSuffix;
            if (!string.Equals(key,description,StringComparison.InvariantCultureIgnoreCase))
            {
                Add(description, this);
            }
            Add(key, this);
        }

        public string Description { get; }
        public string SourceSuffix { get; }
    }
}