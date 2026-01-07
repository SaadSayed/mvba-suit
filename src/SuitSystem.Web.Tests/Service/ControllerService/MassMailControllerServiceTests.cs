using System;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Service.ControllerService
{
	[UsedImplicitly]
	public class MassMailControllerServiceTests
	{
		[TestFixture]
		public class When_Asked_to_GetMassMailGenerationRequestMessage : SubcutaneousIntegrationTestBase
		{
			private Jurisdiction _jurisdiction;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				var dataload = new Dataload
				{
					FileDate = new DateTime(2017, 10, 25),
					Key = "L101Bob1"
				};
				IoCUtility.GetInstance<IMediator>().SaveToRavenDb(dataload);
				_jurisdiction = new Jurisdiction
				{
					DataLoadKey = dataload.Key
				};
			}

			[Test][Retry(2)]
			public void Should_default_AccountsWithNoAttorneyFees_to_Include()
			{
				var massMailReportRequestModel = new MassMailReportRequestModel();
				var substantialListQueryModel = new SubstantialListQueryModel
				{
					AmountType = AmountType.BaseTax
				};
				const string directory = "dir";
				var jurisdiction = _jurisdiction;
				var user = new User();
				var currentDateTime = new DateTime(2017, 10, 5);
				var ravenWorkOrder = CreateWorkOrder();
				ravenWorkOrder.IncludeNotSubjectToAttorneyFees = true;
				var result = GenerateMassMail.GetMassMailGenerationRequestMessage(
					massMailReportRequestModel,
					substantialListQueryModel,
					directory,
					jurisdiction,
					user,
					currentDateTime,
					ravenWorkOrder);
				result.Options.AccountsWithNoAttorneyFees.ShouldBeEqualTo(IncludeExcludeOptions.Include.Key);
			}

			[Test][Retry(2)]
			public void Should_default_CanceledTaxRecords_to_Exclude()
			{
				var massMailReportRequestModel = new MassMailReportRequestModel();
				var substantialListQueryModel = new SubstantialListQueryModel
				{
					AmountType = AmountType.BaseTax
				};
				const string directory = "dir";
				var jurisdiction = _jurisdiction;
				var user = new User();
				var currentDateTime = new DateTime(2017, 10, 5);
				var ravenWorkOrder = CreateWorkOrder();
				var result = GenerateMassMail.GetMassMailGenerationRequestMessage(
					massMailReportRequestModel,
					substantialListQueryModel,
					directory,
					jurisdiction,
					user,
					currentDateTime,
					ravenWorkOrder);
				result.Options.CanceledTaxRecords.ShouldBeEqualTo(IncludeExcludeOptions.Exclude.Key);
			}

			private static RavenWorkOrder CreateWorkOrder()
			{
				var ravenWorkOrder = new RavenWorkOrder
				{
					ActiveSuits = IncludeExcludeOnly.Include.Key,
					TaxRecordFilterType = TaxYearFilterType.All.Key,
					Judgments = IncludeExcludeOnly.Include.Key,
					HalfPay = IncludeExcludeOnly.Include.Key,
					HalfPayType = AccountsOrTaxRecords.Accounts.Key, 
					QuarterPay = IncludeExcludeOnly.Exclude.Key,
					QuarterPayType = AccountsOrTaxRecords.Accounts.Key,
					Returns = IncludeExcludeOnly.Exclude.Key
				};
				return ravenWorkOrder;
			}

			[Test][Retry(2)]
			public void Should_default_InsolventTaxRecords_to_Exclude()
			{
				var massMailReportRequestModel = new MassMailReportRequestModel();
				var substantialListQueryModel = new SubstantialListQueryModel
				{
					AmountType = AmountType.BaseTax
				};
				const string directory = "dir";
				var jurisdiction = _jurisdiction;
				var user = new User();
				var currentDateTime = new DateTime(2017, 10, 5);
				var result = GenerateMassMail.GetMassMailGenerationRequestMessage(
					massMailReportRequestModel,
					substantialListQueryModel,
					directory,
					jurisdiction,
					user,
					currentDateTime,
					CreateWorkOrder());
				result.Options.InsolventTaxRecords.ShouldBeEqualTo(IncludeExcludeOnly.Exclude.Key);
			}

			[Test][Retry(2)]
			public void Should_default_InvalidNames_to_Exclude()
			{
				var massMailReportRequestModel = new MassMailReportRequestModel();
				var substantialListQueryModel = new SubstantialListQueryModel
				{
					AmountType = AmountType.BaseTax
				};
				const string directory = "dir";
				var jurisdiction = _jurisdiction;
				var user = new User();
				var currentDateTime = new DateTime(2017, 10, 5);
				var result = GenerateMassMail.GetMassMailGenerationRequestMessage(
					massMailReportRequestModel,
					substantialListQueryModel,
					directory,
					jurisdiction,
					user,
					currentDateTime,
					CreateWorkOrder());
				result.Options.InvalidNames.ShouldBeEqualTo(IncludeExcludeOptions.Exclude.Key);
			}

			[Test][Retry(2)]
			public void Should_default_NonDelinquent_to_Exclude()
			{
				var massMailReportRequestModel = new MassMailReportRequestModel();
				var substantialListQueryModel = new SubstantialListQueryModel
				{
					AmountType = AmountType.BaseTax
				};
				const string directory = "dir";
				var jurisdiction = _jurisdiction;
				var user = new User();
				var currentDateTime = new DateTime(2017, 10, 5);
				var result = GenerateMassMail.GetMassMailGenerationRequestMessage(
					massMailReportRequestModel,
					substantialListQueryModel,
					directory,
					jurisdiction,
					user,
					currentDateTime,
					CreateWorkOrder());
				result.Options.NonDelinquent.ShouldBeEqualTo(IncludeExcludeOptions.Exclude.Key);
			}

			[Test][Retry(2)]
			public void Should_default_PaidTaxRecords_to_Exclude()
			{
				var massMailReportRequestModel = new MassMailReportRequestModel();
				var substantialListQueryModel = new SubstantialListQueryModel
				{
					AmountType = AmountType.BaseTax
				};
				const string directory = "dir";
				var jurisdiction = _jurisdiction;
				var user = new User();
				var currentDateTime = new DateTime(2017, 10, 5);
				var result = GenerateMassMail.GetMassMailGenerationRequestMessage(
					massMailReportRequestModel,
					substantialListQueryModel,
					directory,
					jurisdiction,
					user,
					currentDateTime,
					CreateWorkOrder());
				result.Options.PaidTaxRecords.ShouldBeEqualTo(IncludeExcludeOptions.Exclude.Key);
			}

			[Test][Retry(2)]
			public void Should_default_Returns_to_Exclude()
			{
				var massMailReportRequestModel = new MassMailReportRequestModel();
				var substantialListQueryModel = new SubstantialListQueryModel
				{
					AmountType = AmountType.BaseTax
				};
				const string directory = "dir";
				var jurisdiction = _jurisdiction;
				var user = new User();
				var currentDateTime = new DateTime(2017, 10, 5);
				var result = GenerateMassMail.GetMassMailGenerationRequestMessage(
					massMailReportRequestModel,
					substantialListQueryModel,
					directory,
					jurisdiction,
					user,
					currentDateTime,
					CreateWorkOrder());
				result.Options.Returns.ShouldBeEqualTo(IncludeExcludeOnly.Exclude.Key);
			}

			[Test][Retry(2)]
			public void Should_default_ZeroDueAccounts_to_Include()
			{
				var massMailReportRequestModel = new MassMailReportRequestModel();
				var substantialListQueryModel = new SubstantialListQueryModel
				{
					AmountType = AmountType.BaseTax
				};
				const string directory = "dir";
				var jurisdiction = _jurisdiction;
				var user = new User();
				var currentDateTime = new DateTime(2017, 10, 5);
				var result = GenerateMassMail.GetMassMailGenerationRequestMessage(
					massMailReportRequestModel,
					substantialListQueryModel,
					directory,
					jurisdiction,
					user,
					currentDateTime,
					CreateWorkOrder());
				result.Options.ZeroDueAccounts.ShouldBeEqualTo(IncludeExcludeOptions.Include.Key);
			}

            private class MassMailReportRequestModel : IHaveMassMailFields
            {
                public string WorkOrderNumber { get; set; }
                public string Dataload { get; set; }
                public string BatchId { get; set; }
                public string RunType { get; set; }
                public string TaxType { get; set; }
                public string TaxMin { get; set; }
                public string TaxMax { get; set; }
                public bool AggregateTaxDueByOwner { get; set; }
                public string ReportComments { get; set; }
                public string FileFormat { get; set; }
            }
        }
	}
}