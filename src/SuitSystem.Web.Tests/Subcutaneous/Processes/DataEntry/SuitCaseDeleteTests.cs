using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[UsedImplicitly]
	public class SuitCaseDeleteTests
	{
		[TestFixture]
		public class Delete_Case_in_a_working_set : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_case_in_a_normal_working_set__Should_delete_the_case()
			{
				WorkingSetListItemModel workingSetModel = null;

				Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(x => workingSetModel = x)
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.Delete();

				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(0);
			}
		}

		[TestFixture]
		public class Delete_Case_not_in_a_working_set : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				var user = Wrappers.Subcutaneous.Mediator.Send(new GetCurrentUser.Request()).Result;
#pragma warning disable 618
				user.IsAdmin = false;
#pragma warning restore 618
				IoCUtility.GetInstance<IRepository>().Save(user);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_CaseFee__Should_delete_the_case()
			{
				Wrappers.Subcutaneous.
					NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewCaseFee()
					.Save()
					.ReturnToCase()
					.Delete();

				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_Defendant__Should_delete_the_case()
			{
				Wrappers.Subcutaneous.
					NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewDefendant()
					.Save()
					.ReturnToCase()
					.Delete();

				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_File_date__Should_not_delete_the_case()
			{
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				Wrappers.Subcutaneous.
					NewSuit()
					.Save()
					.Set(x => x.CauseNumber = "C1234")
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 10, 26))
					.Update()
                    .ReturnToCase()
                    .Delete(DeleteSuitCaseByIdAngular.CaseCannotBeDeletedLettersOrDocumentsHaveAlreadyBeenGeneratedForThisCase, false, 422);

				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_Plaintiff__Should_delete_the_case()
			{
				Wrappers.Subcutaneous.
					NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewPlaintiff()
					.Save()
					.ReturnToCase()
					.Delete();

				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_Tract__Should_delete_the_case()
			{
				Wrappers.Subcutaneous.
					NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewTract()
					.Save()
					.ReturnToCase()
					.Delete();

				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_Tract_having_a_Property_Account__Should_delete_the_case()
			{
				Wrappers.Subcutaneous.
					NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.ReturnToCase()
					.Delete();

				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_Tract_having_a_Property_Account_having_a_Tax_Record__Should_delete_the_case()
			{
				const int taxYear = 2011;
				Wrappers.Subcutaneous.
					NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.ReturnToCase()
					.Delete();

				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_non_mvba_client_Intervenor__Should_delete_the_case()
			{
				Wrappers.Subcutaneous.
					NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewIntervenor()
					.Set(x => x.Name = "Bob")
					.Save()
					.ReturnToCase()
					.Delete();

				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_an_mvba_client_Intervenor__Should_delete_the_case()
			{
				Wrappers.Subcutaneous.
					NewSuit()
					.Save()
                    .ReturnToCase()
                    .NewIntervenor()
					.SetMvbaClient(TestObjects.AnySubjurisdiction)
					.Save()
					.ReturnToCase()
					.Delete();

				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_an_empty_case__Should_delete_the_case()
			{
				Wrappers.Subcutaneous.
					NewSuit()
					.Save()
                    .ReturnToCase()
                    .Delete();

				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(0);
			}
		}
	}
}