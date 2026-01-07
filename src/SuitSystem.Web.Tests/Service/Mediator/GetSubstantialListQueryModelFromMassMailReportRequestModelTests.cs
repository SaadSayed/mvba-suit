using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Web.Tests.Service.Mediator
{
	[UsedImplicitly]
	public class GetSubstantialListQueryModelFromMassMailReportRequestModelTests
	{
		[TestFixture]
		public class When_asked_to_GetIncludeNonDelinquent
		{
			[Test][Retry(2)]
			public void Given_IncludeNonDelinquentTaxRecords_is_true__should_return_Include()
			{
				var workOrder = new RavenWorkOrder{IncludeNonDelinquentTaxRecords = true};
				var result = GetSubstantialListQueryModelFromMassMailReportRequestModel.GetIncludeNonDelinquent(workOrder);
				result.ShouldBeEqualTo(Option_IncludeExclude.Include);
			}
			[Test][Retry(2)]
			public void Given_IncludeNonDelinquentTaxRecords_is_false_and_IncludeExcludeOnlyOptions_is_Only__should_return_Include()
			{
				var workOrder = new RavenWorkOrder{IncludeNonDelinquentTaxRecords = false, HalfPay = IncludeExcludeOnly.Only.Key};
				var result = GetSubstantialListQueryModelFromMassMailReportRequestModel.GetIncludeNonDelinquent(workOrder);
				result.ShouldBeEqualTo(Option_IncludeExclude.Include);
			}
			[Test][Retry(2)]
			public void Given_IncludeNonDelinquentTaxRecords_is_false_and_IncludeExcludeOnlyOptions_is_Include__should_return_Exclude()
			{
				var workOrder = new RavenWorkOrder{IncludeNonDelinquentTaxRecords = false, HalfPay = IncludeExcludeOnly.Include.Key};
				var result = GetSubstantialListQueryModelFromMassMailReportRequestModel.GetIncludeNonDelinquent(workOrder);
				result.ShouldBeEqualTo(Option_IncludeExclude.Exclude);
			}
			[Test][Retry(2)]
			public void Given_IncludeNonDelinquentTaxRecords_is_false_and_IncludeExcludeOnlyOptions_is_Exclude__should_return_Exclude()
			{
				var workOrder = new RavenWorkOrder{IncludeNonDelinquentTaxRecords = false, HalfPay = IncludeExcludeOnly.Exclude.Key};
				var result = GetSubstantialListQueryModelFromMassMailReportRequestModel.GetIncludeNonDelinquent(workOrder);
				result.ShouldBeEqualTo(Option_IncludeExclude.Exclude);
			}


		}
		[TestFixture]
		public class When_asked_to_SetMustAndCannotOweValues
		{
			[Test][Retry(2)]
			public void Given_CurrentYearRequirement_is__must__should_set_MustOweIn_to_the_value_of_CurrentYear()
			{
				var substantialListQueryModel = new SubstantialListQueryModel();
				var ravenWorkOrder = new RavenWorkOrder
				{
					CurrentYearRequirement = MustMustNotMay.Must.Key,
					CurrentYear = 2017,
					SpecificYearSelection = true
				};
				ConvertToSubstantialListQueryModel.SetMustAndCannotOweValues(substantialListQueryModel, ravenWorkOrder);
				substantialListQueryModel.MustOweIn.ShouldBeEqualTo(ravenWorkOrder.CurrentYear);
			}

			[Test][Retry(2)]
			// ReSharper disable once IdentifierTypo
			public void Given_CurrentYearRequirement_is__mustnot__should_set_CannotOweIn_to_the_value_of_CurrentYear()
			{
				var substantialListQueryModel = new SubstantialListQueryModel();
				var ravenWorkOrder = new RavenWorkOrder
				{
					CurrentYearRequirement = MustMustNotMay.MustNot.Key,
					CurrentYear = 2017,
					SpecificYearSelection = true
				};
				ConvertToSubstantialListQueryModel.SetMustAndCannotOweValues(substantialListQueryModel, ravenWorkOrder);
				substantialListQueryModel.CannotOweIn.ShouldBeEqualTo(ravenWorkOrder.CurrentYear);
			}

			[Test][Retry(2)]
			public void Given_PriorYearRequirement_is__must__should_set_MustOweTaxesBefore_to_the_value_of_CurrentYear()
			{
				var substantialListQueryModel = new SubstantialListQueryModel();
				var ravenWorkOrder = new RavenWorkOrder
				{
					PriorYearRequirement = MustMustNotMay.Must.Key,
					CurrentYear = 2017,
					SpecificYearSelection = true
				};
				ConvertToSubstantialListQueryModel.SetMustAndCannotOweValues(substantialListQueryModel, ravenWorkOrder);
				substantialListQueryModel.MustOweTaxesBefore.ShouldBeEqualTo(ravenWorkOrder.CurrentYear);
			}

			[Test][Retry(2)]
			// ReSharper disable once IdentifierTypo
			public void Given_PriorYearRequirement_is__mustnot__should_set_CannotOweAnyTaxesBefore_to_the_value_of_CurrentYear()
			{
				var substantialListQueryModel = new SubstantialListQueryModel();
				var ravenWorkOrder = new RavenWorkOrder
				{
					PriorYearRequirement = MustMustNotMay.MustNot.Key,
					CurrentYear = 2017,
					SpecificYearSelection = true
				};
				ConvertToSubstantialListQueryModel.SetMustAndCannotOweValues(substantialListQueryModel, ravenWorkOrder);
				substantialListQueryModel.CannotOweAnyTaxesBefore.ShouldBeEqualTo(ravenWorkOrder.CurrentYear);
			}
		}
	}
}