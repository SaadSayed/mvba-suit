using System.Collections.Generic;

using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class CommonCoPlaintiffListItemModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public ReactUsAddressModel Address { get; set; } = new ReactUsAddressModel();
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull]
        public string ContactPersonName { get; set; } = "";
        [TsNotNull, NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public ListItem CoPlaintiffType { get; set; } = new ListItem();
        [TsNotNull, NotNull]
        public IList<string> CountyIds { get; set; } = new List<string>();
    }
}