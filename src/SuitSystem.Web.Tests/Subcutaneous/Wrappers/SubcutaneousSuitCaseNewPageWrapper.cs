using System;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
    public class SubcutaneousSuitCaseNewPageWrapper : SubcutaneousWrapperBase
    {
        private readonly SuitCaseEditModel _model;

        public SubcutaneousSuitCaseNewPageWrapper(SuitCaseEditModel caseModel)
        {
            _model = caseModel;
        }

        public SubcutaneousSuitCaseEditPageWrapper Save()
        {
            _model.Id.ShouldBeNull("call .Update() instead of .Save() for existing");
            var model = SubcutaneousCaseControllerWrapper.Save(_model);

            return new SubcutaneousSuitCaseEditPageWrapper(model, model.Id);
        }


        public SubcutaneousSuitCaseNewPageWrapper Set(Action<SuitCaseEditModel> action)
        {
            action(_model);
            return this;
        }

        public SubcutaneousSuitCaseNewPageWrapper FillMinimalFieldsWithCounty(string countyName)
        {
            SetDefendantStyling("Bob D Jones");
            _model.County.SelectedValue = _model.County.Values.First(x=>x.Value == countyName);
            SelectAnyLegalAssistant();

            return this;
        }

        public SubcutaneousSuitCaseNewPageWrapper SelectAnyLegalAssistant()
        {
            _model.LegalAssistant.SelectedValue = _model.LegalAssistant.Values[new Random().Next(_model.LegalAssistant.Values.Count)];
            return this;
        }

        public SubcutaneousSuitCaseNewPageWrapper SetDefendantStyling(string styling)
        {
            _model.DefendantStyling = styling;
            return this;
        }
    }
}