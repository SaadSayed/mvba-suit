using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class BankruptcyCourtTests
	{
		[TestFixture]
		public class GetDescription_given_District_State_and_Division
		{
			[Test][Retry(2)]
			public void Should_format_as__DISTRICT_District_of_STATE_DIVISION_Division()
			{
				var court = new BankruptcyCourt
					            {
						            District = "A",
						            State = State.GetFor("tx"),
						            Division = "B"
					            };
				var description = court.GetDescription();
				description.ShouldBeEqualTo($"{court.District} District of {court.State.Description}, {court.Division} Division");
			}
		}

		[TestFixture]
		public class GetDescription_given_District_and_State
		{
			[Test][Retry(2)]
			public void Should_format_as__DISTRICT_District_of_STATE()
			{
				var court = new BankruptcyCourt
					            {
						            District = "A",
						            State = State.GetFor("tx"),
						            Division = null
					            };
				var description = court.GetDescription();
				description.ShouldBeEqualTo($"{court.District} District of {court.State.Description}");
			}
		}

		[TestFixture]
		public class GetDescription_given_State
		{
			[Test][Retry(2)]
			public void Should_format_as__DISTRICT_District_of_STATE()
			{
				var court = new BankruptcyCourt
					            {
						            District = null,
						            State = State.GetFor("tx"),
						            Division = null
					            };
				var description = court.GetDescription();
				description.ShouldBeEqualTo($"District of {court.State.Description}");
			}
		}

		[TestFixture]
		public class GetDescription_given_State_and_Division
		{
			[Test][Retry(2)]
			public void Should_format_as__District_of_STATE_DIVISION_Division()
			{
				var court = new BankruptcyCourt
					            {
						            District = null,
						            State = State.GetFor("tx"),
						            Division = "B"
					            };
				var description = court.GetDescription();
				description.ShouldBeEqualTo($"District of {court.State.Description}, {court.Division} Division");
			}
		}
	}
}