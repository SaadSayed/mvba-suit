using System.Collections.Generic;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousCoPlaintiffNewPageWrapper
    {
        private readonly CommonCoPlaintiffModel _model = new CommonCoPlaintiffModel();

        public SubcutaneousCoPlaintiffNewPageWrapper FillAllFields(string name)
        {
            var coPlaintiffType = TestObjects.AnyCoPlaintiffType;

            _model.Name = name;
            _model.CoPlaintiffType = new ListItem
            {
                Identifier = coPlaintiffType.Id.ToString()
            };
            _model.ContactPersonName = "Person";
            _model.ContactPersonTitle = "Person Title";
            _model.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78664",
                ZipPlus = "2413"
            };
            _model.CountyIds = new List<string>(); // Anderson
            _model.IncludeInPetition = true;
            _model.IncludeInJudgment = true;
            _model.PetitionLanguage = "Petition Language";
            _model.JudgmentLanguage = "Judgment Language";
            _model.ScheduleDisplay = new KeyAndDescriptionReactModel(ScheduleDisplayType.ShowInTotal);
            return this;
        }

        public SubcutaneousCoPlaintiffEditPageWrapper Save(string expectedMessage = null)
        {
            var result = SubcutaneousCoPlaintiffsControllerWrapper.Create(_model, expectedMessage);
            var model = SubcutaneousCoPlaintiffsControllerWrapper.Get(result.Id);
            return new SubcutaneousCoPlaintiffEditPageWrapper(model);
        }
    }
}