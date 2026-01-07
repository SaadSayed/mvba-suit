using System;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Service.Mediator
{
	[UsedImplicitly]
	public class GetAdvancedSuitCaseSearchQueryModelTests
	{
		[TestFixture]
		public class When_asked_to_get_the_query_model : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_NoCitationsIssued_is_set_to_Exclude__Should_use_the_CitationDateRangeTo()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var model = new SuitCaseSearchModel
				{
					CitationDateRangeTo = new DateTime(2022, 9, 27) ,
					NoCitationIssued = IncludeExcludeOnly.Exclude.ToString()
				};
				var result = mediator.Send(new GetAdvancedSuitCaseSearchQueryModelFromSuitCaseSearchModel.Request(model)).Result;
				result.CitationDateTo.HasValue.ShouldBeTrue();
				result.CitationDateTo.ShouldBeEqualTo(model.CitationDateRangeTo);
			}

			[Test][Retry(2)]
			public void Given_NoCitationsIssued_is_set_to_Exclude__Should_use_the_CitationDateRangeFrom()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var model = new SuitCaseSearchModel
				{
					CitationDateRangeFrom = new DateTime(2022, 9, 27) ,
					NoCitationIssued = IncludeExcludeOnly.Exclude.ToString()
				};
				var result = mediator.Send(new GetAdvancedSuitCaseSearchQueryModelFromSuitCaseSearchModel.Request(model)).Result;
				result.CitationDateFrom.HasValue.ShouldBeTrue();
				result.CitationDateFrom.ShouldBeEqualTo(model.CitationDateRangeFrom);
			}
			[Test][Retry(2)]
			public void Given_NoCitationsIssued_is_set_to_Include__Should_use_the_CitationDateRangeTo()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var model = new SuitCaseSearchModel
				{
					CitationDateRangeTo = new DateTime(2022, 9, 27) ,
					NoCitationIssued = IncludeExcludeOnly.Include.ToString()
				};
				var result = mediator.Send(new GetAdvancedSuitCaseSearchQueryModelFromSuitCaseSearchModel.Request(model)).Result;
				result.CitationDateTo.HasValue.ShouldBeTrue();
				result.CitationDateTo.ShouldBeEqualTo(model.CitationDateRangeTo);
			}

			[Test][Retry(2)]
			public void Given_NoCitationsIssued_is_set_to_Include__Should_use_the_CitationDateRangeFrom()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var model = new SuitCaseSearchModel
				{
					CitationDateRangeFrom = new DateTime(2022, 9, 27) ,
					NoCitationIssued = IncludeExcludeOnly.Include.ToString()
				};
				var result = mediator.Send(new GetAdvancedSuitCaseSearchQueryModelFromSuitCaseSearchModel.Request(model)).Result;
				result.CitationDateFrom.HasValue.ShouldBeTrue();
				result.CitationDateFrom.ShouldBeEqualTo(model.CitationDateRangeFrom);
			}
			[Test][Retry(2)]
			public void Given_NoCitationsIssued_is_set_to_Only__Should_ignore_CitationDateRangeTo()
			{
				// because the field is hidden on the UI

				var mediator = IoCUtility.GetInstance<IMediator>();
				var model = new SuitCaseSearchModel
				{
					CitationDateRangeTo = new DateTime(2022, 9, 27) ,
					NoCitationIssued = IncludeExcludeOnly.Only.ToString()
				};
				var result = mediator.Send(new GetAdvancedSuitCaseSearchQueryModelFromSuitCaseSearchModel.Request(model)).Result;
				result.CitationDateTo.HasValue.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_NoCitationsIssued_is_set_to_Only__Should_ignore_CitationDateRangeFrom()
			{
				// because the field is hidden on the UI

				var mediator = IoCUtility.GetInstance<IMediator>();
				var model = new SuitCaseSearchModel
				{
					CitationDateRangeFrom = new DateTime(2022, 9, 27) ,
					NoCitationIssued = IncludeExcludeOnly.Only.ToString()
				};
				var result = mediator.Send(new GetAdvancedSuitCaseSearchQueryModelFromSuitCaseSearchModel.Request(model)).Result;
				result.CitationDateFrom.HasValue.ShouldBeFalse();
			}
		}
	}
}