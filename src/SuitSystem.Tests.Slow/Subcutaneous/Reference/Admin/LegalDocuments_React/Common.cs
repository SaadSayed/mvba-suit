using System;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_React
{
    public static class Common
    {
        public static void SetRequiredFields(LegalDocumentReactModel model)
        {
            model.Name = Guid.NewGuid().ToString();
            model.DocumentType = new KeyAndDescriptionReactModel(DocumentType.Citation);
            model.BaseFileName = Guid.NewGuid().ToString().Substring(0, LegalDocumentMap.BaseFileNameMaxLength);
            model.IsInitialFiling = true;
            model.IsSubsequentFiling = true;
            model.IsSuitCaseType = true;
        }
    }
}