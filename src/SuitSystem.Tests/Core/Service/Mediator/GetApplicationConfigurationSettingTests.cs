using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;

using Tests.Fakes;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[TestFixture]
	public class GetApplicationConfigurationSettingTests : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_lowercase_value_in_config_file__Should_return_unchanged()
		{
			var key = "foo";
			var value = "lower";
			ApplicationConfigurationSettingProviderFake.SetSetting(key,value);
			var result = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(key);
			result.ShouldBeEqualTo(value);
		}
		[Test][Retry(2)]
		public void Given_mixed_case_value_in_config_file__Should_return_unchanged()
		{
			var key = "foo";
			var value = "MiXeD";
			ApplicationConfigurationSettingProviderFake.SetSetting(key,value);
			var result = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(key);
			result.ShouldBeEqualTo(value);
		}
		[Test][Retry(2)]
		public void Given_value_containing_mixed_case_machine_name_parameter_in_config_file__Should_return_value_with_machine_name_parameter_replaced_by_lowercase_current_machine_name()
		{
			var key = "foo";
			var mixedCasePrefix = "Foo";
			var mixedCaseSuffix = "baR";
			var value = mixedCasePrefix+ SuitSystem.Core.Constants.MachineNameParameter.ToUpper()+mixedCaseSuffix;
			ApplicationConfigurationSettingProviderFake.SetSetting(key,value);
			var result = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(key);
			result.ShouldBeEqualTo(mixedCasePrefix+ System.Environment.MachineName.ToLower()+mixedCaseSuffix);
		}
	}
}