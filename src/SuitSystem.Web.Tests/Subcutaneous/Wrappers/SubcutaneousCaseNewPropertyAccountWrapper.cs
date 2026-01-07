using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

using Address = SuitSystem.Core.Common.Messaging.SuitSystem.Messages.Address;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseNewPropertyAccountWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly BankruptcyPropertyAccountAngularModel _newPropertyAccountModel;

		public SubcutaneousCaseNewPropertyAccountWrapper(BankruptcyPropertyAccountAngularModel newPropertyAccountModel, string caseIdentifier)
			: base(caseIdentifier)
		{
			_newPropertyAccountModel = newPropertyAccountModel;
			SetRequiredFields();
		}

        [NotNull]
        public SubcutaneousCaseEditPropertyAccountWrapper Save(bool addToRavenDb=true, bool useRandomEnterprisePropertyAccountId=false, string expectedMessage = null, bool expectSuccess = true)
		{
            _newPropertyAccountModel.Id.ShouldBeEqualTo(null, "call .Update() instead of .Save() for exist");
			
            if (addToRavenDb)
			{
				SaveToRavenDb(useRandomEnterprisePropertyAccountId);
			}

            var savedModel = SubcutaneousTractPropertyAccountControllerWrapper.Save(_newPropertyAccountModel, expectedMessage, expectSuccess);
            if (!expectSuccess)
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                return null; // intentional, will cause exception if used
            }

            _newPropertyAccountModel.Id = savedModel.Id;
            Subcutaneous.ProcessMessages();
            return new SubcutaneousCaseEditPropertyAccountWrapper(_newPropertyAccountModel, CaseIdentifier);
        }

		private void SaveToRavenDb(bool useRandomEnterprisePropertyAccountId = false)
        {
            if (_newPropertyAccountModel.Jurisdiction.SelectedValue?.Key is null || 
                string.IsNullOrEmpty(_newPropertyAccountModel.AccountNumber))
            {
                return;
            }

            var jurisdiction = Subcutaneous.Repository.Get(new GetObjectByKey<Jurisdiction>(_newPropertyAccountModel.Jurisdiction.SelectedValue.Key));
            var saved = new EnterprisePropertyAccount
            {
                JurisdictionKey = jurisdiction.JurisdictionCode,
                AccountNumber = _newPropertyAccountModel.AccountNumber,
                TaxRollOwner = new Owner
                {
                    Name = "Bob Jones",
                    Address = new Address()
                }
            };
            SetEnterprisePropertyAccountId(saved, useRandomEnterprisePropertyAccountId);

            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
            ravenDbSaveService.Save(saved);
            _newPropertyAccountModel.EnterprisePropertyAccountId = saved.EnterprisePropertyAccountId;
        }

        public static void SetEnterprisePropertyAccountId(EnterprisePropertyAccount account, bool useRandomEnterprisePropertyAccountId)
        {
            account.EnsureHasEnterprisePropertyAccountId(useRandomEnterprisePropertyAccountId);
        }

        public SubcutaneousCaseEditPropertyAccountWrapper SaveWithActionFilter(bool setEnterpriseId = true)
		{
			SaveToRavenDb();

            var savedModel = SubcutaneousTractPropertyAccountControllerWrapper.Save(_newPropertyAccountModel);

			_newPropertyAccountModel.Id = savedModel.Id;

			if (setEnterpriseId)
			{
				var tractPropertyAccounts = IoCUtility.GetInstance<IRepository>().GetAll<TractPropertyAccount>().ToList();
			    var repository = IoCUtility.GetInstance<IRepository>();
				foreach (var tractPropertyAccount in tractPropertyAccounts.Where(x => x.Id.ToString() == _newPropertyAccountModel.Id))
				{
                    repository.Save(tractPropertyAccount);
				}
			}

			return new SubcutaneousCaseEditPropertyAccountWrapper(_newPropertyAccountModel, CaseIdentifier);
		}

		public SubcutaneousCaseNewPropertyAccountWrapper Set(Action<BankruptcyPropertyAccountAngularModel> action)
		{
			action(_newPropertyAccountModel);
			return this;
		}

		private SubcutaneousCaseNewPropertyAccountWrapper SetRequiredFields()
		{
			if (string.IsNullOrEmpty(_newPropertyAccountModel.AccountNumber))
			{
				_newPropertyAccountModel.AccountNumber = NewTestObject.TractPropertyAccount().AccountNumber;
			}
			if (_newPropertyAccountModel.Jurisdiction.SelectedValue?.Key is null || string.IsNullOrEmpty(_newPropertyAccountModel.Jurisdiction.SelectedValue.Key))
			{
				var jurisdiction =TestObjects.AnyJurisdiction;
				_newPropertyAccountModel.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false);
			}
			if (_newPropertyAccountModel.PropertyType.SelectedValue is null)
			{
				_newPropertyAccountModel.PropertyType.SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Real);
			}
			return this;
		}
	}
}