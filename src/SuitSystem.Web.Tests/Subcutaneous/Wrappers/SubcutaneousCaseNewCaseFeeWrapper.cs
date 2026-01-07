using System;

using FluentAssert;

using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseNewCaseFeeWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly CaseFeeModel _caseFeeModel;

		public SubcutaneousCaseNewCaseFeeWrapper(CaseFeeModel caseFeeModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_caseFeeModel = caseFeeModel;
		}

		public SubcutaneousCaseEditCaseFeeWrapper Save()
        {
            _caseFeeModel.Id.ShouldBeEqualTo(0, "call .Update() instead of .Save() for existing");
            var request = _caseFeeModel.MapToRequest<CreateCaseFeeAngular.Request>();
            request.CaseFeeTypeKey = _caseFeeModel.CaseFeeType?.SelectedValue?.Key;
			var savedModel = SubcutaneousCaseFeeControllerWrapper.Save(request);
			_caseFeeModel.Id = Convert.ToInt32(savedModel.Id);
			return new SubcutaneousCaseEditCaseFeeWrapper(_caseFeeModel, CaseIdentifier);
		}

		public SubcutaneousCaseNewCaseFeeWrapper Set(Action<CaseFeeModel> action)
		{
			action(_caseFeeModel);
			return this;
		}
	}
	public class SubcutaneousCaseEditCaseFeeWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly CaseFeeModel _caseFeeModel;

		public SubcutaneousCaseEditCaseFeeWrapper(CaseFeeModel caseFeeModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_caseFeeModel = caseFeeModel;
		}

		public SubcutaneousCaseEditCaseFeeWrapper Update()
        {
            _caseFeeModel.Id.ShouldBeGreaterThan(0, "call .Save() instead of .Update() for new");
            var request = _caseFeeModel.MapToRequest<UpdateCaseFeeAngular.Request>();
            request.CaseFeeTypeKey = _caseFeeModel.CaseFeeType?.SelectedValue?.Key;
			SubcutaneousCaseFeeControllerWrapper.Update(request);
			return this;
		}

		public SubcutaneousCaseEditCaseFeeWrapper Set(Action<CaseFeeModel> action)
		{
			action(_caseFeeModel);
			return this;
		}
	}
}