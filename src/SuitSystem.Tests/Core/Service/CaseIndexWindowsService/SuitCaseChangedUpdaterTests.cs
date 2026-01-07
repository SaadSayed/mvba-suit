using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters;

namespace SuitSystem.Tests.Core.Service.CaseIndexWindowsService
{
	[UsedImplicitly]
	public class SuitCaseChangedUpdaterTests
	{
		[TestFixture]
		public class When_asked_if_IsMatch
		{
			private IRavenDbUpdater _action;
			private object _input;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<SuitCaseChangedUpdater>();
				_action = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_Case_that_has_a_non_zero_id()
			{
				Test.Verify(
					with_a_Case,
					that_has_a_non_zero_id,
					when_asked_if_IsMatch,
					should_return_true
					);
			}

			[Test][Retry(2)]
			public void Given_a_Case_that_has_a_zero_id()
			{
				Test.Verify(
					with_a_Case,
					that_has_a_zero_id,
					when_asked_if_IsMatch,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_a_non_Case()
			{
				Test.Verify(
					with_a_non_Case,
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
				((Case)_input).Id = 9;
			}

			private void that_has_a_zero_id()
			{
				((Case)_input).Id = 0;
			}

			private void when_asked_if_IsMatch()
			{
				_result = _action.IsMatch((DomainEntity)_input);
			}

			private void with_a_Case()
			{
				_input = new Case();
			}

			private void with_a_non_Case()
			{
				_input = new Defendant();
			}

			private void with_a_null()
			{
				_input = null;
			}
		}
	}
}