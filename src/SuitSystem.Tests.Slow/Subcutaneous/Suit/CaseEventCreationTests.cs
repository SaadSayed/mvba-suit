using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Suit
{
	[UsedImplicitly]
	public class CaseEventCreationTests
	{
		[TestFixture]
		public class DocumentCreatedEvent : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void When_a_letter_is_generated_and_both_attorneys_and_defendants_are_selected_for_notification_should_get_a_Case_Event_for_each_selected_defendant_and_each_defendant_associated_with_selected_attorneys()
			{
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				DefendantAngularModel defendant1Model = null;
				DefendantAngularModel defendant2Model = null;
				AnswerModel answerModel = null;
				var county =TestObjects.AnyCounty;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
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
					.Save()
					.GetModel(m => defendant1Model = m)
					.ReturnToCase()
					.AddAnswer()
					.Set(x => x.AnswerDefendants.Add(new KeyValue(defendant1Model.Id, defendant1Model.Name, true)))
					.Set(x => x.AnswerType = new SemanticDropDownListModel
					{
						SelectedValue = GetAnswerTypesDropDownList.GetItem(AnswerType.AdLitem)
                    })
					.Set(x => x.Attorney.Name = "Bob")
					.Set(x => x.Attorney.BarNumber = "Bob123")
					.Save()
					.GetModel(m => answerModel = m)
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.GetModel(m => defendant2Model = m)
					.ReturnToCase()
					.Edit()
					.Set(x => x.CauseNumber = "123-causeNo")
                    .ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNoticeOfTrial()
					.Select(DocumentType.SuitNoticeOfTrialCourtCostsNoAmountsLetter)
					.GotoGenerationDetails()
					.Set(x => x.Defendants.Add(new SelectedValueWithIdAndSelected
					{
						Id = defendant2Model.Id,
						Selected = true
					}))
					.Set(x => x.Attorneys.Add(new SelectedValueWithKeyAndSelected
					{
						Key = answerModel.GetAttorneyKey(),
						Selected = true
					}))
					.Set(x => x.TaxCalculationMonth= new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			    Web.Tests.Subcutaneous.Wrappers.Subcutaneous.ProcessMessages(MessagePriority.GenerateDocumentInBackground);

                var @case = Repository.GetAll<Case>().First();
				var documentCreatedCaseEvents = @case.CaseHistory.Where(x => x.Event == SuitCaseEventType.DocumentCreated).ToList();
				documentCreatedCaseEvents.Count.ShouldBeEqualTo(2);
				documentCreatedCaseEvents.Count(x => x.ReferenceId == defendant1Model.Id).ShouldBeEqualTo(1);
				documentCreatedCaseEvents.Count(x => x.ReferenceId == defendant2Model.Id).ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void When_a_letter_is_generated_and_multiple_defendants_are_selected_for_notification_should_get_a_Case_Event_for_each_selected_defendant()
			{
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				DefendantAngularModel defendant1Model = null;
				DefendantAngularModel defendant2Model = null;
				var county =TestObjects.AnyCounty;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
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
                    .FillMinimalFields()
                    .Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
                    {
                        SelectedValue = CountriesDropDownList.GetItem(Country.UnitedStates)
                    })
                    .Set(x => x.MailingAddress.Street = "700 Jeffrey Way")
                    .Set(x => x.MailingAddress.City = "Round Rock")
                    .Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
                        SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                    })
                    .Set(x => x.MailingAddress.ZipCode = "78665")
                    .Save()
					.GetModel(m => defendant1Model = m)
					.ReturnToCase()
					.NewDefendant()
                    .FillMinimalFields("Mary")
                    .Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
                    {
                        SelectedValue = CountriesDropDownList.GetItem(Country.UnitedStates)
                    })
                    .Set(x => x.MailingAddress.Street = "700 Jeffrey Way")
                    .Set(x => x.MailingAddress.City = "Round Rock")
                    .Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
                        SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                    })
                    .Set(x => x.MailingAddress.ZipCode = "78665")
                    .Save()
					.GetModel(m => defendant2Model = m)
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNoticeOfTrial()
					.Select(DocumentType.SuitNoticeOfTrialCourtCostsNoAmountsLetter)
					.GotoGenerationDetails()
					.Set(x => x.Defendants.Add(new SelectedValueWithIdAndSelected
					{
						Id = defendant1Model.Id,
						Selected = true
					}))
					.Set(x => x.Defendants.Add(new SelectedValueWithIdAndSelected
					{
						Id = defendant2Model.Id,
						Selected = true
					}))
					.Set(x => x.TaxCalculationMonth= new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			    Web.Tests.Subcutaneous.Wrappers.Subcutaneous.ProcessMessages(MessagePriority.GenerateDocumentInBackground);

                var @case = Repository.GetAll<Case>().First();
				@case.CaseHistory.Count(x => x.Event == SuitCaseEventType.DocumentCreated).ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void When_a_letter_is_generated_and_one_attorney_is_selected_for_notification_should_get_a_Case_Event_for_the_defendants_associated_with_the_attorney()
			{
				const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				DefendantAngularModel defendantModel = null;
				AnswerModel answerModel = null;
				var county =TestObjects.AnyCounty;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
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
                    .Save()
					.GetModel(m => defendantModel = m)
					.ReturnToCase()
					.AddAnswer()
					.Set(x => x.AnswerDefendants.Add(new KeyValue(defendantModel.Id, defendantModel.Name, true)))
					.Set(x => x.AnswerType = new SemanticDropDownListModel
					{
						SelectedValue = GetAnswerTypesDropDownList.GetItem(AnswerType.AdLitem)
                    })
					.Set(x => x.Attorney.Name = "Bob")
					.Set(x => x.Attorney.BarNumber = "Bob123")
					.Save()
					.GetModel(m => answerModel = m)
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNoticeOfTrial()
					.Select(DocumentType.SuitNoticeOfTrialCourtCostsNoAmountsLetter)
					.GotoGenerationDetails()
					.Set(x => x.Attorneys.Add(new SelectedValueWithKeyAndSelected
					{
						Key = answerModel.GetAttorneyKey(),
						Selected = true
					}))
					.Set(x => x.TaxCalculationMonth= new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();

			    Web.Tests.Subcutaneous.Wrappers.Subcutaneous.ProcessMessages(MessagePriority.GenerateDocumentInBackground);

                var @case = Repository.GetAll<Case>().First();
				@case.CaseHistory.Count(x => x.Event == SuitCaseEventType.DocumentCreated).ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void When_a_letter_is_generated_and_one_defendant_is_selected_for_notification_should_get_a_Case_Event_for_the_selected_defendant()
			{
                const int taxCalculationMonth = 5;
				const int taxCalculationYear = 2011;
				const int taxYear = 2009;
				DefendantAngularModel defendantModel = null;
				var county =TestObjects.AnyCounty;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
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
                    .Set(x => x.MailingAddress.Country = new SemanticDropDownListModel
                    {
                        SelectedValue = CountriesDropDownList.GetItem(Country.UnitedStates)
                    })
                    .Set(x => x.MailingAddress.Street = "700 Jeffrey Way")
                    .Set(x => x.MailingAddress.City = "Round Rock")
                    .Set(x => x.MailingAddress.State = new SemanticDropDownListModel
                    {
                        SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                    })
                    .Set(x => x.MailingAddress.ZipCode = "78665")
                    .Save()
					.GetModel(m => defendantModel = m)
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectNoticeOfTrial()
					.Select(DocumentType.SuitNoticeOfTrialCourtCostsNoAmountsLetter)
					.GotoGenerationDetails()
					.Set(x => x.Defendants.Add(new SelectedValueWithIdAndSelected
					{
						Id = defendantModel.Id,
						Selected = true
					}))
					.Set(x => x.TaxCalculationMonth= new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth)})
					.Set(x => x.TaxCalculationYear = taxCalculationYear.ToString())
					.Generate();
			    Web.Tests.Subcutaneous.Wrappers.Subcutaneous.ProcessMessages(MessagePriority.GenerateDocumentInBackground);

                var @case = Repository.GetAll<Case>().First();
				@case.CaseHistory.Count(x => x.Event == SuitCaseEventType.DocumentCreated).ShouldBeEqualTo(1);
			}
		}
	}
}