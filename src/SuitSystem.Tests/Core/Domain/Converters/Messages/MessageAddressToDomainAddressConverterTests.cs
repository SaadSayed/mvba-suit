using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Web.Actions.Account.Mediator;

using State = SuitSystem.Core.Common.Constants.State;

namespace SuitSystem.Tests.Core.Domain.Converters.Messages
{
	[UsedImplicitly]
	public class MessageAddressToDomainAddressConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_MessageAddress_to_a_DomainAddress : IntegrationTestBase
		{
			private const string City = "Austin";
			private const string Street = "123 Main St.";
			private const string ZipCode = "78778";
			private const string ZipPlus = "1232";
			private readonly State _state = State.Texas;
			private ConvertMessageAddressToDomainAddress _converter;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<ConvertMessageAddressToDomainAddress>();
			}

			[Test][Retry(2)]
			public void Given_a_fully_populated_address__should_map_the_values()
			{
				var source = new Address
				             {
					             Street = Street,
					             City = City,
					             State = _state.StateCode,
					             ZipCode = ZipCode,
					             ZipPlus = ZipPlus
				             };

				var expectedConvertResult = new SuitSystem.Core.Domain.Address
				                            {
					                            Street = Street,
					                            City = City,
					                            State = _state,
					                            ZipCode = ZipCode,
					                            ZipPlus = ZipPlus
				                            };

				var converted = _converter.Convert(source);

				var mapperTester = new MappingTester<SuitSystem.Core.Domain.Address>();
				var mapResult = mapperTester.Verify(converted, expectedConvertResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}

			[Test][Retry(2)]
			public void Given_a_state_code_that_collides_with_a_non_US_state_code__should_map_the_US_State_value()
			{
				var source = new Address
				             {
					             Street = Street,
					             City = City,
					             State = State.Washington.StateCode, // collides with Westeran Australia (WA)
					             ZipCode = ZipCode,
					             ZipPlus = ZipPlus
				             };

				var expectedConvertResult = new SuitSystem.Core.Domain.Address
				                            {
					                            Street = Street,
					                            City = City,
					                            State = State.Washington,
					                            ZipCode = ZipCode,
					                            ZipPlus = ZipPlus
				                            };

				var converted = _converter.Convert(source);

				var mapperTester = new MappingTester<SuitSystem.Core.Domain.Address>();
				var mapResult = mapperTester.Verify(converted, expectedConvertResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}
		}
	}
}