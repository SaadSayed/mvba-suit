using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters;

namespace SuitSystem.Tests.Core.Service.CaseIndexWindowsService
{
	[UsedImplicitly]
	public class SuitCaseTractPropertyAccountChangedUpdaterTests
	{
		[TestFixture]
		public class When_asked_if_IsMatch : IntegrationTestBase
		{
			private IRavenDbUpdater _action;
			private object _input;
			private bool _result;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_action = IoCUtility.GetInstance<SuitCaseTractPropertyAccountChangedUpdater>();
			}

			[Test][Retry(2)]
			public void Given_a_TractPropertyAccount_that_has_a_non_zero_id()
			{
				Test.Verify(
					with_a_TractPropertyAccount,
					that_has_a_non_zero_id,
					when_asked_if_IsMatch,
					should_return_true
					);
			}

			[Test][Retry(2)]
			public void Given_a_TractPropertyAccount_that_has_a_zero_id()
			{
				Test.Verify(
					with_a_TractPropertyAccount,
					that_has_a_zero_id,
					when_asked_if_IsMatch,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_a_non_TractPropertyAccount()
			{
				Test.Verify(
					with_a_non_TractPropertyAccount,
					when_asked_if_IsMatch,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_a_null()
			{
				Test.Verify(
					with_a_null,
					when_asked_if_IsMatch,
					should_return_false
					);
			}

			private void should_return_false()
			{
				_result.ShouldBeFalse();
			}

			private void should_return_true()
			{
				_result.ShouldBeTrue();
			}

			private void that_has_a_non_zero_id()
			{
				((TractPropertyAccount)_input).Id = 9;
			}

			private void that_has_a_zero_id()
			{
				((TractPropertyAccount)_input).Id = 0;
			}

			private void when_asked_if_IsMatch()
			{
				_result = _action.IsMatch((DomainEntity)_input);
			}

			private void with_a_TractPropertyAccount()
			{
				_input = NewTestObject.TractPropertyAccount();
			}

			private void with_a_non_TractPropertyAccount()
			{
				_input = new BankruptcyCase();
			}

			private void with_a_null()
			{
				_input = null;
			}
		}
	}
}