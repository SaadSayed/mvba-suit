namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseConfigurationTest : BaseBrowserTestWithCanChangeLookupDataPermission
	{
		/// <inheritdoc />
		protected override void BeforeEachTest()
        {
            ExecuteRawSql("update efiletexassettings set statecourtid = 0, countyid = 0, countyconfiguration = 0");

			base.BeforeEachTest();
		}

		/// <inheritdoc />
		protected override void BeforeFirstTest()
		{
			PopulateCodeCache();
			base.BeforeFirstTest();
		}
	}
}