using System;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class PopulateNonMvbaAttorneyTests
	{
		[TestFixture]
		public class When_asked_to_convert_AttorneyModel_to_NonMvbaAttorney : SubcutaneousIntegrationTestBase
		{
			private IMediator _mediator;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_mediator = IoCUtility.GetInstance<IMediator>();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_value_for_EFileTexasServiceContactLastUpdated_and_non_whitespace_guid__should_store_the_given_last_updated_value()
			{
				var input = new AttorneyAngularModel
				            {
					            EFileTexasServiceContactGuid = "foo",
					            EFileTexasServiceContactLastUpdated = new DateTime(2014, 10, 2)
				            };
                var attorney = new NonMvbaAttorney();
				var alert = _mediator.Send(new PopulateNonMvbaAttorney.Request(attorney, input)).Result;
                if (!alert.IsSuccess())
                {
                    Assert.Fail(alert.Text);
                }
				attorney.EFileTexasServiceContactLastUpdated.ShouldBeEqualTo(input.EFileTexasServiceContactLastUpdated);
			}

			[Test][Retry(2)]
			public void Given_a_null_value_for_EFileTexasServiceContactLastUpdated_and_empty_guid__should_store_null()
			{
				var input = new AttorneyAngularModel
				            {
					            EFileTexasServiceContactGuid = ""
				            };
                var attorney = new NonMvbaAttorney();
                var alert = _mediator.Send(new PopulateNonMvbaAttorney.Request(attorney, input)).Result;
                if (!alert.IsSuccess())
                {
                    Assert.Fail(alert.Text);
                }
                attorney.EFileTexasServiceContactLastUpdated.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_null_value_for_EFileTexasServiceContactLastUpdated_and_non_whitespace_guid__should_use_the_current_date_time()
			{
				var input = new AttorneyAngularModel
				            {
					            EFileTexasServiceContactGuid = "abc"
				            };
                var attorney = new NonMvbaAttorney();
                var alert = _mediator.Send(new PopulateNonMvbaAttorney.Request(attorney, input)).Result;
                if (!alert.IsSuccess())
                {
                    Assert.Fail(alert.Text);
                }
                attorney.EFileTexasServiceContactLastUpdated.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_null_value_for_EFileTexasServiceContactLastUpdated_and_null_guid__should_store_null()
			{
				var input = new AttorneyAngularModel
				            {
					            EFileTexasServiceContactGuid = null
				            };
                var attorney = new NonMvbaAttorney();
                var alert = _mediator.Send(new PopulateNonMvbaAttorney.Request(attorney, input)).Result;
                if (!alert.IsSuccess())
                {
                    Assert.Fail(alert.Text);
                }
                attorney.EFileTexasServiceContactLastUpdated.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_a_null_value_for_EFileTexasServiceContactLastUpdated_and_whitespace_guid__should_store_null()
			{
				var input = new AttorneyAngularModel
				            {
					            EFileTexasServiceContactGuid = " \t\n\r"
				            }; 
                var attorney = new NonMvbaAttorney();
                var alert = _mediator.Send(new PopulateNonMvbaAttorney.Request(attorney, input)).Result;
                if (!alert.IsSuccess())
                {
                    Assert.Fail(alert.Text);
                }
                attorney.EFileTexasServiceContactLastUpdated.ShouldBeNull();
			}
		}
	}
}