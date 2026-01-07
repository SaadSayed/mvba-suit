using System;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousLegalDocumentEditPageWrapper
    {
        private readonly LegalDocumentAngularModel _model;

        public SubcutaneousLegalDocumentEditPageWrapper(LegalDocumentAngularModel model)
        {
            _model = model;
        }

        public SubcutaneousLegalDocumentEditPageWrapper SetIsSuitCaseType(bool value=true)
        {
            _model.IsSuitCaseType = value;
            return this;
        }
        public SubcutaneousLegalDocumentEditPageWrapper SetIsTaxWarrantCaseType(bool value=true)
        {
            _model.IsTaxWarrantCaseType = value;
            return this;
        }
        public SubcutaneousLegalDocumentEditPageWrapper SetFilingTypesBoth()
        {
            _model.FilingTypes.Add(new KeyValue(EFileTexasFilingType.Both.Key, ""));
            return this;
        }

        public SubcutaneousLegalDocumentEditPageWrapper Do(params Action<LegalDocumentAngularModel>[] actions)
        {
            foreach (var action in actions)
            {
                action(_model);
            }

            return this;
        }

        public SubcutaneousLegalDocumentEditPageWrapper Save(string expectedMessage = null)
        {
            var result = SubcutaneousLegalDocumentsControllerWrapper.Update(_model, expectedMessage);
            var model = SubcutaneousLegalDocumentsControllerWrapper.Edit(result.Id);
            return new SubcutaneousLegalDocumentEditPageWrapper(model);
        }

        public SubcutaneousLegalDocumentsListPageWrapper ReturnToLegalDocumentList() => new SubcutaneousLegalDocumentsListPageWrapper();

        public SubcutaneousLegalDocumentEditInitialFilingPageWrapper ConfigureInitialFiling()
        {
            if (!_model.IsInitialFiling)
            {
                _model.IsInitialFiling = true;
            }
            var model = SubcutaneousLegalDocumentsControllerWrapper.ConfigureFilingCodes(_model.Id, EFileTexasFilingType.Initial);
            return new SubcutaneousLegalDocumentEditInitialFilingPageWrapper(model);
        }
    }
}