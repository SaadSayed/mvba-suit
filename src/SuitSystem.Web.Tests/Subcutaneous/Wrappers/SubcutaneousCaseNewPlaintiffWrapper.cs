using System;

using FluentAssert;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseNewPlaintiffWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly SuitCasePartyModel _partyModel;

		public SubcutaneousCaseNewPlaintiffWrapper(SuitCasePartyModel partyModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_partyModel = partyModel;
			AsNonMvbaClient();
		}

		public SubcutaneousCaseNewPlaintiffWrapper AsMvbaClient()
		{
			var subjurisdiction =TestObjects.AnySubjurisdiction;
			_partyModel.MvbaClient = new DropDownListModel
			{
				SelectedValue = new KeyValue(subjurisdiction.Id.ToString(), subjurisdiction.ContractSortName)
			};
			return this;
		}

		public SubcutaneousCaseNewPlaintiffWrapper AsNonMvbaClient()
		{
			_partyModel.MvbaClient = new DropDownListModel
			{
				SelectedValue = ClientTypesDropDownList.GetItem(ClientType.NonMvbaClient).ToKeyValue()
			};
			if (_partyModel.Name is null)
			{
				_partyModel.Name = NewTestObject.Plaintiff().Name;
			}
			return this;
		}

		public SubcutaneousCaseNewPlaintiffWrapper GetModel(Action<SuitCasePartyModel> action)
		{
			action(_partyModel);
			return this;
		}

		public SubcutaneousCaseNewPlaintiffWrapper Save()
		{
            _partyModel.Id.ShouldBeEqualTo(null, "call .Update() instead of .Save() for existing");
            SetRequiredFields();

			_partyModel.PartyType.SelectedKey = NewTestObject.Plaintiff().PartyType.Key;
			var model = SubcutaneousPlaintiffsControllerWrapper.Save(_partyModel);

			_partyModel.Id = model.Id;

			Subcutaneous.ProcessMessages();
			return this;
		}

		public SubcutaneousCaseNewPlaintiffWrapper Set(Action<SuitCasePartyModel> action)
		{
			action(_partyModel);
			return this;
		}

		public SubcutaneousCaseNewPlaintiffWrapper SetMvbaClient(Subjurisdiction subjurisdiction)
		{
			_partyModel.MvbaClient = new DropDownListModel
			{
				SelectedValue = new KeyValue(subjurisdiction.Id.ToString(), subjurisdiction.ContractSortName)
			};
			return this;
		}

		private void SetRequiredFields()
		{
			if (_partyModel.MvbaClient is null)
			{
				AsNonMvbaClient();
			}
			if (_partyModel.Name is null)
			{
				_partyModel.Name = NewTestObject.Plaintiff().Name;
			}
		}
	}
}