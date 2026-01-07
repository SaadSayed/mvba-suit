using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Infrastructure.Messaging;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Utilities.DatabaseUpdate
{
	[TestFixture]
	public class DatabaseBuilder
	{

		[SetUp]
		public void SetUp()
		{
			Bootstrapper.Bootstrap();
		}

		[Test][Retry(2)]
		public void Should_update_the_database_for_the_given_configuration_with_all_the_tables()
		{
			var path = PathUtility.DatabaseUpdateScripts;
			if (path is null)
			{
				Assert.Fail("Unable to find the database update scripts folder.");
			}
			else
			{
				IoCUtility.GetInstance<RunDatabaseUpdateScripts>().Run(path);
				IoCUtility.GetInstance<RunDataUpdaters>().Run();
			}
		}
	}
}