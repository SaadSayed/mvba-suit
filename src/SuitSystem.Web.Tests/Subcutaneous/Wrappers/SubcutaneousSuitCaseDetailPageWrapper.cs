using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
    public class SubcutaneousSuitCaseDetailPageWrapper : SubcutaneousCaseWrapperBase
    {
        private int _workingSetToAddCaseTo;
        private readonly SuitCaseDetailsModel _model;
        private SubcutaneousWorkingSetListWrapper _workingSet;

        public SubcutaneousSuitCaseDetailPageWrapper(string suitCaseIdentifier)
        : base(suitCaseIdentifier)
        {
            _model = SubcutaneousCaseControllerWrapper.Details(suitCaseIdentifier);
        }

        public SubcutaneousNewAnswerWrapper AddAnswer()
        {
            var answerModel = SubcutaneousAnswersControllerWrapper.New(CaseIdentifier);
            return new SubcutaneousNewAnswerWrapper(answerModel, CaseIdentifier);
        }

        public SubcutaneousCaseDefendantWrapper NewDefendant()
        {
            CaseIdentifier.ShouldNotBeEqualTo("0", "Save the Case before adding a Defendant");
            CaseIdentifier.ShouldNotBeEqualTo("", "Save the Case before adding a Defendant");
            CaseIdentifier.ShouldNotBeNull("Save the Case before adding a Defendant");
            var defendantModel = SubcutaneousDefendantsControllerWrapper.New(CaseIdentifier);
            defendantModel.HasMailingAddress = true;
            defendantModel.MailingAddress = new AngularUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new SemanticDropDownListModel
                {
                    SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.GetFor(SystemDefaults.DefaultStateCode))
                },
                CountryType = Country.UnitedStates.Key,
                ZipCode = "78665"
            };
            return new SubcutaneousCaseDefendantWrapper(defendantModel, CaseIdentifier);
        }

        public SubcutaneousCaseNewTractWrapper NewTract()
        {
            CaseIdentifier.ShouldNotBeEqualTo("0", "Save the Case before adding a Tract");
            CaseIdentifier.ShouldNotBeEqualTo("", "Save the Case before adding a Tract");
            CaseIdentifier.ShouldNotBeNull("Save the Case before adding a Tract");
            var tractModel = SubcutaneousTractControllerWrapper.New(CaseIdentifier);
            return new SubcutaneousCaseNewTractWrapper(tractModel, CaseIdentifier);
        }

        public SubcutaneousCaseGenerateDocumentsWrapper GotoGenerateDocuments(string expectedMessage = null, bool expectSuccess = true)
        {
            var documentCategoriesModel = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(DocumentSelectionType.Case.Key);
            return new SubcutaneousCaseGenerateDocumentsWrapper(CaseIdentifier, documentCategoriesModel);
        }

        public SubcutaneousCaseGenerateDocumentsWrapper GotoGenerateDocumentsButIgnoreInformationalMessage(string expectedMessage = null, bool expectSuccess = true)
        {
            // var model = new ValidateDocumentGeneration.Request
            // {
            //     EntityId = CaseIdentifier,
            //     EntityType = DocumentSelectionType.Case.Key
            // };
            //
            // SubcutaneousDocumentSelectionControllerWrapper.ValidateSelectionTypeCategories(model, expectedMessage, expectSuccess);
            // if (!expectSuccess)
            // {
            //     return null;
            // }
            var documentCategoriesModel = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(DocumentSelectionType.Case.Key);
            return new SubcutaneousCaseGenerateDocumentsWrapper(CaseIdentifier, documentCategoriesModel);
        }

        public SubcutaneousCaseGenerateDocumentsWrapper GotoGenerateLisPendensAfterDismissal()
        {
            var documentCategoriesModel = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(DocumentSelectionType.Case.Key);
            return new SubcutaneousCaseGenerateDocumentsWrapper(CaseIdentifier, documentCategoriesModel);
        }

        public SubcutaneousSuitCaseDetailPageWrapper _AddDefendantAndReturnToCase()
        {
            NewDefendant()
                .Save()
                .ReturnToCase();
            return this;
        }

        public SubcutaneousSuitCaseFilesPageWrapper Files()
        {
            var model = SubcutaneousCaseControllerWrapper.ShowUploadFiles(CaseIdentifier);
            model.Alert.IsSuccess().ShouldBeTrue("Expected success but was " + model.Alert.Type + " -- " + model.Alert.Text);

            return new SubcutaneousSuitCaseFilesPageWrapper(model);
        }

        public SubcutaneousSuitCaseEditPageWrapper Edit()
        {
            var model = SubcutaneousCaseControllerWrapper.Edit(CaseIdentifier);
            return new SubcutaneousSuitCaseEditPageWrapper(model, CaseIdentifier);
        }

        public SubcutaneousSuitCaseDetailPageWrapper SetWorkingSetToAddCaseTo(int workingSetId)
        {
            _workingSetToAddCaseTo = workingSetId;
            return this;
        }

        public SubcutaneousSuitCaseDetailPageWrapper SwitchWorkingSet(WorkingSetListItemModel workingSetModel)
        {
            var defaultWorkingSetModel = new DefaultWorkingSetModel
            {
                DefaultWorkingSetId = workingSetModel.Id
            };
            var model = SubcutaneousWorkingSetsControllerWrapper.SetActive(defaultWorkingSetModel);
            WriteToConsole("result of saving Case: " + model.Alert.Text);
            return this;
        }

        public SubcutaneousUpdateTaxesWrapper UpdateTaxes()
        {
            var result = SubcutaneousCaseControllerWrapper.ShowTaxes(CaseIdentifier);
            var taxRecords = result.Tracts.SelectMany(x => x.PropertyAccounts).SelectMany(x => x.TaxRecords).ToList();
            return new SubcutaneousUpdateTaxesWrapper(result.CaseId, CaseIdentifier, taxRecords);
        }

        public SubcutaneousSuitCaseDetailPageWrapper _AddPlaintiffAndReturnToCase()
        {
            NewPlaintiff()
                .Save()
                .ReturnToCase();
            return this;
        }

        public SubcutaneousSuitCaseDetailPageWrapper _AddTractWithPropertyAccountAndReturnToCase()
        {
            NewTract()
                .Save()
                .NewPropertyAccount()
                .Save()
                .ReturnToCase();
            return this;
        }

        public SubcutaneousSuitCaseDetailPageWrapper RemoveBankruptcy(int bankruptcyCaseId)
        {
            var model = new RemoveBankruptcyFromCaseAngular.Request
            {
                Id = CaseIdentifier,
                BankruptcyCaseId = bankruptcyCaseId.ToString()
            };
            var result = SubcutaneousCaseControllerWrapper.RemoveBankruptcyFromCase(model);

            WriteToConsole("result of removing Bankruptcy: " + result.Text);

            return this;
        }

        public SubcutaneousSuitCaseDetailPageWrapper RemoveFromWorkingSet(int workingSetId, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var model = new CheckBoxListFormData
            {
                Id = workingSetId.ToString(),
                ItemIds = new List<string>
                {
                    CaseIdentifier
                }
            };
            SubcutaneousWorkingSetsControllerWrapper.RemoveCases(model, expectedMessage, expectSuccess, expectedStatusCode);
            return this;
        }

        public SubcutaneousCaseCaseListWrapper GotoCaseList()
        {
            return new SubcutaneousCaseCaseListWrapper(new WorkingSetCasesModel());
        }

        public SubcutaneousCauseListWrapper GotoCauseList()
        {
            var caseId = int.Parse(CaseIdentifier);
            var @case = Subcutaneous.Repository.Get<Case>(caseId);
            @case.CauseListControlNumber.ShouldNotBeNullOrEmpty();
            var courtType = @case.FilingCourtType ?? CourtType.District;
            return new SubcutaneousCauseListWrapper(new[]
            {
                new CauseListItemModel
                {
                    Id = @case.Id.ToString(),
                    CourtType = GetCourtTypesDropDownList.GetItem(courtType).ToKeyValue()
                }
            });
        }

        public SubcutaneousStatisticsReportWrapper GotoStatisticsReport()
        {
            var model = SubcutaneousStatisticsControllerWrapper.New();

            model.StatisticReportSystemTypes.First(x => x.Key == StatisticReportSystemType.Suit.Key).Selected = true;
            model.StatisticReportTypeGranularities.First(x => x.Key == StatisticReportTypeGranularity.AllReportTypes.Key).Selected = true;
            model.SuitStatus = StatisticReportTypesDropDownList.GetItem(StatisticReportType.SuitStatus).ToKeyValue(true, kv => kv.Description = StatisticReportType.SuitStatus.SystemType.Key);
            model.SuitSales = StatisticReportTypesDropDownList.GetItem(StatisticReportType.SuitSales).ToKeyValue(true, kv => kv.Description = StatisticReportType.SuitSales.SystemType.Key);
            model.SuitResales = StatisticReportTypesDropDownList.GetItem(StatisticReportType.SuitResales).ToKeyValue(true, kv => kv.Description = StatisticReportType.SuitResales.SystemType.Key);
            model.SuitLetters = StatisticReportTypesDropDownList.GetItem(StatisticReportType.SuitLetters).ToKeyValue(true, kv => kv.Description = StatisticReportType.SuitLetters.SystemType.Key);
            model.SuitDocuments = StatisticReportTypesDropDownList.GetItem(StatisticReportType.SuitDocuments).ToKeyValue(true, kv => kv.Description = StatisticReportType.SuitDocuments.SystemType.Key);
            model.BankruptcyStatus = StatisticReportTypesDropDownList.GetItem(StatisticReportType.BankruptcyStatus).ToKeyValue(true, kv => kv.Description = StatisticReportType.BankruptcyStatus.SystemType.Key);
            model.BankruptcyDocuments = StatisticReportTypesDropDownList.GetItem(StatisticReportType.BankruptcyDocuments).ToKeyValue(true, kv => kv.Description = StatisticReportType.BankruptcyDocuments.SystemType.Key);
            return new SubcutaneousStatisticsReportWrapper(model);
        }

        public SubcutaneousCaseNewCaseFeeWrapper NewCaseFee()
        {
            var caseFeeModel = SubcutaneousCaseFeeControllerWrapper.New(CaseIdentifier);
            return new SubcutaneousCaseNewCaseFeeWrapper(caseFeeModel, CaseIdentifier);
        }

        public SubcutaneousCaseNewCoPlaintiffWrapper NewCoPlaintiff()
        {
            CaseIdentifier.ShouldNotBeEqualTo("0", "Save the Case before adding a CoPlaintiff");
            CaseIdentifier.ShouldNotBeEqualTo("", "Save the Case before adding a CoPlaintiff");
            CaseIdentifier.ShouldNotBeNull("Save the Case before adding a CoPlaintiff");
            // var county = TestObjects.AnyCounty;
            // if (_caseEditModel.County.SelectedValue.Id == 0)
            // {
            //     _caseEditModel.County.SelectedValue = GetCountiesDropDownList.GetItem(county);
            // }
            // Update();
            var model = new SuitCoPlaintiffModel
            {
                CaseId = int.Parse(CaseIdentifier)
            };
            return new SubcutaneousCaseNewCoPlaintiffWrapper(model, CaseIdentifier);
        }

        public SubcutaneousCaseDefendantWrapper NewDefendantWithIncompleteMailingAddress()
        {
            CaseIdentifier.ShouldNotBeEqualTo("0", "Save the Case before adding a Defendant");
            CaseIdentifier.ShouldNotBeEqualTo("", "Save the Case before adding a Defendant");
            CaseIdentifier.ShouldNotBeNull("Save the Case before adding a Defendant");
            var defendantModel = SubcutaneousDefendantsControllerWrapper.New(CaseIdentifier);
            defendantModel.HasMailingAddress = true;
            defendantModel.MailingAddress = new AngularUsAddressModel
            {
                Country = new SemanticDropDownListModel
                {
                    SelectedValue = CountriesDropDownList.GetItem(Country.UnitedStates)
                }
            };
            return new SubcutaneousCaseDefendantWrapper(defendantModel, CaseIdentifier);
        }

        public SubcutaneousCaseDefendantWrapper NewDefendantWithoutMailingAddress()
        {
            CaseIdentifier.ShouldNotBeEqualTo("0", "Save the Case before adding a Defendant");
            CaseIdentifier.ShouldNotBeEqualTo("", "Save the Case before adding a Defendant");
            CaseIdentifier.ShouldNotBeNull("Save the Case before adding a Defendant");
            var defendantModel = SubcutaneousDefendantsControllerWrapper.New(CaseIdentifier);
            defendantModel.HasMailingAddress = false;
            return new SubcutaneousCaseDefendantWrapper(defendantModel, CaseIdentifier);
        }

        public SubcutaneousCaseNewIntervenorWrapper NewIntervenor()
        {
            CaseIdentifier.ShouldNotBeEqualTo("0", "Save the Case before adding an Intervenor");
            CaseIdentifier.ShouldNotBeEqualTo("", "Save the Case before adding an Intervenor");
            CaseIdentifier.ShouldNotBeNull("Save the Case before adding an Intervenor");
            // var county = TestObjects.AnyCounty;
            // if (_caseEditModel.County.SelectedValue.Id == 0)
            // {
            //     _caseEditModel.County.SelectedValue = GetCountiesDropDownList.GetItem(county);
            // }
            // Update();
            var model = new SuitCasePartyModel
            {
                CaseId = CaseIdentifier,
                PartyType = new SemanticRadioButtonListModel
                {
                    SelectedKey = GetSuitPartyTypesRadioButtonList.GetItem(SuitCaseEntityType.Intervenor).Key
                }
            };
            return new SubcutaneousCaseNewIntervenorWrapper(model, CaseIdentifier);
        }

        public SubcutaneousCaseNewPlaintiffWrapper NewPlaintiff()
        {
            CaseIdentifier.ShouldNotBeEqualTo("0", "Save the Case before adding a Plaintiff");
            CaseIdentifier.ShouldNotBeEqualTo("", "Save the Case before adding a Plaintiff");
            CaseIdentifier.ShouldNotBeNull("Save the Case before adding a Plaintiff");
            // var county = TestObjects.AnyCounty;
            // if (_caseEditModel.County.SelectedValue.Id == 0)
            // {
            //     _caseEditModel.County.SelectedValue = GetCountiesDropDownList.GetItem(county);
            // }
            //
            // Update();

            var model = new SuitCasePartyModel
            {
                CaseId = CaseIdentifier,
                PartyType = new SemanticRadioButtonListModel
                {
                    SelectedKey = GetSuitPartyTypesRadioButtonList.GetItem(SuitCaseEntityType.Plaintiff).Key
                }
            };
            return new SubcutaneousCaseNewPlaintiffWrapper(model, CaseIdentifier);
        }

        public SubcutaneousCaseNewPlaintiffWrapper NewPlaintiffWithoutCounty()
        {
            CaseIdentifier.ShouldNotBeEqualTo("0", "Save the Case before adding a Plaintiff");
            CaseIdentifier.ShouldNotBeEqualTo("", "Save the Case before adding a Plaintiff");
            CaseIdentifier.ShouldNotBeNull("Save the Case before adding a Plaintiff");

            var model = new SuitCasePartyModel
            {
                CaseId = CaseIdentifier,
                PartyType = new SemanticRadioButtonListModel
                {
                    SelectedKey = GetSuitPartyTypesRadioButtonList.GetItem(SuitCaseEntityType.Plaintiff).Key
                }
            };
            return new SubcutaneousCaseNewPlaintiffWrapper(model, CaseIdentifier);
        }

        public SubcutaneousSuitCaseDetailPageWrapper NewSaleWorkingSet()
        {
            _workingSet = new SubcutaneousWorkingSetListWrapper().NewSaleWorkingSet();
            return this;
        }

        public SubcutaneousSuitCaseDetailPageWrapper NewSettingWorkingSet(string name)
        {
            _workingSet = new SubcutaneousWorkingSetListWrapper().NewSettingWorkingSet(new DateTime(2012, 1, 17), name);
            return this;
        }

        public SubcutaneousSuitCaseDetailPageWrapper GetWorkingSetListItemModel(Action<WorkingSetListItemModel> action)
        {
            action(_workingSet.WorkingSetListItemModel);
            return this;
        }

        public SubcutaneousCaseHistoryWrapper GotoCaseHistory()
        {
            var model = SubcutaneousCaseHistoryControllerWrapper.Edit(CaseIdentifier);
            return new SubcutaneousCaseHistoryWrapper(model, CaseIdentifier);
        }

        public SubcutaneousCaseListWrapper Delete(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            SubcutaneousCaseControllerWrapper.Delete(CaseIdentifier, expectedMessage, expectSuccess, expectedStatusCode);
            return new SubcutaneousCaseListWrapper();
        }

        public SubcutaneousCaseEditCoPlaintiffWrapper EditCoPlaintiff(SuitCoPlaintiffModel plaintiff)
        {
            return new SubcutaneousCaseEditCoPlaintiffWrapper(plaintiff, CaseIdentifier);
        }

        public SubcutaneousCaseEditIntervenorWrapper EditIntervenor(SuitCasePartyModel intervenor)
        {
            return new SubcutaneousCaseEditIntervenorWrapper(intervenor, CaseIdentifier);
        }

        public SubcutaneousCaseEditPlaintiffWrapper EditPlaintiff(SuitCasePartyModel plaintiff)
        {
            return new SubcutaneousCaseEditPlaintiffWrapper(plaintiff, CaseIdentifier);
        }

        public SubcutaneousCaseEditTractWrapper EditTract(SuitCaseTractModel3 tractModel)
        {
            return new SubcutaneousCaseEditTractWrapper(tractModel, CaseIdentifier);
        }

        public SubcutaneousSuitCaseDetailPageWrapper AddBankruptcy(int bankruptcyCaseId)
        {
            var model = new AddBankruptciesToSuitCaseAngular.Request
            {
                Id = CaseIdentifier
            };
            model.BankruptcyCaseIds.Add(bankruptcyCaseId.ToString());
            var result = SubcutaneousCaseControllerWrapper.AddBankruptciesToCase(model);

            WriteToConsole("result of saving Case: " + result.Text);

            return this;
        }

        public SubcutaneousSuitCaseDetailPageWrapper AddToWorkingSet(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            if (_workingSetToAddCaseTo == 0)
            {
                var wsList = SubcutaneousWorkingSetsControllerWrapper.List();
                _workingSetToAddCaseTo = wsList.DefaultWorkingSetId;
            }
            var model = new WorkingSetCasesModel
            {
                WorkingSetId = _workingSetToAddCaseTo,
                CaseIds = new List<string>
                {
                    CaseIdentifier
                }
            };
            SubcutaneousWorkingSetsControllerWrapper.AddToWorkingSet(model, expectedMessage, expectSuccess, expectedStatusCode);
            Subcutaneous.ProcessMessages();

            return this;
        }

        public SubcutaneousCaseListWrapper Reactivate()
        {
            SubcutaneousCaseControllerWrapper.Reactivate(new ReactivateSuitCaseByIdAngular.Request { Id = CaseIdentifier });
            return new SubcutaneousCaseListWrapper();
        }
        public SubcutaneousSuitCaseDetailPageWrapper Do(params Action<SuitCaseDetailsModel>[] actions)
        {
            foreach (var action in actions)
            {
                action(_model);
            }

            return this;
        }

        public SubcutaneousCaseEfilingListPageWrapper EFile()
        {
            var model = SubcutaneousEFileTexasFilingEnvelopesControllerWrapper.List(_model.Id);
            return new SubcutaneousCaseEfilingListPageWrapper(model);
        }
    }
}