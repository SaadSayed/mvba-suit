using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Bankruptcy.Claims
{
	[TestFixture]
	public class GenerateNoticeOfAppearanceTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_NoticeOfAppearance()
		{
			BankruptcyClaimantAngularModel claimantModel = null;

			var dateTime = new DateTime(2012, 3, 23);
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(dateTime);
			var jurisdiction =TestObjects.AnyJurisdiction;
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			var wrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
			                      .NewBankruptcy()
			                      .Save()
			                      .NewTract()
			                      .Save()
			                      .NewPropertyAccount()
			                      .Set(x => x.AccountNumber = "abc123")
			                      .Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                                  .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
			                      .Save()
								  .NewPropertyTaxRecord(subjurisdiction.Id, 2010, 50.0m, DateTimeExtensions.GetDelinquencyDate(2010))
			                      .Update()
			                      .ReturnToCase()
			                      .NewPotentialClaimant()
			                      .Save()
			                      .GetModel(x => claimantModel = x)
			                      .ReturnToCase()
			                      .GotoGenerateDocuments()
			                      .SelectClaims()
			                      .Select(DocumentType.NoticeOfAppearance)
			                      .GotoGenerationDetails()
			                      .Set(x => x.SignDate = dateTime)
			                      .SelectClaimant(claimantModel)
								.SelectClaimantTracts(claimantModel, DocumentType.NoticeOfAppearance);

			var claimant = IoCUtility.GetInstance<IMediator>().GetClaimant(claimantModel.Id);
			claimant.IsFullClaimant.ShouldBeFalse();

			wrapper.Generate();
			var bankruptcyTemplateData = ITestFileSystemExtensions.VerifyDataMessageContent<BankruptcyTemplateData>("Subcutaneous/DocumentGeneration/TestData/notice_of_appearance.json");
			bankruptcyTemplateData.Claimants.Names.Contains(claimantModel.JurisdictionName).ShouldBeTrue();
			claimant.IsFullClaimant.ShouldBeTrue();

			var caseEvent = Repository.GetAll<BankruptcyCaseEvent>().FirstOrDefault(x => x.Document == DocumentType.NoticeOfAppearance);
			caseEvent.ShouldNotBeNull();
// ReSharper disable once PossibleNullReferenceException
			caseEvent.Details.ShouldBeEqualTo(claimant.Name);
		}

		[Test][Retry(2)]
		public void Cannot_generate_if_no_claimants_are_selected()
		{
			Exception expectedException = null;
			try
			{
				var jurisdiction =TestObjects.AnyJurisdiction;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewBankruptcy()
					.Save()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Set(x => x.AccountNumber = "abc123")
					.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                    .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
					.Save()
					.ReturnToCase()
					.NewPotentialClaimant()
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectClaims()
					.Select(DocumentType.NoticeOfAppearance)
					.GotoGenerationDetails()
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}
            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: No Claimants were selected."));
		}
	}
}