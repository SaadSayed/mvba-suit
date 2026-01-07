using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

namespace SuitSystem.Tests.Core.Persistence
{
	[UsedImplicitly]
    public class SuitLastActionConverterTests
    {
        [TestFixture]
        public class When_asked_to_convert_deleted_Case_property_accounts_to_list_of_lastActions : IntegrationTestBase
        {
            private const string Event = "Case Deleted";
            private Case _case;
            private GetSuitLastActionsForCaseTractDeleteEvent _converter;
            private DateTime _dateTime;
            private List<SuitLastAction> _results;
            private TractPropertyAccount _tractPropertyAccount;
            private User _user;

            protected override void Before_Each_Test()
            {
	            base.Before_Each_Test();
                _converter = IoCUtility.GetInstance<GetSuitLastActionsForCaseTractDeleteEvent>();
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
                    .When(Asked_to_convert_deleted_Case_property_accounts_to_list_of_lastActions)
                    .With(Case_with_judgment_date)
                    .Should(Map_the_values)
                    .Verify();
            }

            private void Asked_to_convert_deleted_Case_property_accounts_to_list_of_lastActions()
            {
                _results = _converter.Get(_case.Tracts, _user, _dateTime, Event).ToList();
            }

            private void Case_with_judgment_date()
            {
                _case = NewTestObject.Case(x => x.CauseNumber = "C1234", x => x.JudgmentType = JudgmentType.Judgment, x => x.JudgmentDate = new DateTime(2011, 4, 1));

                var tract = NewTestObject.Tract();
                _tractPropertyAccount = NewTestObject.TractPropertyAccount();
                tract.TractPropertyAccounts.Add(_tractPropertyAccount);
                _case.Tracts.Add(tract);
            }

            private void Map_the_values()
            {
	             var lastAction = _results.First();
	            _results.Count.ShouldBeEqualTo(1);
				lastAction.JudgmentDate.ShouldBeNull();
	            lastAction.JudgmentFromYear.ShouldBeNull();
	            lastAction.JudgmentToYear.ShouldBeNull();
	            lastAction.CauseNumber.ShouldBeNull();
	            lastAction.EnterprisePropertyAccountId.ShouldBeEqualTo(_tractPropertyAccount.EnterprisePropertyAccountId);
	            lastAction.PropertyAccountHistory.CreateDate.ShouldBeEqualTo(_dateTime);
	            lastAction.PropertyAccountHistory.EventDate.ShouldBeEqualTo(_dateTime);
	            lastAction.PropertyAccountHistory.Description.ShouldBeEqualTo(Event);
	            lastAction.PropertyAccountHistory.TypeCode.ShouldBeEqualTo(GetSuitLastActionForTractPropertyAccountEvent.TypeCode);
				lastAction.PropertyAccountHistory.User = _user.Key;
			}
        }

        [TestFixture]
        public class When_asked_to_convert_Case_property_account_to_lastAction : IntegrationTestBase
        {
            private Case _case;
            private CaseEvent _caseEvent;
            private GetSuitCaseLastActionsForCaseEvent _converter;
            private DateTime _dateTime;
            private List<SuitLastAction> _results;
            private TractPropertyAccount _tractPropertyAccount;
            private User _user;

            protected override void Before_Each_Test()
            {
	            base.Before_Each_Test();
                _converter = IoCUtility.GetInstance<GetSuitCaseLastActionsForCaseEvent>();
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
                    .When(Asked_to_convert_Case_property_account_to_lastAction)
                    .With(Case_with_judgment_date_with_new_file_date)
                    .Should(Map_the_values)
                    .Verify();
            }

            private void Asked_to_convert_Case_property_account_to_lastAction()
            {
                _results = _converter.Get(_case, _caseEvent).ToList();
            }

            private void Case_with_judgment_date_with_new_file_date()
            {
                _case = NewTestObject.Case(x => x.CauseNumber = "C1234", x => x.JudgmentType = JudgmentType.Judgment, x => x.JudgmentDate = new DateTime(2011, 4, 1));
	            Debug.Assert(_case.JudgmentDate.HasValue, "_case.JudgmentDate.HasValue");
	            _caseEvent = new CaseEvent
                {
                    Case = _case,
                    CreatedBy = _user,
                    CreateDate = _dateTime,
                    Event = SuitCaseEventType.JudgmentTaken,
                    EventDate = _case.JudgmentDate.Value,
                    LastActionMessage = SuitCaseEventType.JudgmentTaken.Description
                };
                var tract = NewTestObject.Tract();
                _tractPropertyAccount = NewTestObject.TractPropertyAccount();
                tract.TractPropertyAccounts.Add(_tractPropertyAccount);
                _case.Tracts.Add(tract);
            }

