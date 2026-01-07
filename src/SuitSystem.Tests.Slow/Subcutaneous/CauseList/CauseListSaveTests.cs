using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.Enterprise.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Slow.Subcutaneous.LastActions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.CauseList
{
    [TestFixture]
	public class CauseListSaveTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
    {
        private SuitCaseEditModel _caseModel;

        [Test][Retry(2)]
        public void Can_save_cause_list_that_has_cause_number_changed_update()
        {
            const int taxYear = 2009;
            var oldCauseNumber = Guid.NewGuid().ToString();

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewSuit()
                .Save()
                .GetModel(x => _caseModel = x)
                .ReturnToCase()
                .NewPlaintiff()
                .Save()
                .ReturnToCase()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Save()
	            .NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                .Update()
                .ReturnToCase()
                .NewDefendant()
				.Set(x => x.Capacity = new SemanticDropDownListModel
                {
		            SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
	            })
                .Set(x => x.ServiceType = new SemanticDropDownListModel
		        {
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPosting)
		        })
                .Save()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectCauseList()
                .Select(DocumentType.CauseList)
                .GotoGenerationDetails()
                .Generate()
                .ReturnToCase()
                .GotoCauseList()
                .SetCauseNumber(_caseModel.Id, oldCauseNumber)
                .SetFileDate(_caseModel.Id, new DateTime(2011, 6, 30))
                .SetFilingCourt(_caseModel.Id, TestObjects.AnyCourt)
                .Save()
                .SetCauseNumber(_caseModel.Id, Guid.NewGuid().ToString())
                .Save();

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.ProcessMessages(MessagePriority.GenerateDocumentInBackground);
            var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
            @case.CaseHistory.ShouldOnlyContain(
                SuitCaseEventType.CaseCreated,
                SuitCaseEventType.TractAddedToCase,
                SuitCaseEventType.TractPropertyAccountAddedToCase,
                SuitCaseEventType.CauseNumberAdded,
                SuitCaseEventType.SuitFiled,
                SuitCaseEventType.DocumentCreated,
                SuitCaseEventType.CauseNumberChanged
            );


            var historyItem = @case.CaseHistory.Last();
            historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.CauseNumberChanged);

            var expectedLastActions = @case.Tracts
                .SelectMany(x => x.TractPropertyAccounts)
				.Where(x=>!(x.EnterprisePropertyAccountId is null))
				.Select(y => new LastAction
            {
                Event = $"{SuitCaseEventType.CauseNumberChanged.Description} from {oldCauseNumber} to {@case.CauseNumber}",
                EventDate = historyItem.EventDate,
                CreateDate = historyItem.CreateDate,
                AccountNumber = y.AccountNumber,
				JurisdictionKey = y.Jurisdiction.Key,
                CauseNumber = y.GetLastActionCauseNumber(),
                JudgmentDate = y.GetLastActionJudgmentDate(),
                JudgmentFromYear = y.JudgmentFromYear(),
                JudgmentToYear = y.JudgmentToYear()
            });
            ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
        }

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Can_save_cause_list_that_has_no_updates()
        {
            const int taxYear = 2009;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewSuit()
                .Save()
                .GetModel(x => _caseModel = x)
                .ReturnToCase()
                .NewPlaintiff()
                .Save()
                .ReturnToCase()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Save()
	            .NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                .Update()
                .ReturnToCase()
                .NewDefendant()
                .Set(x => x.Capacity = new SemanticDropDownListModel
                {
			        SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
		        })
                .Set(x => x.ServiceType = new SemanticDropDownListModel
		        {
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPosting)
		        })
                .Save()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectCauseList()
                .Select(DocumentType.CauseList)
                .GotoGenerationDetails()
                .Generate()
                .ReturnToCase()
                .GotoCauseList()
                // .Save() // <-------------
                ;

            var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
            @case.CaseHistory.ShouldOnlyContain(
                SuitCaseEventType.CaseCreated,
                SuitCaseEventType.TractAddedToCase,
                SuitCaseEventType.TractPropertyAccountAddedToCase,
                SuitCaseEventType.DocumentCreated
            );
            var historyItem = @case.CaseHistory.First();
            historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.CaseCreated);
        }

        [Test][Retry(2)]
        public void Can_save_cause_list_that_has_suit_filed_update()
        {
            const int taxYear = 2009;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewSuit()
                .Save()
                .GetModel(x => _caseModel = x)
                .ReturnToCase()
                .NewPlaintiff()
                .Save()
                .ReturnToCase()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Save()
	            .NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                .Update()
                .ReturnToCase()
                .NewDefendant()
                .Set(x => x.Capacity = new SemanticDropDownListModel
                {
			        SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
		        })
                .Set(x => x.ServiceType = new SemanticDropDownListModel
		        {
			        SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPosting)
		        })
                .Save()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectCauseList()
                .Select(DocumentType.CauseList)
                .GotoGenerationDetails()
                .Generate()
                .ReturnToCase()
                .GotoCauseList()
                .SetCauseNumber(_caseModel.Id, Guid.NewGuid().ToString())
                .SetFileDate(_caseModel.Id, new DateTime(2011, 6, 30))
                .SetFilingCourt(_caseModel.Id,TestObjects.AnyCourt)
                .Save();

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.ProcessMessages(MessagePriority.GenerateDocumentInBackground);
            var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
            @case.CaseHistory.ShouldOnlyContain(
                SuitCaseEventType.CaseCreated,
                SuitCaseEventType.TractAddedToCase,
                SuitCaseEventType.TractPropertyAccountAddedToCase,
                SuitCaseEventType.SuitFiled,
                SuitCaseEventType.DocumentCreated,
                SuitCaseEventType.CauseNumberAdded
            );

            var historyItem = @case.CaseHistory.Last();

            var expectedLastActions = @case.Tracts
                .SelectMany(x => x.TractPropertyAccounts)
				.Where(x => !(x.EnterprisePropertyAccountId is null))
				.Select(y => new LastAction
            {
                Event = $"{SuitCaseEventType.SuitFiled.GetCaseEventDescription(DocumentType.None, null, @case.SuitType, @case.JudgmentType)} ({@case.GetCaseNumber()})",
                EventDate = historyItem.EventDate,
                CreateDate = historyItem.CreateDate,
                AccountNumber = y.AccountNumber,
				JurisdictionKey = y.Jurisdiction.Key,
                CauseNumber = y.GetLastActionCauseNumber(),
                JudgmentDate = y.GetLastActionJudgmentDate(),
                JudgmentFromYear = y.JudgmentFromYear(),
                JudgmentToYear = y.JudgmentToYear()
            });

            ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
        }

        [Test][Retry(2)]
        public void Can_save_cause_list_that_has_suit_removed_update()
        {
            const int taxYear = 2009;
            var oldFileDate = new DateTime(2011, 6, 30);

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                .NewSuit()
                .Save()
                .GetModel(x => _caseModel = x)
                .ReturnToCase()
                .NewPlaintiff()
                .Save()
                .ReturnToCase()
                .NewTract()
                .Save()
                .NewPropertyAccount()
                .Save()
	            .NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                .Update()
                .ReturnToCase()
                .NewDefendant()
				.Set(x => x.Capacity = new SemanticDropDownListModel
                {
		            SelectedValue = GetCapacitiesDropDownList.GetItem(Capacity.Lienholder)
	            })
                .Set(x => x.ServiceType = new SemanticDropDownListModel
		        {
					SelectedValue = GetServiceTypesDropDownList.GetItem(ServiceType.CitationByPosting)
		        })
                .Save()
                .ReturnToCase()
                .GotoGenerateDocuments()
                .SelectCauseList()
                .Select(DocumentType.CauseList)
                .GotoGenerationDetails()
                .Generate()
                .ReturnToCase()
                .GotoCauseList()
                .SetCauseNumber(_caseModel.Id, Guid.NewGuid().ToString())
                .SetFileDate(_caseModel.Id, oldFileDate)
                .SetFilingCourt(_caseModel.Id,TestObjects.AnyCourt)
                .Save()
                .SetCauseNumber(_caseModel.Id, "")
                .SetFileDate(_caseModel.Id, null)
                .Save(expectSuccess:false);

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.ProcessMessages(MessagePriority.GenerateDocumentInBackground);
            var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
            @case.CaseHistory.ShouldOnlyContain(
                SuitCaseEventType.CaseCreated,
                SuitCaseEventType.TractAddedToCase,
                SuitCaseEventType.TractPropertyAccountAddedToCase,
                SuitCaseEventType.SuitFiled,
                SuitCaseEventType.DocumentCreated,
                SuitCaseEventType.CauseNumberAdded
            );
            var historyItem = @case.CaseHistory[4];

            var expectedLastActions = @case.Tracts
                .SelectMany(x => x.TractPropertyAccounts)
				.Where(x => !(x.EnterprisePropertyAccountId is null))
				.Select(y => new LastAction
            {
                Event = $"Suit File Date ({oldFileDate.DisplayAs_9_23_1976()}) removed",
                EventDate = historyItem.EventDate,
                CreateDate = historyItem.CreateDate,
                AccountNumber = y.AccountNumber,
				JurisdictionKey = y.Jurisdiction.Key,
                CauseNumber = y.GetLastActionCauseNumber(),
                JudgmentDate = y.GetLastActionJudgmentDate(),
                JudgmentFromYear = y.JudgmentFromYear(),
                JudgmentToYear = y.JudgmentToYear()
            });
            ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
        }
    }
}