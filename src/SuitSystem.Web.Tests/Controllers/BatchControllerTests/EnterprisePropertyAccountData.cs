using System;
using System.Collections.Generic;
using System.Linq;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Web.Tests.Service.SubstantialAccountService;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Controllers.BatchControllerTests
{
    public static class EnterprisePropertyAccountData
    {
        public static IList<PropertyAccount> Populate(string fileName = "BowieDataload.data")
        {
            var toEnterprisePropertyAccountConverter = IoCUtility.GetInstance<ConvertToEnterprisePropertyAccount>();
            var propertyAccounts = DataSetUp.LoadFileRaw(fileName);
            var mediator = IoCUtility.GetInstance<IMediator>();

            var jurisdictionKeys = propertyAccounts.Select(x => x.JurisdictionKey).Distinct().ToList();
            foreach (var jurisdictionKey in jurisdictionKeys)
            {
                DeleteAllDataForThisJurisdiction(jurisdictionKey);

                EnsureJurisdictionExists(jurisdictionKey, propertyAccounts);
            }

            var holdCache = mediator.GetHoldCache();
            EnsureHoldsExist(propertyAccounts, holdCache);
            var subjurisdictionCache = mediator.GetSubjurisdictionCache();

            var enterprisePropertyAccounts = propertyAccounts
                .Select(x => toEnterprisePropertyAccountConverter.Convert(x, subjurisdictionCache))
                .Select(x => x.Item1)
                .ToList();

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
                var dataload = new Dataload
                {
                    Key = jurisdiction.DataLoadKey,
                    FileName = jurisdictionKey+"_mapout.txt",
                    FileDate = new DateTime(nowYear, 6, 17)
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
                        var lastYearTaxRecords = enterprisePropertyAccount.TaxRecords.Where(x => x.TaxYear == lastYearOfData - 1).ToList();
                        foreach (var taxRecord in lastYearTaxRecords)
                        {
                            taxRecord.TaxYear = nowYear - 1;
                        }
                    }
                    session.Store(enterprisePropertyAccount);
                }
                session.SaveChanges("add test data from " + fileName);
            }

            // File.AppendAllText(PathUtility.FindFileInDirectory("web.config", "SuitSystem.Web"), Environment.NewLine);
            return propertyAccounts;
        }

        private static void EnsureHoldsExist(List<PropertyAccount> propertyAccounts, HoldCache holdCache)
        {
            var holdKeys = propertyAccounts
                .SelectMany(x => x.Holds)
                .Select(x => x.HoldKey)
                .Distinct()
                .ToList();
            foreach (var key in holdKeys)
            {
                TestObjects.GetOrCreateHold(key);
            }
        }

        private static void EnsureJurisdictionExists(string jurisdictionKey, List<PropertyAccount> propertyAccounts)
        {
            var jurisdiction = Subcutaneous.Wrappers.Subcutaneous.Repository.TryGet(new GetObjectByKey<SuitSystem.Core.Domain.Jurisdiction>(jurisdictionKey));
            if (jurisdiction is null)
            {
                string jurisdictionName = null;
                string countyName = null;
                switch (jurisdictionKey)
                {
                    case "L018":
                        jurisdictionName = "Bosque County";
                        countyName = "Bosque";
                        break;
                    case "L019C2":
                        jurisdictionName = "Bowie County";
                        countyName = "Bowie";
                        break;
                    default:
                        Assert.Fail("Need switch option for jurisdiction name of " + jurisdictionKey);
                        break;
                }

                jurisdiction = TestObjects.GetOrCreateJurisdiction(jurisdictionKey, jurisdictionName);
                var county = TestObjects.GetOrCreateCounty(countyName);
                county.CollectableJurisdictions.Add(jurisdiction);
                jurisdiction.FilingCounties.Add(county);
            }

            // ensure subjurisdictions exist
            var existingJurisdictionSubjurisdictions = jurisdiction.Subjurisdictions.Select(x => x.Key).ToHashSet();
            var subjurisdictionKeys = propertyAccounts
                .Where(x => x.JurisdictionKey == jurisdictionKey)
                .SelectMany(x => x.TaxRecords)
                .Select(x => x.SubjurisdictionKey)
                .Distinct()
                .ToList();
            foreach (var key in subjurisdictionKeys)
            {
                if (existingJurisdictionSubjurisdictions.Contains(key))
                {
                    continue;
                }

                TestObjects.GetNewSubjurisdiction(key, jurisdiction);
            }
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
#pragma warning disable CS0168 // Variable is declared but never used
                    catch (InvalidOperationException exception)
#pragma warning restore CS0168 // Variable is declared but never used
                    {
                        // EnterprisePropertyAccount is not associated with the session,
                        // cannot delete unknown entity instance
                    }
                }
                session.SaveChanges("delete test data for jurisdiction " + jurisdictionKey);
            }
        }
    }
}