using System;

using FluentAssert;

using JetBrains.Annotations;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseDefendantWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly DefendantAngularModel _model;

		public SubcutaneousCaseDefendantWrapper(DefendantAngularModel model, string caseIdentifier)
			: base(caseIdentifier)
		{
			_model = model;
			_model.SecretaryOfStateType = null;
			_model.BusinessIncorporationState = null;
			_model.BusinessStatus = null;
			SetRequiredFields();
		}

		public SubcutaneousCaseDefendantWrapper Dismiss()
		{
            SubcutaneousDefendantsControllerWrapper.Deactivate(_model.Id); // implicit success
			return this;
		}

		public SubcutaneousCaseDefendantWrapper GetModel(Action<DefendantAngularModel> action)
		{
			action(_model);
			return this;
		}

        [NotNull]
        public SubcutaneousCaseDefendantWrapper Save(string expectedMessage = null, bool expectSuccess = true)
        {
            _model.Id.ShouldBeEqualTo(0, "call .Update() instead of .Save() for existing");
            var savedModel = SubcutaneousDefendantsControllerWrapper.Save(_model, expectedMessage, expectSuccess);

            if (!expectSuccess)
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                return null; // intentional, will throw if used
            }
			_model.Id = savedModel.Id;
			Subcutaneous.ProcessMessages();

			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
			Repeat.Until(() => !(ravenDbRepository.Get<RavenSuitCaseDefendant>(RavenSuitCaseDefendant.GetRavenId(_model.Id)) is null));
			return this;
		}

		public SubcutaneousCaseDefendantWrapper ValidationFailOnSave()
		{
			var savedModel = SubcutaneousDefendantsControllerWrapper.Save(_model, expectSuccess:false);

			savedModel.ShouldBeNull();
			Subcutaneous.ProcessMessages();
			return this;
		}
		
		public SubcutaneousCaseDefendantWrapper Set(Action<DefendantAngularModel> action)
		{
			action(_model);
			return this;
		}

		private void SetRequiredFields()
		{
			if (string.IsNullOrEmpty(_model.Name))
			{
				_model.Name = NewTestObject.Defendant().Name;
			}
		}

		public SubcutaneousCaseDefendantWrapper UnselectAllTracts()
		{
			_model.DefendantTracts.Clear();
			return this;
		}

		public SubcutaneousCaseDefendantWrapper SaveComment(string comments)
		{
			var model = new SaveDefendantCommentAngular.Request
			{
				Comment = comments,
				DefendantId = _model.Id.ToString(),
				CaseId = _model.CaseId.ToString()
            };
			SubcutaneousDefendantsControllerWrapper.SaveComment(model);
			return this;
		}

        public SubcutaneousCaseDefendantWrapper FillMinimalFields(string name = "Bob")
        {
            _model.GivenName = name;
            _model.MiddleName = "D";
            _model.Surname = DateTime.Today.DayOfWeek.ToString();
            _model.Name = string.Join(" ", _model.GivenName, _model.MiddleName, _model.Surname);
            return this;
        }
    }
}