            private void Map_the_values()
            {
	            var lastAction = _results.Single();
	            lastAction.CauseNumber = _case.GetLastActionCauseNumber();
	            lastAction.JudgmentDate = _case.GetLastActionJudgmentDate();
	            lastAction.JudgmentFromYear = _tractPropertyAccount.JudgmentFromYear();
	            lastAction.JudgmentToYear = _tractPropertyAccount.JudgmentToYear();
	            lastAction.EnterprisePropertyAccountId.ShouldBeEqualTo(_tractPropertyAccount.EnterprisePropertyAccountId);
				lastAction.PropertyAccountHistory.CreateDate = _caseEvent.CreateDate;
	            lastAction.PropertyAccountHistory.Description = _caseEvent.LastActionMessage;
	            lastAction.PropertyAccountHistory.EventDate = _case.JudgmentDate;
	            lastAction.PropertyAccountHistory.TypeCode.ShouldBeEqualTo(GetSuitLastActionForTractPropertyAccountEvent.TypeCode);
				lastAction.PropertyAccountHistory.User = _user.Key;
			}
        }

        [TestFixture]
        public class When_asked_to_convert_sale_event_to_list_of_lastActions : IntegrationTestBase
        {
            private SaleEvent _saleEvent;
            private GetSuitLastActionsForSaleEvent _converter;
            private DateTime _dateTime;
            private List<SuitLastAction> _results;
            private TractPropertyAccount _tractPropertyAccount;
	        private Tract _tract;
            private User _user;

            protected override void Before_Each_Test()
            {
	            base.Before_Each_Test();
                var mocker = new RhinoAutoMocker<GetSuitLastActionsForSaleEvent>();
                _converter = mocker.ClassUnderTest;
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
                    .When(Asked_to_convert_Sale_property_accounts_to_list_of_lastActions)
                    .With(Tract_Added_sale_event)
                    .Should(Map_the_values)
                    .Verify();
            }

            private void Asked_to_convert_Sale_property_accounts_to_list_of_lastActions()
            {
                _results = GetSuitLastActionsForSaleEvent.Get(_saleEvent).ToList();
            }

            private void Tract_Added_sale_event()
            {
                _saleEvent = new SaleEvent
                {
                    Sale = new Sale(),
                    CreatedBy = _user,
                    CreateDate = _dateTime,
                    Event = SaleEventType.TractAdded,
                    EventDate = _dateTime,
                    LastActionMessage = SaleEventType.TractAdded.Description
                };
                var @case = NewTestObject.Case(x => x.CauseNumber = "C1234", x => x.JudgmentType = JudgmentType.Judgment, x => x.JudgmentDate = new DateTime(2011, 4, 1));
                _tract = NewTestObject.Tract();
                _tractPropertyAccount = NewTestObject.TractPropertyAccount();
                _tract.TractPropertyAccounts.Add(_tractPropertyAccount);
                @case.Tracts.Add(_tract);
                _saleEvent.Tract = _tract;
            }

            private void Map_the_values()
            {
                var lastAction = _results.First();
	            _results.Count.ShouldBeEqualTo(1);
	            lastAction.CauseNumber = _tract.GetLastActionCauseNumber();
	            lastAction.JudgmentDate = _tract.GetLastActionJudgmentDate();
	            lastAction.JudgmentFromYear = _tractPropertyAccount.JudgmentFromYear();
	            lastAction.JudgmentToYear = _tractPropertyAccount.JudgmentToYear();
	            lastAction.PropertyAccountHistory.CreateDate = _saleEvent.CreateDate;
	            lastAction.PropertyAccountHistory.Description = _saleEvent.LastActionMessage;
	            lastAction.PropertyAccountHistory.EventDate = _saleEvent.EventDate;
	            lastAction.PropertyAccountHistory.TypeCode.ShouldBeEqualTo(GetSuitLastActionForTractPropertyAccountEvent.TypeCode);
				lastAction.PropertyAccountHistory.User = _user.Key;
			}
        }
    }
}