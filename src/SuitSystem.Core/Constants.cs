using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using MediatR;

using MvbaCore;
using MvbaCore.Logging;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Core
{
	public static class Constants
	{
		public static readonly string SystemName = "iMPACT";
		// ReSharper disable once StringLiteralTypo
		public static readonly string MachineNameParameter = "[machinename]";

		public static class Routes
		{
			private static Dictionary<string, Route> AllRoutes
			{
				get
				{
					var appDirectory = PathUtility.AppDirectory;
					if (appDirectory is null)
					{
						throw new NullReferenceException("unable to find 'app' directory");
					}

					return nameof(AllRoutes).TryGetFromSessionStorage(() =>
					{
						var routejsPath = Path.Combine(appDirectory, "routes.js");
						var mediator = IoCUtility.GetInstance<IMediator>();
						var routeLines = mediator.Send(new ReadLinesFromFile.Request(routejsPath)).Result
							.Select(x => x.TrimStart())
							.Where(x => x.StartsWith(".when("))
							.ToList();
						var routes = new Dictionary<string, Route>();
						foreach (var line in routeLines)
						{
							var start = ".when(".Length;
							var route = line.Substring(start);
							var end = route.IndexOf(',');
							if (end == -1)
							{
								continue;
							}

							route = route.Substring(0, end).Trim('\'', '"').TrimEnd('/');
							if (routes.ContainsKey(route))
							{
								Logger.Log(NotificationSeverity.Error, "route " + route + " is defined more than once in routes.js.");
							}
							else
							{
								routes.Add(route, new Route(route));
							}
						}

						return routes;
					});
				}
			}

			public static string AccountDetails(string enterprisePropertyAccountId)
			{
				return TryGetRoute("/account/:id/details").BuildUrl(new Dictionary<string, string>
				{
					{ "id", enterprisePropertyAccountId }
				});
			}

			public static string AccountList()
			{
				return TryGetRoute("/accounts").BuildUrl();
			}

			public static string BankruptcyCourts()
			{
				var url = TryGetRoute("/bankruptcyCourts").BuildUrl();
				return url;
			}

			public static string BankruptcyDetails(int id)
			{
				var url = TryGetRoute("/bankruptcy/:id").BuildUrl(new Dictionary<string, string>
				{
					{ "id", id.ToString() }
				});
				return url;
			}

			public static string BankruptcyInstructions()
			{
				var url = TryGetRoute("/bankruptcyInstructions").BuildUrl();
				return url;
			}

			public static string BankruptcyPacerNameCorrections()
			{
				var url = TryGetRoute("/bankruptcyPacerNameCorrections").BuildUrl();
				return url;
			}

			public static string BatchEdit(string id)
			{
				var batchEdit = TryGetRoute("/batch/:id/edit").BuildUrl(new Dictionary<string, string>
				{
					{ "id", id }
				});
				return batchEdit;
			}

			public static string CaseDetails(int id)
			{
				var caseDetails = TryGetRoute("/suitCase/:id").BuildUrl(new Dictionary<string, string>
				{
					{ "id", id.ToString() }
				});
				return caseDetails;
			}

			public static string CaseDetails(Case @case)
			{
				var caseDetails = TryGetRoute("/suitCase/:id").BuildUrl(new Dictionary<string, string>
				{
					{ "id", @case.ControlNumber }
				});
				return caseDetails;
			}

			public static string CaseDetails(RavenSuitCase @case)
			{
				var caseDetails = TryGetRoute("/suitCase/:id").BuildUrl(new Dictionary<string, string>
				{
					{ "id", @case.ControlNumber }
				});
				return caseDetails;
			}

			public static string CaseNew(string suitType)
			{
				var suitTypeNew = TryGetRoute("/case/:suitType/new").BuildUrl(new Dictionary<string, string>
				{
					{ "suitType", suitType }
				});
				return suitTypeNew;
			}

			public static string CauseList(string controlNumber)
			{
				return TryGetRoute("/causeList/:id/edit").BuildUrl(new Dictionary<string, string>
				{
					{ "id", controlNumber }
				});
			}

			public static string CitationEdit(int caseId, int defendantId)
			{
				return TryGetRoute("/citation/:caseId/:id/edit").BuildUrl(new Dictionary<string, string>
				{
					{ "caseId", caseId.ToString() },
					{ "id", defendantId.ToString() }
				});
			}

			public static string CommonServiceParties()
			{
				var url = TryGetRoute("/commonServiceParties").BuildUrl();
				return url;
			}

			public static string CoPlaintiffs()
			{
				var url = TryGetRoute("/coPlaintiffs").BuildUrl();
				return url;
			}

			public static string CoPlaintiffTypes()
			{
				var url = TryGetRoute("/coPlaintiffTypes").BuildUrl();
				return url;
			}

			public static string DefendantEditFromHistory(int caseId, int defendantId)
			{
				return TryGetRoute("/defendant/:caseId/:id/:from/edit").BuildUrl(new Dictionary<string, string>
				{
					{ "caseId", caseId.ToString() },
					{ "id", defendantId.ToString() },
					{ "from", "history" }
				});
			}

			public static string LegalDocuments()
			{
				return TryGetRoute("/legalDocuments").BuildUrl();
			}

			public static string SaleEdit(int saleId)
			{
				return SaleEdit(saleId.ToString());
			}

			public static string SaleEdit(string saleId)
			{
				return TryGetRoute("/sale/:id/edit").BuildUrl(new Dictionary<string, string>
				{
					{ "id", saleId }
				});
			}

			public static string SaleTractEdit(int saleId, int saleTractId)
			{
				return TryGetRoute("/saleTract/:saleId/:id/edit").BuildUrl(new Dictionary<string, string>
				{
					{ "saleId", saleId.ToString() },
					{ "id", saleTractId.ToString() }
				});
			}

			public static string SettingEdit(int settingId)
			{
				return TryGetRoute("/setting/:id/edit").BuildUrl(new Dictionary<string, string>
				{
					{ "id", settingId.ToString() }
				});
			}

			public static string TractEditFromHistory(int caseId, int tractId)
			{
				return TryGetRoute("/tract/:caseId/:id/:from/edit").BuildUrl(new Dictionary<string, string>
				{
					{ "caseId", caseId.ToString() },
					{ "id", tractId.ToString() },
					{ "from", "history" }
				});
			}

			private static Route TryGetRoute(string key)
			{
				if (AllRoutes.TryGetValue(key, out var route))
				{
					return route;
				}

				throw new KeyNotFoundException("key " + key + " is not in: " + AllRoutes.Keys.Where(x => x.StartsWith(key.Substring(0, 2))).Join(", "));
			}

			public static string UsAttorneys()
			{
				return TryGetRoute("/usAttorneys").BuildUrl();
			}

			public static string WordOrders()
			{
				return TryGetRoute("/workOrders").BuildUrl();
			}

			public static string WorkingSetEdit(int id)
			{
				return TryGetRoute("/workingSet/:id/edit").BuildUrl(new Dictionary<string, string>
				{
					{ "id", id.ToString() }
				});
			}
		}

		public static string ServerName
		{
			get
			{
				var serverName = EnvironmentExtensions.IsProductionServer() ? "impact" : EnvironmentExtensions.IsTestServer() ? "impacttest" : "localhost:8060";
				return serverName;
			}
		}

		public static class RavenDB
		{
			public static readonly string Url = "SuitSystem.RavenDb.Url";
			public static readonly string ClientCertificateFileName = "SuitSystem.RavenDb.ClientCertificateFileName";
			public static readonly string Database = "SuitSystem.RavenDb.DatabaseName";

			public static class Paging
			{
				public const int RavenClientPageSize = 128;
				public const int RavenQueryLimitPerSession = 30;
				public const int PropertyAccountLimitForOwner = 25;
				public const int DefaultPageSize = 100;
				public const int RavenDbMaxPageSize = 1024;
			}
		}

		public static class FilePaths
		{
			public static readonly string UploadImportAccountsPath = "SuitSystem.UploadImportAccountsPath";
			public static readonly string UploadSuitDocumentsDirectory = "SuitSystem.UploadSuitDocumentsDirectory";
			public static readonly string UploadTexFilingsDirectory = "SuitSystem.UploadTexFilingsDirectory";
			public static readonly string UploadBankruptcyDocumentsDirectory = "SuitSystem.UploadBankruptcyDocumentsDirectory";
			public static readonly string UploadCommonDefendantDocumentsDirectory = "SuitSystem.UploadCommonDefendantDocumentsDirectory";
			public static readonly string UploadJurisdictionDocumentsDirectory = "SuitSystem.UploadJurisdictionDocumentsDirectory";
			public static readonly string UploadWorkOrderDocumentsDirectory = "SuitSystem.UploadWorkOrderDocumentsDirectory";
			public static readonly string UploadFormsBankDirectory = "SuitSystem.UploadFormsBankDirectory";
			public static readonly string MassMailDirectory = "SuitSystem.MassMailDirectory";
			public static readonly string MobileHomeLienDataDirectory = "SuitSystem.MobileHomeLienDataDirectory";
			public static readonly string BackupRavenObjectsDirectory = "SuitSystem.BackupRavenObjectsDirectory";
		}

		public static class Messages
		{
			public const string UnexpectedErrorDevelopersNotified = "An unexpected error occurred and developers have been notified.";
			public const string EFilingDelayInSeconds = "SuitSystem.EFilingDelayInSeconds";
		}

		public static class ParticipantDescriptions
		{
			public static readonly string ClaimsAgent = "Claims Agent";
			public static readonly string Debtor = "Debtor";
			public static readonly string Trustee = "Trustee";
			public static readonly string USTrustee = "U.S. Trustee";

			public static IEnumerable<string> GetAll()
			{
				return new[] { Debtor, Trustee, USTrustee, ClaimsAgent };
			}
		}

		public static class Years
		{
			public const int MinDateYear = 1939;
			public const int MaxDateYear = 2100;
		}
	}
}