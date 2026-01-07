using System;
using System.Collections.Generic;
using System.Linq;

using log4net;

using MediatR;

using MvbaCore.Services;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Web.Tests.Service.SubstantialAccountService;

namespace SuitSystem.Web.UI.Tests.Pages.Accounts
{
	public static class EnterprisePropertyAccountData
	{
		private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

		public static IList<PropertyAccount> Populate(string fileName = "BowieDataload.data")
		{
			var toEnterprisePropertyAccountConverter = IoCUtility.GetInstance<ConvertToEnterprisePropertyAccount>();
			var propertyAccounts = DataSetUp.LoadFileRaw(fileName);
			var mediator = IoCUtility.GetInstance<IMediator>();
			var subjurisdictionCache = mediator.GetSubjurisdictionCache();
			var enterprisePropertyAccounts = propertyAccounts
				.Select(x => toEnterprisePropertyAccountConverter.Convert(x, subjurisdictionCache))
				.Select(x => x.Item1)
				.ToList();
			var jurisdictionKeys = enterprisePropertyAccounts.Select(x => x.JurisdictionKey).Distinct().ToList();
			foreach (var jurisdictionKey in jurisdictionKeys)
			{
				DeleteAllDataForThisJurisdiction(jurisdictionKey);
			}

			
			var unitOfWorkForWeb = IoCUtility.GetInstance<IUnitOfWork>();
			var nowYear = IoCUtility.GetInstance<ISystemService>().CurrentDateTime.GetCurrentTaxYear();
			foreach (var jurisdictionKey in jurisdictionKeys)
			{
				var jurisdiction = mediator.GetJurisdiction(jurisdictionKey);
				if (!jurisdiction.HasDataloadKey)
				{
					jurisdiction.DataLoadKey = jurisdictionKey + "_" + nowYear + "T";
					mediator.SaveToSqlServer(jurisdiction);
				}
				var dataload = new SuitSystem.Core.Service.EnterpriseData.Dataload
				{
					Key = jurisdiction.DataLoadKey
				};
				mediator.SaveToRavenDb(dataload);
			}

			unitOfWorkForWeb.Commit();

			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
			using (var session = ravenDbRepository.OpenSessionForUpdate)
			{
				var lastYearOfData = enterprisePropertyAccounts.SelectMany(x => x.TaxRecords).Select(x => x.TaxYear).OrderBy(x => x).Last();
				foreach (var enterprisePropertyAccount in enterprisePropertyAccounts.OrderBy(x => x.AccountNumber))
				{
					// ReSharper disable once AssignNullToNotNullAttribute
					var actualCurrentYearTaxRecords = enterprisePropertyAccount.TaxRecords.Where(x => x.TaxYear == nowYear).ToList();
					if (!actualCurrentYearTaxRecords.Any())
					{
						// ReSharper disable once AssignNullToNotNullAttribute
						var thisYearTaxRecords = enterprisePropertyAccount.TaxRecords.Where(x => x.TaxYear == lastYearOfData).ToList();
						foreach (var taxRecord in thisYearTaxRecords)
						{
							taxRecord.TaxYear = nowYear;
						}
						// ReSharper disable once AssignNullToNotNullAttribute
						var lastYearTaxRecords = enterprisePropertyAccount.TaxRecords.Where(x => x.TaxYear == lastYearOfData-1).ToList();
						foreach (var taxRecord in lastYearTaxRecords)
						{
							taxRecord.TaxYear = nowYear - 1;
						}
					}
					session.Store(enterprisePropertyAccount);
				}
				session.SaveChanges("add test data from "+ fileName);
			}

			// File.AppendAllText(PathUtility.FindFileInDirectory("web.config", "SuitSystem.Web"), Environment.NewLine);
			return propertyAccounts;
		}

		private static void DeleteAllDataForThisJurisdiction(string jurisdictionKey)
		{
			List<EnterprisePropertyAccount> accounts;
			using (var session = IoCUtility.GetInstance<IRavenDbRepository>().OpenSessionForQuery)
			{
				var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
					.Where(x => x.JurisdictionKey == jurisdictionKey);
				accounts = session.GetAllFrom(query).ToList();
			}

			using (var session = IoCUtility.GetInstance<IRavenDbRepository>().OpenSessionForUpdate)
			{
				foreach (var account in accounts)
				{
					try
					{
						session.Delete(account);
					}
					catch (InvalidOperationException exception)
					{
						developerLogger.Error("Caught Exception in "+nameof(EnterprisePropertyAccountData), exception);

						// EnterprisePropertyAccount is not associated with the session,
						// cannot delete unknown entity instance
					}
				}
				session.SaveChanges("delete test data for jurisdiction "+jurisdictionKey);
			}
		}
	}
}