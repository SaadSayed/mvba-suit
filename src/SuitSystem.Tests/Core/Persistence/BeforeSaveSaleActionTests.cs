using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Tests.Core.Persistence
{
	[UsedImplicitly]
	public class BeforeSaveSaleActionTests
	{
		[TestFixture]
		public class When_a_sale_is_created : IntegrationTestBase
		{
			private AddSaleCreatedEvent _beforeSaveSaleAction;
			private DateTime _date;
			private Sale _sale;
			private User _user;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_beforeSaveSaleAction = IoCUtility.GetInstance<AddSaleCreatedEvent>();
				_sale = new Sale();
				_user = new User
					{
						Id = 1,
						LoginName = "mvbadevl"
					};
				_date = DateTime.Now;
			}

			[Test][Retry(2)]
			public void Should_add_sale_created_event_to_sale_history()
			{
				Test.Given(_beforeSaveSaleAction)
					.When(New_sale_is_created)
					.Should(Add_sale_created_event_to_sale_history)
					.Verify();
			}

			private void Add_sale_created_event_to_sale_history()
			{
				_sale.SaleHistory.Last().Event.ShouldBeEqualTo(SaleEventType.SaleCreated);
			}

			private void New_sale_is_created()
			{
				if (_beforeSaveSaleAction.IsMatch(_sale))
				{
					_beforeSaveSaleAction.Execute(_sale, _user, _date);
				}
			}
		}
	}
}