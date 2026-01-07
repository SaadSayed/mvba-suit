using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class DomainEntityCommentReactModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string DomainId { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<KeyAndDescriptionReactModel> ClientContext { get; set; } = new List<KeyAndDescriptionReactModel>();
        [TsNotNull, NotNull]
        public string Text { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel CreatedBy { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string CreatedDate { get; set; } = "";
        [TsNull, CanBeNull]
        public KeyAndDescriptionReactModel DeletedBy { get; set; }
        [TsNull, CanBeNull]
        public string DeletedDate { get; set; }
        [TsNotNull, NotNull]
        public string Status { get; set; } = DomainEntityCommentStatusType.Active.Key;
        [TsNotNull, NotNull]
        public string Type { get; set; } = "";
        [TsNotNull, NotNull]
        public string Version { get; set; } = "";
        [TsNull, CanBeNull]
        public KeyAndDescriptionReactModel UpdatedBy { get; set; }
        [TsNull, CanBeNull]
        public string UpdatedDate { get; set; }
        /// <summary>
        /// this is a back reference to the comment that was replaced by this one.
        /// </summary>
        [TsNull, CanBeNull]
        public string UpdateId { get; set; }
    }
}