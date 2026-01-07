using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class LegalAssistantReactModel
    {
        public bool Active { get; set; }
        [TsNotNull, NotNull]
        public string Name { get; set; } = "";
        [TsNotNull, NotNull]
        public string Signature { get; set; } = "";
        [TsNotNull, NotNull]
        public ReactPhoneModel Phone { get; set; } = new ReactPhoneModel(); 
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Office { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string Key { get; set; } = "";
        [TsNotNull, NotNull]
        public string LoginName { get; set; } = "";
        [TsNotNull, NotNull]
        public string Alias { get; set; } = "";
    }
}