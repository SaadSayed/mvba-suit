using System;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_Angular
{
    public static class Common
    {
        public static void SetRequiredFields(LegalDocumentAngularModel model)
        {
            model.Name = Guid.NewGuid().ToString();
            model.DocumentType = new SemanticDropDownListModel
            {
                SelectedValue = GetDocumentTypesDropDownList.GetItem(DocumentType.Citation)
            };
            model.BaseFileName = Guid.NewGuid().ToString().Substring(0, LegalDocumentMap.BaseFileNameMaxLength);
        }
    }
}