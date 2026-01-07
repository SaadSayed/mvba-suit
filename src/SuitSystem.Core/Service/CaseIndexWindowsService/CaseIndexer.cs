using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using NHibernate;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Converters;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters;
using SuitSystem.Core.Utilities;

namespace SuitSystem.Core.Service.CaseIndexWindowsService
{
	public interface ICaseIndexer
	{
		void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames);
		void UpdateIndex(IReadOnlyList<DomainEntity> item);
        bool TryGetUpdater(DomainEntity entity, out IRavenDbUpdater updater);

    }

	[UsedImplicitly]
	public class CaseIndexer : ICaseIndexer
	{
		private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
		private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
		private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);

		private readonly IRavenDbUpdater[] _updaters;

		[DebuggerStepThrough]
		public CaseIndexer(
			IEnumerable<IRavenDbUpdater> updaters)
		{
			_updaters = updaters.ToArray();
		}

		public void UpdateIndex(IReadOnlyList<DomainEntity> items)
		{
			var roots = new HashSet<DomainEntity>();
			foreach (var item in items)
			{
                if (!TryGetUpdater(item, out var updater))
                {
                    continue;
                }
				var aggregateRoot = updater.GetAggregateRoot(item);
				roots.Add(aggregateRoot);
			}

			var caseIds = roots.Where(x => x is Case)
				.Select( x => x.Id)
				.ToHashSet();
			if (caseIds.Count > 10)
			{
				ExportSuitsToRavenDb(caseIds);
				roots = roots.Where(x => !(x is Case)).ToHashSet();
            }

			foreach (var root in roots)
            {
                if (!TryGetUpdater(root, out var updater))
                {
                    continue;
                }
				try
				{
					updater.UpdateIndex(root);
				}
// #if DEBUG
// 				catch (NotImplementedException exception)
// 				{
// 					developerLogger.Error("Caught NotImplementedException updating RavenDb from the interceptor", exception);
// 				}
// #endif
				catch (LazyInitializationException exception)
				{
					messageProcessorLogger.Warn("Caught LazyInitializationException updating RavenDb from the interceptor", exception);
				}

				catch (Exception exception)
				{
					developerLogger.Error("Caught exception updating RavenDb from the interceptor", exception);
				}
			}
		}

		public void DeleteFromIndex(DomainEntity entity, object[] state, string[] propertyNames)
		{
            if (!TryGetUpdater(entity, out var updater))
            {
                return;
            }

			try
			{
				updater.DeleteFromIndex(entity, state, propertyNames);
			}
			catch (Exception exception)
			{
				developerLogger.Error("Caught exception deleting entity from RavenDb from the interceptor", exception);
			}

		}

        private static readonly HashSet<Type> TypesThatDoNotHaveUpdaters = new HashSet<Type>();
        private readonly Dictionary<Type,IRavenDbUpdater> _typeToUpdater = new Dictionary<Type, IRavenDbUpdater>();
        public bool TryGetUpdater(DomainEntity entity, out IRavenDbUpdater updater)
        {
            updater = null;
            if (entity is null)
            {
                return false;
            }

            var type = entity.GetType();

            if (_typeToUpdater.TryGetValue(type, out updater))
            {
                return true;
            }
            if (TypesThatDoNotHaveUpdaters.Contains(type))
            {
                return false;
            }

            updater = _updaters.FirstOrDefault(x => x.IsMatch(entity));
            if (updater is null)
            {
                TypesThatDoNotHaveUpdaters.Add(type);
            }
            else
            {
                _typeToUpdater.Add(type, updater);
            }
            return !(updater is null);
        }

		public static Alert ExportBankruptciesToRavenDb(bool force = false)
		{
			var count = 0;
			var updatedCount = 0;
			var stopwatch = new Stopwatch();
			stopwatch.Start();
			try
			{
				var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(false);

				var repository = IoCUtility.With(unitOfWork).GetInstance<IRepository>();
				var documentStoreInitializer = IoCUtility.GetInstance<IRavenDocumentStoreInitializer>();
				var alert = documentStoreInitializer.CreateIndexes();
				if (!alert.IsSuccess())
				{
					return alert;
				}
				var caseConverter = IoCUtility.GetInstance<ConvertDomainBankruptcyCaseToRavenBankruptcyCase>();

				var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
				var caseIds = repository.GetAll<int>(@"
select id
from [bankruptcycase]
order by 
(
	SELECT max(v)
	FROM
	(
		VALUES
			(DateFiled),
			(CreateDate),
			(StatusDate),
			(SuitsLastChecked),
			(TaxesLastChecked)
	) AS value(v)
) desc
");
				var listOfCasesThatChanged = new List<string>();
				foreach (var caseSet in caseIds.InSetsOf(500).Select(x => repository.GetAll(new GetMultipleDomainEntitiesById<BankruptcyCase>(x.ToArray()))))
				{
					count += caseSet.Count;
					updatedCount += ExportBankruptciesToRavenDb(ravenDbRepository, caseSet, caseConverter, listOfCasesThatChanged, force, unitOfWork);
				}

				var logDir = PathUtility.SuitLogs;
				var logFile = Path.Combine(logDir, "_bankruptcies.exported." + DateTime.Now.DisplayAs_19760923_UNDERSCORE_211532() + ".txt");
				File.WriteAllLines(logFile, listOfCasesThatChanged);
			}
			catch (Exception exception)
			{
				aeridyAndDevLogger.Error("Caught exception while exporting bankruptcies to RavenDb", exception);
				return Alert.Failure(exception.Message, 500);
			}
			return Alert.Success("Successfully exported "+updatedCount+" changed bankruptcies of "+count+" total bankruptcies in "+stopwatch.Elapsed.ToPrettyFormat());
		}

		private static int ExportBankruptciesToRavenDb(IRavenDbRepository ravenDbRepository, IReadOnlyList<BankruptcyCase> caseSet, ConvertDomainBankruptcyCaseToRavenBankruptcyCase caseConverter, ICollection<string> listOfCasesThatChanged, bool force, IUnitOfWork unitOfWork = null)
		{
			var mediator = IoCUtility.GetInstance<IMediator>();

			Dictionary<int, int> existingHashes;
			using (var session = ravenDbRepository.OpenSessionForQuery)
			{
				var ids = caseSet.Select(x => x.Id.ToFullyQualifiedRavenDbId<RavenBankruptcyCase>()).ToList();
				var query = session.Query<BankruptcyCaseSearchIndex.BankruptcyHashIndexRow,BankruptcyCaseSearchIndex>()
					.Where(x=>x.Id.In(ids))
					.ProjectInto<BankruptcyCaseSearchIndex.BankruptcyHashIndexRow>();

				existingHashes = session.GetAllFrom(query)
					.ToDictionary(x => x.BankruptcyCaseId, x => x.Hash);
			}

			var changedCount = 0;
			using (var session = ravenDbRepository.OpenSessionForUpdate)
			{
				session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(10), throwOnTimeout: false);

				foreach (var @case in caseSet)
				{
					foreach (var tract in @case.BankruptcyTracts)
					{
						session.Store(mediator.Send(new ConvertDomainBankruptcyTractToRavenBankruptcyCaseTract.Request(tract)).Result);
					}

					var hasExistingHash = existingHashes.TryGetValue(@case.Id, out var existingHash);
					if (!force && hasExistingHash && existingHash == @case.Hash && existingHash != 0)
					{
						continue;
					}

					var converted = caseConverter.Convert(@case);
					var convertedHash = converted.Hash;
					if (force || existingHash != convertedHash || existingHash == 0 || @case.Hash == 0)
					{
						listOfCasesThatChanged.Add(@case.Id+"\t"+@case.CaseNumber);
						session.Store(converted);
						changedCount++;

						if (convertedHash != @case.Hash)
						{
							BankruptcyCaseChangedUpdater.UpdateBankruptcyCaseHashInSqlServer(@case.Id, convertedHash);
						}
					}
					if (!(unitOfWork is null))
					{
						FreeMemory(@case, unitOfWork);
					}
				}

				if (changedCount > 0)
				{
					session.SaveChanges("export bankruptcies to ravendb");
				}
			}

			return changedCount;
		}

		private static void FreeMemory(BankruptcyCase @case, IUnitOfWork unitOfWork)
		{
			foreach (var tract in @case.BankruptcyTracts)
			{
				foreach (var propertyAccount in tract.BankruptcyPropertyAccounts)
				{
					unitOfWork.TryEvict(propertyAccount);
				}
				unitOfWork.TryEvict(tract);
			}
			unitOfWork.TryEvict(@case);
		}

		public static Alert ForceExportSuitsWithRecentEFilingsToRavenDb()
		{
			var repository = IoCUtility.GetInstance<IRepository>();

			var query = @" select c.Id
								 from EFileTexasCaseFilingEnvelope e
								   join [Case] c
									 on e.Case_id = c.Id
								 where DateSent > '" + DateTime.Now.AddDays(-30).ToShortDateString() + @"'
                                 group by c.Id, c.Hash, c.ControlNumber
								 order by max(dateQueued) desc";

			var caseIds = repository.GetAll<int>(query);
			return ExportSuits(caseIds, "e-Filings");
		}

		public static Alert ExportSuitsToRavenDb()
		{
			var repository = IoCUtility.GetInstance<IRepository>();
			const string query = @" select id
								from [case] c
								order by 
								(
									SELECT max(v) 
									FROM 
									(
										VALUES 
											(DateCreated), 
											(FileDate), 
											(LatestPetitionAmendFileDate), 
											(JudgmentDate), 
											(BankruptciesLastChecked), 
											(TaxesLastChecked), 
											(LatestInterventionAmendFileDate)
									) AS value(v)
								) desc";
			var caseIds = repository.GetAll<int>(query);
			return ExportSuits(caseIds, "suits");
		}

		public static Alert ExportZeroHashSuitsToRavenDb()
		{
			var repository = IoCUtility.GetInstance<IRepository>();
			const string query = @" select id 
						            from [case] c
                                    where Hash = 0 ";
			var caseIds = repository.GetAll<int>(query);
			return ExportSuits(caseIds, "suits");
		}

        public static Alert ExportSuits(IEnumerable<int> caseIds, string typeOfExport)
        {
            var count = 0;
            var changedSuitCount = 0;
            var deletedTractCount = 0;
            var deletedDefendantCount = 0;
            var stopwatch = new Stopwatch();
            stopwatch.Start();

            try
            {
                var documentStoreInitializer = IoCUtility.GetInstance<IRavenDocumentStoreInitializer>();
                var alert = documentStoreInitializer.CreateIndexes();
                if (!alert.IsSuccess())
                {
                    return alert;
                }

                var listOfCasesThatChanged = new List<string>();
                var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
                foreach (var caseIdSet in caseIds.InSetsOf(250).Select(x => x))
                {
                    count += caseIdSet.Count;
                    var result = ExportSuitsToRavenDb(caseIdSet, listOfCasesThatChanged);
                    changedSuitCount += result.Item1;
                    deletedTractCount += result.Item2;
                    deletedDefendantCount += result.Item3;

                    // This code is required to keep the Export Suits from the Dashboard
                    // from causing the server to run out of memory.
                    unitOfWork.CurrentSession.Clear();
                }
                var logDir = PathUtility.SuitLogs;
                var logFile = Path.Combine(logDir, "_suits.exported." + DateTime.Now.DisplayAs_19760923_UNDERSCORE_211532() + ".txt");
                File.WriteAllLines(logFile, listOfCasesThatChanged);
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error($"Caught exception while exporting {typeOfExport} to RavenDb", exception);
                return Alert.Failure(exception.Message, 500);
            }
            return Alert.Success("Successfully exported " + changedSuitCount + " changed suits of " + count + ", deleted " + deletedTractCount + " orphaned tracts and " + deletedDefendantCount + " defendants from RavenDB in " + stopwatch.Elapsed.ToPrettyFormat());
        }

        private static Tuple<int,int,int> ExportSuitsToRavenDb(IReadOnlyCollection<int> caseIds, ICollection<string> listOfCasesThatChanged = null)
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();

			var tractSet = mediator.Send(new GetSuitCaseTractsEagerly.Request(caseIds)).Result.ToList();
            var deletedTractCount = 0;
            {
                var tractIdsInSqlServer = tractSet.Select(x => x.Id).ToHashSet();
            
                using (var updateSession = ravenDbRepository.OpenSessionForUpdate)
                {
                    updateSession.Advanced.WaitForIndexesAfterSaveChanges(throwOnTimeout: false);
                    using (var querySession = ravenDbRepository.OpenSessionForQuery)
                    {
                        var query = ravenDbRepository.Query<RavenSuitCaseTract, SuitCaseTractSearchIndex>(querySession)
                            .Where(x => x.SuitCaseId.In(caseIds));
                        foreach (var tract in querySession.GetAllFrom(query))
                        {
                            if (tractIdsInSqlServer.Contains(tract.TractId))
                            {
                                continue;
                            }
                            updateSession.Delete(tract);
                            deletedTractCount++;
                        }
                    }
                
                    updateSession.SaveChanges("delete suit tracts that are only in raven");
                }
            }

            var defendantSet = mediator.Send(new GetSuitCaseDefendantsEagerly.Request(caseIds)).Result.ToList();
            var deletedDefendantCount = 0;
            {
                var defendantIdsInSqlServer = defendantSet.Select(x => x.Id).ToHashSet();
                using (var updateSession = ravenDbRepository.OpenSessionForUpdate)
                {
                    updateSession.Advanced.WaitForIndexesAfterSaveChanges(throwOnTimeout: false);
                    using (var querySession = ravenDbRepository.OpenSessionForQuery)
                    {
                        var query = ravenDbRepository.Query<RavenSuitCaseDefendant, SuitCaseDefendantSearchIndex>(querySession)
                            .Where(x => x.SuitCaseId.In(caseIds));
                        foreach (var defendant in querySession.GetAllFrom(query))
                        {
                            if (defendantIdsInSqlServer.Contains(defendant.DefendantId))
                            {
                                continue;
                            }
                            updateSession.Delete(defendant);
                            deletedDefendantCount++;
                        }
                    }
                    updateSession.SaveChanges("delete suit defendants that are only in raven");
                }
            }

            var caseSet = mediator.Send(new GetSuitCasesEagerly.Request(caseIds)).Result.ToList();
            var partySet = mediator.Send(new GetSuitCasePartiesEagerly.Request(caseIds)).Result.ToList();
			var eFileEnvelopeSet = mediator.Send(new GetSuitCaseEFileEnvelopesEagerly.Request(caseIds)).Result.ToList();
			var answerSet = mediator.Send(new GetSuitCaseAnswersEagerly.Request(caseIds)).Result.ToList();

			var changedSuitCount = 0;
			using (var session = ravenDbRepository.OpenSessionForUpdate)
			{
				session.Advanced.WaitForIndexesAfterSaveChanges(throwOnTimeout: false);

				foreach (var @case in caseSet)
				{
					var parties = partySet.Where(x => x.Case.Id == @case.Id).Select(x => x).ToList();
					var tracts = tractSet.Where(x => x.Case.Id == @case.Id).Select(x => x).ToList();
					var defendants = defendantSet.Where(x => x.Case.Id == @case.Id).Select(x => x).ToList();
					var eFileEnvelopes = eFileEnvelopeSet.Where( x => x.Case.Id == @case.Id).Select(x => x).ToList();
					var answers = answerSet.Where(x => x.Case.Id == @case.Id).Select(x => x).ToList();
					var converted = mediator.ToRavenSuitCase(@case, parties, tracts, defendants, eFileEnvelopes, answers);
					listOfCasesThatChanged?.Add($"{@case.Id}, {@case.ControlNumber}");

					// Uncomment this section to dump the cases from Sql Server and RavenDb that do not match.
					// You will also need to uncomment the Get method below.

					// var ravenSuitCase = Get(converted.Id, ravenDbRepository);
					// if (!(ravenSuitCase is null) && ravenSuitCase.Hash != converted.Hash)
					// {
					// 	JsonReaderWriter.SerializeToFile(ravenSuitCase, @"c:\temp\logs\" + converted.ControlNumber + ".original."+ravenSuitCase.Hash+".json");
					// 	JsonReaderWriter.SerializeToFile(converted, @"c:\temp\logs\" + converted.ControlNumber + ".new."+converted.Hash+".json");
					// }

					session.Store(converted);
					changedSuitCount++;

					foreach (var defendant in defendants)
					{
						session.Store(mediator.Send(new ConvertDomainDefendantToRavenSuitCaseDefendant.Request(defendant)).Result);
					}

					foreach (var tract in tracts)
					{
						session.Store(mediator.Send(new ConvertDomainTractToRavenSuitCaseTract.Request(tract)).Result);
					}
				}

				if (changedSuitCount > 0)
				{
					session.SaveChanges("export suits to ravendb");
				}
			}

			return new Tuple<int, int, int>(changedSuitCount, deletedTractCount, deletedDefendantCount);
		}

		// Uncomment this method if you need to dump the json files for testing.

		// private static RavenSuitCase Get(string caseId, IRavenDbRepository _ravenDbRepository)
		// {
		// 	using (var session = _ravenDbRepository.OpenSessionForQuery)
		// 	{
		// 		var fullyQualifiedRavenDbId = caseId.ToFullyQualifiedRavenDbId<RavenSuitCase>();
		//
		// 		var epa = session
		// 			.Query<RavenSuitCase>(nameof(SuitCaseSearchIndex))
		// 			.Customize(x => x.NoCaching())
		// 			.Customize(x => x.WaitForNonStaleResults())
		// 			.FirstOrDefault(x => x.Id == fullyQualifiedRavenDbId);
		// 		return epa;
		// 	}
		// }

	}
}