using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Tests.Core.Common;

using Hold = SuitSystem.Core.Domain.Hold;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Web.Tests.Service.SubstantialAccountService
{
	public static class DataSetUp
	{
		public static IList<EnterprisePropertyAccount> GetAccounts(string filename = "BosqueDataload.data", params string[] nonClientSubjurisdictionKeys)
		{
			var propertyAccounts = LoadFileRaw(filename);
			SetUpDependentObjects(propertyAccounts, nonClientSubjurisdictionKeys);
			var toEnterprisePropertyAccountConverter = IoCUtility.GetInstance<ConvertToEnterprisePropertyAccount>();
			var subjurisdictionCache = IoCUtility.GetInstance<IMediator>().GetSubjurisdictionCache();
			var enterprisePropertyAccounts = propertyAccounts.Select(x => toEnterprisePropertyAccountConverter.Convert(x, subjurisdictionCache)).Select(x => x.Item1).ToList();
			return enterprisePropertyAccounts;
		}

		public static List<PropertyAccount> LoadFileRaw(string filename)
		{
			var filePath = PathUtility.FindFileInDirectory(filename, "TestData");
			using (var stream = File.OpenRead(filePath))
			{
				var propertyAccounts = JsonReaderWriter.DeserializeFromJsonStream<IList<PropertyAccount>>(stream).Where(x => x.MessageAction != MessageAction.Removed).ToList();
				return propertyAccounts;
			}
		}

		public static IList<string> LoadAccountsIntoRavenDb(IList<EnterprisePropertyAccount> enterprisePropertyAccounts, Func<EnterprisePropertyAccount,bool> selector = null)
		{
			Dictionary<string, PropertyAccountHashIndexRow> existing;
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
			using (var session = ravenDbRepository.OpenSessionForQuery)
			{
				var jurisdictionKey = enterprisePropertyAccounts.First().JurisdictionKey;
				var query = session.Query<PropertyAccountHashIndexRow, PropertyAccountHashIndex>()
					.Where(x => x.JurisdictionKey == jurisdictionKey)
					.ProjectInto<PropertyAccountHashIndexRow>();

				existing = session.GetAllFrom(query).ToDictionary(x => x.AccountNumber, x => x);
			}

			var loaded = new List<EnterprisePropertyAccount>();
			using (var session = ravenDbRepository.OpenSessionForUpdate)
			{
				string id = null;
				foreach (var enterprisePropertyAccount in enterprisePropertyAccounts)
				{
					if (selector?.Invoke(enterprisePropertyAccount) == false)
					{
						continue;
					}
					loaded.Add(enterprisePropertyAccount);
					if (existing.TryGetValue(enterprisePropertyAccount.AccountNumber, out var existingAccount) &&
						enterprisePropertyAccount.Hash == existingAccount.Hash &&
						enterprisePropertyAccount.HoldsHash == existingAccount.HoldsHash &&
						enterprisePropertyAccount.HistoryHash == existingAccount.HistoryHash)
					{
						continue;
					}
					session.Store(enterprisePropertyAccount);
					id = enterprisePropertyAccount.Id;
				}
				if (!(id is null))
				{
					session.SaveChanges("set up data for test");
				}
			}

			// wait for changes to be reflected in the index
			loaded.Count.ShouldBeGreaterThan(0, "No matching data");
			var loadedAccounts = loaded.Select(x => x.AccountNumber).ToList();
			return loadedAccounts;
		}

        public static void SetUpDependentObjects(IEnumerable<PropertyAccount> propertyAccounts, params string[] nonClientSubjurisdictionKeys)
		{
			var repository = IoCUtility.GetInstance<IRepository>();
			var mediator = IoCUtility.GetInstance<IMediator>();
			var saveService = IoCUtility.GetInstance<ISaveService>();
			var jurisdictionSubjurisdictionKeys = new Dictionary<string,HashSet<string>>();
			var holdKeys = new HashSet<string>();

			foreach (var propertyAccount in propertyAccounts)
			{
				var jurisdictionKey = propertyAccount.JurisdictionKey;
				GetOrCreateJurisdiction(repository, jurisdictionKey, mediator);
				if (!jurisdictionSubjurisdictionKeys.TryGetValue(jurisdictionKey, out var subjurisdictionKeys))
				{
					subjurisdictionKeys = new HashSet<string>();
					jurisdictionSubjurisdictionKeys.Add(jurisdictionKey, subjurisdictionKeys);
				}
				foreach (var subjurisdictionKey in propertyAccount.TaxRecords.Select(x => x.SubjurisdictionKey).Distinct())
				{
					subjurisdictionKeys.Add(subjurisdictionKey);
				}

				foreach (var hold in propertyAccount.Holds)
				{
					holdKeys.Add(hold.HoldKey);
				}
			}
			var jurisdictionCache = mediator.GetJurisdictionCache();
			foreach (var kvp in jurisdictionSubjurisdictionKeys)
			{
				var jurisdiction = jurisdictionCache.Get(kvp.Key);
				foreach (var subjurisdictionKey in kvp.Value)
				{
					var subjurisdiction = repository.TryGet(new GetObjectByKey<Subjurisdiction>(subjurisdictionKey));
					if (subjurisdiction is null)
					{
						subjurisdiction =Subcutaneous.TestObjects.GetNewSubjurisdiction(new SubjurisdictionKey(subjurisdictionKey).SubjurisdictionCode, jurisdiction);
						jurisdiction.Subjurisdictions.Add(subjurisdiction);
						var alert = saveService.Save(subjurisdiction);
						if (!alert.IsSuccess())
						{
							Assert.Fail(alert.Text);
						}
					}
					if (!nonClientSubjurisdictionKeys.Contains(subjurisdictionKey))
					{
						subjurisdiction.IsClient = true;
						subjurisdiction.IsSelectForProcessing = true;
						repository.Save(subjurisdiction);
					}
				}
			}

			foreach (var holdKey in holdKeys)
			{
				var hold = repository.TryGet(new GetObjectByKey<Hold>(holdKey));
				if (hold is null)
				{
					hold = new Hold
					{
						Name = holdKey,
                        Key = holdKey
					};
					var alert = saveService.Save(hold);
					if (!alert.IsSuccess())
					{
						Assert.Fail(alert.Text);
					}
				}
			}
		}

		private static void GetOrCreateJurisdiction(IRepository repository, string jurisdictionKey, IMediator mediator)
		{
			var jurisdiction = repository.TryGet(new GetObjectByKey<Jurisdiction>(jurisdictionKey));
			if (jurisdiction is null)
			{
				jurisdiction =Subcutaneous.TestObjects.GetOrCreateJurisdiction();
				jurisdiction.JurisdictionCode = jurisdictionKey;
				var alert = mediator.SaveToSqlServer(jurisdiction);
				if (!alert.IsSuccess())
				{
					Assert.Fail(alert.Text);
				}
			}
		}
	}
}