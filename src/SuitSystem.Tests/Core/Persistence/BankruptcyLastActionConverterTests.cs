using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Tests.Core.Persistence
{
	[UsedImplicitly]
	public class BankruptcyLastActionConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_deleted_BankruptcyCase_Tract_to_list_of_lastActions : IntegrationTestBase
		{
			private const string Event = "Case Deleted";
			private BankruptcyCase _case;
			private CreateDeleteBankruptcyTractsLastActions _converter;
			private DateTime _dateTime;
			private List<BankruptcyLastAction> _results;
			private BankruptcyPropertyAccount _bankruptcyPropertyAccount;
			private User _user;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<CreateDeleteBankruptcyTractsLastActions>();
				_dateTime = new DateTime(2010, 2, 1);
				_user = new User
				{
					Id = 3,
					LoginName = "5"
				};
			}

			[Test][Retry(2)]
			public void Given_a_deleted_case()
			{
				Test.Given(_converter)
					.When(Asked_to_convert_deleted_BankruptcyCaseTract_to_list_of_lastActions)
					.With(Case_with_bankruptcy)
					.Should(Map_the_values)
					.Verify();
			}

			private void Asked_to_convert_deleted_BankruptcyCaseTract_to_list_of_lastActions()
			{
				_results = _converter.Delete(_case.BankruptcyTracts, _user, _dateTime, Event).ToList();
			}

			private void Case_with_bankruptcy()
			{
				_case = NewTestObject.BankruptcyCase(x => x.CaseNumber = "B12345");

				var tract = NewTestObject.BankruptcyTract();
				_bankruptcyPropertyAccount = NewTestObject.BankruptcyPropertyAccount();
				tract.BankruptcyPropertyAccounts.Add(_bankruptcyPropertyAccount);
				_case.BankruptcyTracts.Add(tract);
			}

			private void Map_the_values()
			{
				var lastAction = _results.First();
				_results.Count.ShouldBeEqualTo(1);
				lastAction.BankruptcyCaseNumber.ShouldBeNull();
				lastAction.EnterprisePropertyAccountId.ShouldBeEqualTo(_bankruptcyPropertyAccount.EnterprisePropertyAccountId);
				lastAction.PropertyAccountHistory.CreateDate.ShouldBeEqualTo(_dateTime);
				lastAction.PropertyAccountHistory.EventDate.ShouldBeEqualTo(_dateTime);
				lastAction.PropertyAccountHistory.TypeCode.ShouldBeEqualTo(CreateDeleteBankruptcyPropertyAccountLastAction.TypeCode);
				lastAction.PropertyAccountHistory.Description.ShouldBeEqualTo(Event);
				lastAction.PropertyAccountHistory.User = _user.Key;
			}
		}


	}
}