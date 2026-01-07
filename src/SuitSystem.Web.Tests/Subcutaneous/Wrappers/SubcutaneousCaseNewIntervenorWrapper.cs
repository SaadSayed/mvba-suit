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
	public class SubcutaneousCaseNewIntervenorWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly SuitCasePartyModel _partyModel;

		public SubcutaneousCaseNewIntervenorWrapper(SuitCasePartyModel partyModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_partyModel = partyModel;
		}

		public SubcutaneousCaseNewIntervenorWrapper GetModel(Action<SuitCasePartyModel> action)
		{
			action(_partyModel);
			return this;
		}

		public SubcutaneousCaseEditIntervenorWrapper Save()
		{
            _partyModel.Id.ShouldBeEqualTo(null, "call .Update() instead of .Save() for existing");
            var intervenor = NewTestObject.Intervenor();
			if (_partyModel.Name is null)
			{
				_partyModel.Name = intervenor.Name;
			}
			if (!(_partyModel.PartyType is null) && _partyModel.PartyType.SelectedKey != ClientType.MvbaClient.Key)
			{
				if (_partyModel.Name is null)
				{
					_partyModel.Name = intervenor.Name;
				}
				if (_partyModel.MvbaClient?.SelectedValue?.Key is null)
				{
					_partyModel.MvbaClient = new DropDownListModel
					{
						SelectedValue = ClientTypesDropDownList.GetItem(ClientType.NonMvbaClient).ToKeyValue()
					};
				}
			}

            var model = SubcutaneousIntervenorsControllerWrapper.Save(_partyModel);
			_partyModel.Id = model.Id;
			return new SubcutaneousCaseEditIntervenorWrapper(_partyModel, CaseIdentifier);
		}

        public SubcutaneousCaseNewIntervenorWrapper Set(Action<SuitCasePartyModel> action)
		{
			action(_partyModel);
			return this;
		}

		public SubcutaneousCaseNewIntervenorWrapper SetMvbaClient(Subjurisdiction subjurisdiction)
		{
			_partyModel.MvbaClient = new DropDownListModel
			{
				SelectedValue = new KeyValue(subjurisdiction.Id.ToString(), subjurisdiction.ContractSortName)
			};
			return this;
		}
	}
}