namespace SuitSystem.Core.Common.Constants
{
	public static class ApplicationConfigurationKeys
	{
		public static readonly string SourceApp = "SourceApp";
		public static readonly string VirtualDirectory = "VirtualDirectory";
		public static readonly string WebServerBaseUrl = "WebServerBaseUrl";

		public static class Bankruptcy
		{
			public static readonly string BankruptcyOutputDirectory = "BankruptcyOutputDirectory";
			public static readonly string BankruptcyTemplateDirectory = "BankruptcyTemplateDirectory";
		}

		public static class Dataload
		{
			public static readonly string CsvArchiveDir = "DataloadCsvArchiveDir";
			public static readonly string SuitSystemClientDataloadDirectory = "SuitSystem.ClientDataloadDirectory";
			public static readonly string SuitSystemClientDataloadArchivePath = "SuitSystem.ClientDataloadArchivePath";
		}

		public static class Export
		{
			public static readonly string ExportAccountsOutputDirectory = "ExportAccountsOutputDirectory";
		}

		public static class MassMailing
		{
			public static readonly string MassMailingOutputDirectory = "MassMailingOutputDirectory";
			public static readonly string MassMailingTemplateDirectory = "MassMailingTemplateDirectory";
		}

		public static class MessageProcessor
		{
			public static readonly string ServiceName = "ServiceName";
			public static readonly string DisplayName = "DisplayName";
			public static readonly string RunAsUsername = "RunAsUsername";
			public static readonly string RunAsPassword = "RunAsPassword";
		}


		public static class NHibernate
		{
			public static readonly string ShowSql = "ShowSql";
		}

		public static class Report
		{
			public static readonly string ReportOutputDirectory = "ReportOutputDirectory";
		}

		public static class SuitSystem
		{
			public static readonly string AppBase = "app_base";
			public static readonly string DatabaseName = "SuitSystem.DatabaseName";
			public static readonly string DatabaseServerName = "SuitSystem.DatabaseServerName";
			/// <summary>
			/// absolute path used by the system to write the generated documents
			/// </summary>
			public static readonly string LegalDocumentsDirectory = "SuitSystem.LegalDocumentsDirectory";
			/// <summary>
			/// absolute path used by the system to get ravendb certificates, should NOT be under mvba-suit
			/// or it will go away on build box rebuild from scratch since its contents are not checked in
			/// </summary>
			public static readonly string PfxCertificatesDir = "SuitSystem.PfxCertificatesDir";
			public static readonly string Web = "suitsystem_web";
			public static readonly string CrossOriginValues = "SuitSystem.CrossOriginValues";
		}

		public static class eFileTexas
		{
			public static readonly string SslKeyFilePath = "eFileTexas.SslKeyFilePath";
			public static readonly string SslKeyFilePassword = "eFileTexas.SslKeyFilePassword";
			public static readonly string SslServiceUserName = "eFileTexas.ServiceUserName";
			public static readonly string SslServiceUserPassword = "eFileTexas.ServiceUserPassword";
			public static readonly string EndpointServerSharePath = "eFileTexas.EndpointServerSharePath";
			public static readonly string USLegalProBaseUrl = "USLegalPro.BaseUrl";
			public static readonly string USLegalProClientToken = "USLegalPro.ClientToken";
			public static readonly string MvbaNfrcUrlForUSLegalPro = "USLegalPro.MvbaNfrcUrl";
		}
	}
}