using FluentAssert;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	public class ConvertToContactDetailStateTests
	{
		private ContactDetailsState _result;
		private State _state;

		[Test][Retry(2)]
		public void Given_a_State()
		{
			Test.Verify(
				with_a_State,
				when_asked_to_convert_a_state_code_to_a_contact_details_state,
				should_return_a_populated_result
				);
		}

		private void should_return_a_populated_result()
		{
			var expected = new ContactDetailsState
				{
					Name = _state.Description,
					StateCode = _state.StateCode
				};

			var mapperTester = new MappingTester<ContactDetailsState>();
			var result = mapperTester.Verify(_result, expected);
			result.IsValid.ShouldBeTrue(result.ToString());
		}

		private void when_asked_to_convert_a_state_code_to_a_contact_details_state()
		{
			_result = ConvertToContactDetailState.Convert(_state);
		}

		private void with_a_State()
		{
			_state = State.Texas;
		}
	}
}