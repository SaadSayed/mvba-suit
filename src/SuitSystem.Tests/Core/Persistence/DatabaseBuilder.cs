using System;

using JetBrains.Annotations;

using MvbaCore.ApplicationConfiguration;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Utilities;

namespace SuitSystem.Tests.Core.Persistence
{
	[UsedImplicitly]
	public class DatabaseBuilder
	{
		[TestFixture]
		[Ignore("Dev only")]
		public class When_asked_to_create_database
		{
			private IApplicationConfigurationSettingProvider _applicationConfigurationSettingProvider;

			[SetUp]
			public void SetUp()
			{
				_applicationConfigurationSettingProvider = IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>();
				Console.WriteLine("Configuring Database: " + _applicationConfigurationSettingProvider.GetSetting(ApplicationConfigurationKeys.SuitSystem.DatabaseName));
			}

			[Test][Retry(2)]
			public void Should_drop_the_schema_and_create_the_database_for_the_given_configuration_with_all_the_tables()
			{
				var initializationScriptPath = PathUtility.DatabaseInitializationScripts;
				Console.WriteLine("Running Initialization scripts: " + initializationScriptPath);
				IoCUtility.GetInstance<RunDatabaseInitializationScripts>().Run(initializationScriptPath);
				var updateScriptPath = PathUtility.DatabaseUpdateScripts;
				Console.WriteLine("Running Update scripts: " + updateScriptPath);
				IoCUtility.GetInstance<RunDatabaseUpdateScripts>().Run(updateScriptPath);
				Console.WriteLine("Running Data Updaters");
				IoCUtility.GetInstance<RunDataUpdaters>().Run();
			}
		}
	}
}