using System;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadListItemModel
    {
        public string Key { get; set; }
        public DateTime FileDate { get; set; }
        public string FileName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] // so that project into this object from Dataload by RavenDb does not throw Null value exception
        public int JurisdictionId { get; set; }
        public string JurisdictionKey { get; set; }
        public string JurisdictionName { get; set; }
        public string Status { get; set; }
        public string StatusDescription { get; set; }
        public decimal? TotalBaseTax { get; set; }
        public string TotalBaseTaxStr => TotalBaseTax.FormatAsDollarValue();
        public bool IsOneOff { get; set; }
    }
}