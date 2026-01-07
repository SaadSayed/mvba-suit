using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.ApplicationConfiguration;

using static System.String;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetApplicationConfigurationSetting : RequestHandler<GetApplicationConfigurationSetting.Request, string>
	{

		private readonly IApplicationConfigurationSettingProvider _applicationConfigurationSettingProvider;

		[System.Diagnostics.DebuggerStepThrough]
		public GetApplicationConfigurationSetting(
			IApplicationConfigurationSettingProvider applicationConfigurationSettingProvider)
		{
			_applicationConfigurationSettingProvider = applicationConfigurationSettingProvider;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<string>
		{
			public Request(string key)
			{
				Key = key;
			}

			public string Key { get; }
		}

		[NotNull]
		protected override string Handle(Request request)
		{
			var value = _applicationConfigurationSettingProvider.GetSetting(request.Key) ?? Empty;
			var index = value.IndexOf(Constants.MachineNameParameter, StringComparison.CurrentCultureIgnoreCase);
			if (index != -1)
			{
				var oldValue = value.Substring(index, Constants.MachineNameParameter.Length);
				value = value.Replace(oldValue, Environment.MachineName.ToLower());
			}
			return value;

		}
	}
}