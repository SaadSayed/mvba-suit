using System;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Service.SubstantialAccountService
{
	[UsedImplicitly]
	public class SubstantialListAccountServicePopulateTotalDueTests
	{
		[TestFixture]
		public class When_asked_to_PopulateTotalDue : SubcutaneousIntegrationTestBase
		{
			private EnterprisePropertyAccount _propertyAccount;
			private SubstantialListAccountData _substantialListAccountData;
			private SubstantialListQueryModel _queryModel;
			private PopulateTotalDueForFiltering _filter;
			private IMediator _mediator;
			private DateTime _currentDate;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_substantialListAccountData = new SubstantialListAccountData();
				_substantialListAccountData.CreateRandomData();
				_propertyAccount = SubstantialListAccountData.GetFirstPropertyAccount();
				_queryModel = new SubstantialListQueryModel();
				_filter = IoCUtility.GetInstance<PopulateTotalDueForFiltering>();
				_mediator = IoCUtility.GetInstance<IMediator>();
				_currentDate = _mediator.CurrentDate();
			}

			[Test][Retry(2)]
			public void Given_asked_to_populateTotalDue_and_CurrentCalculationMonth_is_True_and_ExcludeAccountsWithNoAttorneyFees_is_True_and_OnlyDelinquent_is_True___Should_populate_total_due_with_CurrentWorkableDelinquentTotalDue()
			{
				const bool onlyDelinquent = true;
				const bool excludeAccountsWithNoAttorneyFees = true;
				_queryModel.CurrentDate = _currentDate;

				var enterprisePropertyAccount = PopulateTotalDue(onlyDelinquent, excludeAccountsWithNoAttorneyFees).TryCastTo<EnterprisePropertyAccount>();
				enterprisePropertyAccount.TotalDue.ShouldBeEqualTo(enterprisePropertyAccount.CurrentWorkableDelinquentTotalDue);
			}

			private ICalculationsUpdatable PopulateTotalDue(bool onlyDelinquent, bool excludeAccountsWithNoAttorneyFees)
			{
				return _filter.PopulateTotalDue(_propertyAccount, _queryModel, onlyDelinquent, excludeAccountsWithNoAttorneyFees, null, _mediator.GetSubjurisdictionCache());
			}

			[Test][Retry(2)]
			public void Given_asked_to_populateTotalDue_and_CurrentCalculationMonth_is_True_and_ExcludeAccountsWithNoAttorneyFees_is_True_and_OnlyDelinquent_is_False___Should_populate_total_due_with_CurrentWorkableTotalDue()
			{
				const bool onlyDelinquent = false;
				const bool excludeAccountsWithNoAttorneyFees = true;
				_queryModel.CurrentDate = _currentDate;

				var enterprisePropertyAccount = PopulateTotalDue(onlyDelinquent, excludeAccountsWithNoAttorneyFees).TryCastTo<EnterprisePropertyAccount>();
				enterprisePropertyAccount.TotalDue.ShouldBeEqualTo(enterprisePropertyAccount.CurrentWorkableTotalDue);
			}

			[Test][Retry(2)]
			public void Given_asked_to_populateTotalDue_and_CurrentCalculationMonth_is_True_and_ExcludeAccountsWithNoAttorneyFees_is_False_and_OnlyDelinquent_is_True___Should_populate_total_due_with_CurrentDelinquentTotalDue()
			{
				const bool onlyDelinquent = true;
				const bool excludeAccountsWithNoAttorneyFees = false;
				_queryModel.CurrentDate = _currentDate;
				
				var enterprisePropertyAccount = PopulateTotalDue(onlyDelinquent, excludeAccountsWithNoAttorneyFees).TryCastTo<EnterprisePropertyAccount>();
				enterprisePropertyAccount.TotalDue.ShouldBeEqualTo(enterprisePropertyAccount.CurrentDelinquentTotalDue);
			}

			[Test][Retry(2)]
			public void Given_asked_to_populateTotalDue_and_CurrentCalculationMonth_is_True_and_ExcludeAccountsWithNoAttorneyFees_is_False_and_OnlyDelinquent_is_False___Should_populate_total_due_with_CurrentTotalDue()
			{
				const bool onlyDelinquent = false;
				const bool excludeAccountsWithNoAttorneyFees = false; 
				_queryModel.CurrentDate = _currentDate;

				var enterprisePropertyAccount = PopulateTotalDue(onlyDelinquent, excludeAccountsWithNoAttorneyFees).TryCastTo<EnterprisePropertyAccount>();
				enterprisePropertyAccount.TotalDue.ShouldBeEqualTo(enterprisePropertyAccount.CurrentTotalDue);
			}
			
			[Test][Retry(2)]
			public void Given_asked_to_populateTotalDue_and_CurrentCalculationMonth_is_False_and_ExcludeAccountsWithNoAttorneyFees_is_True_and_OnlyDelinquent_is_True___Should_populate_total_due_with_NextWorkableDelinquentTotalDue()
			{
				const bool onlyDelinquent = true;
				const bool excludeAccountsWithNoAttorneyFees = true;
				_queryModel.CurrentDate = _currentDate.AddMonths(1);

				var enterprisePropertyAccount = PopulateTotalDue(onlyDelinquent, excludeAccountsWithNoAttorneyFees).TryCastTo<EnterprisePropertyAccount>();
				enterprisePropertyAccount.TotalDue.ShouldBeEqualTo(enterprisePropertyAccount.NextWorkableDelinquentTotalDue);
			}

			[Test][Retry(2)]
			public void Given_asked_to_populateTotalDue_and_CurrentCalculationMonth_is_False_and_ExcludeAccountsWithNoAttorneyFees_is_True_and_OnlyDelinquent_is_False___Should_populate_total_due_with_NextWorkableTotalDue()
			{
				const bool onlyDelinquent = false;
				const bool excludeAccountsWithNoAttorneyFees = true;
				_queryModel.CurrentDate = _currentDate.AddMonths(1);

				var enterprisePropertyAccount = PopulateTotalDue(onlyDelinquent, excludeAccountsWithNoAttorneyFees).TryCastTo<EnterprisePropertyAccount>();
				enterprisePropertyAccount.TotalDue.ShouldBeEqualTo(enterprisePropertyAccount.NextWorkableTotalDue);
			}

			[Test][Retry(2)]
			public void Given_asked_to_populateTotalDue_and_CurrentCalculationMonth_is_False_and_ExcludeAccountsWithNoAttorneyFees_is_False_and_OnlyDelinquent_is_True___Should_populate_total_due_with_NextDelinquentTotalDue()
			{
				const bool onlyDelinquent = true;
				const bool excludeAccountsWithNoAttorneyFees = false;
				_queryModel.CurrentDate = _currentDate.AddMonths(1);

				var enterprisePropertyAccount = PopulateTotalDue(onlyDelinquent, excludeAccountsWithNoAttorneyFees).TryCastTo<EnterprisePropertyAccount>();
				enterprisePropertyAccount.TotalDue.ShouldBeEqualTo(enterprisePropertyAccount.NextDelinquentTotalDue);
			}

			[Test][Retry(2)]
			public void Given_asked_to_populateTotalDue_and_CurrentCalculationMonth_is_False_and_ExcludeAccountsWithNoAttorneyFees_is_False_and_OnlyDelinquent_is_False___Should_populate_total_due_with_NextTotalDue()
			{
				const bool onlyDelinquent = false;
				const bool excludeAccountsWithNoAttorneyFees = false;
				_queryModel.CurrentDate = _currentDate.AddMonths(1);

				var enterprisePropertyAccount = PopulateTotalDue(onlyDelinquent, excludeAccountsWithNoAttorneyFees).TryCastTo<EnterprisePropertyAccount>();
				enterprisePropertyAccount.TotalDue.ShouldBeEqualTo(enterprisePropertyAccount.NextTotalDue);
			}
		}
	}
}