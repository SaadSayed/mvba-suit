using System;

using FluentAssert;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseNewCoPlaintiffWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly SuitCoPlaintiffModel _suitCoPlaintiffModel;

		public SubcutaneousCaseNewCoPlaintiffWrapper(SuitCoPlaintiffModel suitCoPlaintiffModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_suitCoPlaintiffModel = suitCoPlaintiffModel;
		}

		public SubcutaneousCaseNewCoPlaintiffWrapper SetCoPlaintiff(CommonCoPlaintiff commonCoPlaintiff)
		{
			_suitCoPlaintiffModel.CoPlaintiff = new DropDownListModel
			{
				SelectedValue = new KeyValue(commonCoPlaintiff.Id, commonCoPlaintiff.Name)
			};
			return this;
		}

		public SubcutaneousCaseNewCoPlaintiffWrapper GetModel(Action<SuitCoPlaintiffModel> action)
		{
			action(_suitCoPlaintiffModel);
			return this;
		}

		public SubcutaneousCaseNewCoPlaintiffWrapper Save()
		{
            _suitCoPlaintiffModel.Id.ShouldBeEqualTo(0, "call .Update() instead of .Save() for existing");
			var result = SubcutaneousSuitCoPlaintiffsControllerWrapper.Save(_suitCoPlaintiffModel);
			_suitCoPlaintiffModel.Id = result.Id.ToInt32();

			return this;
		}
	}
}