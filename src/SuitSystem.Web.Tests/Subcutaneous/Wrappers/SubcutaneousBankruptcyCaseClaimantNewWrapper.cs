using System;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousBankruptcyCaseClaimantNewWrapper : SubcutaneousBankruptcyCaseWrapperBase
	{
		private readonly BankruptcyClaimantAngularModel _claimantModel;

		public SubcutaneousBankruptcyCaseClaimantNewWrapper(BankruptcyClaimantAngularModel claimantModel, SubcutaneousBankruptcyCaseWrapper caseWrapper)
			: base(caseWrapper)
		{
			_claimantModel = claimantModel;
		}

		public SubcutaneousBankruptcyCaseClaimantNewWrapper GetModel(Action<BankruptcyClaimantAngularModel> action)
		{
			action(_claimantModel);
			return this;
		}

		public SubcutaneousBankruptcyCaseClaimantEditWrapper Save()
        {
            _claimantModel.Id.ShouldBeEqualTo(0, "call .Update() instead of .Save() for existing");
            var alert = SubcutaneousClaimantControllerWrapper.Save(_claimantModel);
            WriteToConsole("result of saving Potential Claimant: " + alert.Text);

            var claimants = IoCUtility.GetInstance<IRepository>().GetAll<Claimant>();
            var claimant = claimants.FirstOrDefault();
			_claimantModel.Id = claimant?.Id ?? 0;
			return new SubcutaneousBankruptcyCaseClaimantEditWrapper(_claimantModel, BankruptcyCaseWrapper);
		}

		public SubcutaneousBankruptcyCaseClaimantNewWrapper SetAsFullClaimant()
		{
			_claimantModel.IsFullClaimant = true;
			_claimantModel.ClientNoticeStatus.SelectedValue = GetClientNoticeStatusTypesDropDownList.GetItem(ClientNoticeStatusType.GetDefault());
			return this;
		}
	}
	public class SubcutaneousBankruptcyCaseClaimantEditWrapper : SubcutaneousBankruptcyCaseWrapperBase
	{
		private readonly BankruptcyClaimantAngularModel _claimantModel;

		public SubcutaneousBankruptcyCaseClaimantEditWrapper(BankruptcyClaimantAngularModel claimantModel, SubcutaneousBankruptcyCaseWrapper caseWrapper)
			: base(caseWrapper)
		{
			_claimantModel = claimantModel;
		}

		public SubcutaneousBankruptcyCaseClaimantEditWrapper GetModel(Action<BankruptcyClaimantAngularModel> action)
		{
			action(_claimantModel);
			return this;
		}

		public SubcutaneousBankruptcyCaseClaimantEditWrapper Update()
        {
            var request = _claimantModel.MapToRequest<UpdateBankruptcyClaimantAngular.Request>();
            var alert = SubcutaneousClaimantControllerWrapper.Update(request);

			WriteToConsole("result of saving Claimant: " + alert.Text);
			return this;
		}
        
		public SubcutaneousBankruptcyCaseClaimantEditWrapper SetAsFullClaimant()
		{
			_claimantModel.IsFullClaimant = true;
			_claimantModel.ClientNoticeStatus.SelectedValue = GetClientNoticeStatusTypesDropDownList.GetItem(ClientNoticeStatusType.GetDefault());
			return this;
		}
	}
}