using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Controllers.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public class BankruptcyLastActionConverterTests
    {
        [TestFixture]
        public class When_asked_to_convert_Case_property_account_to_lastAction : SubcutaneousIntegrationTestBase
        {
            private BankruptcyCase _case;
            private BankruptcyCaseEvent _caseEvent;
            private ConvertBankruptcyCaseEventToBankruptcyLastAction _converter;
            private DateTime _dateTime;
            private List<BankruptcyLastAction> _results;
            private BankruptcyPropertyAccount _bankruptcyPropertyAccount;
            private User _user;

            protected override void Before_Each_Test()
            {
                base.Before_Each_Test();
                _converter = IoCUtility.GetInstance<ConvertBankruptcyCaseEventToBankruptcyLastAction>();
                _dateTime = new DateTime(2010, 2, 1);
                _user = new User
                {
                    Id = 3,
                    LoginName = "5"
                };
            }

            [Test][Retry(2)]
            public void Given_a_case()
            {
                Test.Given(_converter)
                    .When(Asked_to_convert_BankruptcyCase_property_account_to_lastAction)
                    .With(Case_with_property_account_added)
                    .Should(Map_the_values)
                    .Verify();
            }

            private void Asked_to_convert_BankruptcyCase_property_account_to_lastAction()
            {
                _results = _converter.Convert(_case, _caseEvent).ToList();
            }

            private void Case_with_property_account_added()
            {
                _case = NewTestObject.BankruptcyCase(x => x.CaseNumber = "B12345");

                var tract = NewTestObject.BankruptcyTract();
                _bankruptcyPropertyAccount = NewTestObject.BankruptcyPropertyAccount();
                tract.BankruptcyPropertyAccounts.Add(_bankruptcyPropertyAccount);
                _case.BankruptcyTracts.Add(tract);

                _caseEvent = new BankruptcyCaseEvent
                {
                    BankruptcyCase = _case,
                    CreatedBy = _user,
                    CreateDate = _dateTime,
                    Event = BankruptcyCaseEventType.PropertyAdded,
                    EventDate = _dateTime,
                    LastActionMessage = BankruptcyCaseEventType.PropertyAdded.Description
                };
            }

            private void Map_the_values()
            {
                var lastAction = _results.Single();
                lastAction.BankruptcyCaseNumber.ShouldBeEqualTo(_case.CaseNumber);
                lastAction.EnterprisePropertyAccountId.ShouldBeEqualTo(_bankruptcyPropertyAccount.EnterprisePropertyAccountId);
                lastAction.PropertyAccountHistory.CreateDate.ShouldBeEqualTo(_dateTime);
                lastAction.PropertyAccountHistory.Description.ShouldBeEqualTo(_caseEvent.LastActionMessage);
                lastAction.PropertyAccountHistory.EventDate.ShouldBeEqualTo(_dateTime);
                lastAction.PropertyAccountHistory.TypeCode.ShouldBeEqualTo(CreateDeleteBankruptcyPropertyAccountLastAction.TypeCode);
                lastAction.PropertyAccountHistory.User.ShouldBeEqualTo(_user.Key);
            }
        }

    }
}
