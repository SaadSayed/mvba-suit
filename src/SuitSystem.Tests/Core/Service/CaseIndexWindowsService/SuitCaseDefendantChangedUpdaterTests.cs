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
	public class SuitCaseDefendantChangedUpdaterTests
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
				_action = IoCUtility.GetInstance<SuitCaseDefendantChangedUpdater>();
			}

			[Test][Retry(2)]
			public void Given_a_Defendant_that_has_a_non_zero_id()
			{
				_input = new Defendant
				{
					Id = 9
				};
				_result = _action.IsMatch((DomainEntity)_input);
				_result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_Defendant_that_has_a_zero_id()
			{
				_input = new Defendant();
				((Defendant)_input).Id = 0;
				_result = _action.IsMatch((DomainEntity)_input);
				_result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_Defendant()
			{
				_input = new BankruptcyCase();
				_result = _action.IsMatch((DomainEntity)_input);
				_result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_null()
			{
				_input = null;
				_result = _action.IsMatch((DomainEntity)_input);
				_result.ShouldBeFalse();
			}
		}
	}
}