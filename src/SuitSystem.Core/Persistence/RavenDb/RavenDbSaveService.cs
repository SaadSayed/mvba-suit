using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
//using System.Linq;
using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore.ApplicationConfiguration;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public interface IRavenDbSaveService
	{
		void Delete<T>(string id) where T : IHaveStringId;

		void Delete<T>([NotNull] T entity) where T : IHaveStringId;

		void Delete<T>(IEnumerable<string> idList) where T : IHaveStringId;

		void Save<T>([NotNull] T entity, bool waitForIndexesAfterSave=true) where T : IHaveStringId;
	}

	[UsedImplicitly]
	public class RavenDbSaveService : IRavenDbSaveService
	{
		private readonly IRavenDocumentStoreInitializer _ravenDocumentStoreInitializer;
		private static readonly ILog impactMessagesLogger = LogManager.GetLogger(ChatImpactMessagesAppender.ConfigLabel);

		private static bool? _checkRavenPropertyAccountsForTaxes;
		private readonly IApplicationConfigurationSettingProvider _applicationConfigurationSettingProvider;
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public RavenDbSaveService(
			IRavenDocumentStoreInitializer ravenDocumentStoreInitializer,
			IApplicationConfigurationSettingProvider applicationConfigurationSettingProvider,
			IMediator mediator)
		{
			_ravenDocumentStoreInitializer = ravenDocumentStoreInitializer;
			_applicationConfigurationSettingProvider = applicationConfigurationSettingProvider;
			_mediator = mediator;
		}

		private DocumentSessionUpdateWrapper OpenSessionForUpdate(bool waitForIndexesAfterSave=true)
		{
			var documentStore = _ravenDocumentStoreInitializer.Initialize();
			var updateSession = new DocumentSessionUpdateWrapper(documentStore.OpenSession());
			if (waitForIndexesAfterSave)
			{
				updateSession.Advanced.WaitForIndexesAfterSaveChanges();
			}

			return updateSession;
		}

		public void Save<T>(T entity, bool waitForIndexesAfterSave=true) where T : IHaveStringId
		{
			UpdateEnterprisePropertyAccountBTotalsBucket(entity);
			ConvertDatesToUtc(entity);
			if (CheckRavenPropertyAccountsForTaxes)
			{
				if (entity is EnterprisePropertyAccount epa)
				{
					if (!epa.TaxRecords.Any())
					{
						var trace = Environment.NewLine + Environment.StackTrace;
						if (trace.Contains(nameof(Load2000AccountsAndWaitForIndex)))
						{
							trace = "via " + nameof(Load2000AccountsAndWaitForIndex);
						}
						else if (trace.Contains(nameof(GetEnterprisePropertyAccountsInOrder)))
						{
							trace = "via "+nameof(GetEnterprisePropertyAccountsInOrder);
						}
						else if (trace.Contains("SaveLegalStatusData"))
						{
							trace = "via UpdateAccountLegalStatusInfo.SaveLegalStatusData()";
						}	
						else if (trace.Contains("DeleteAccountTaxRecordsByYear"))
						{
							trace = "via DeleteAccountTaxRecordsByYear";
						}

						impactMessagesLogger.Warn("There are no taxes on property account\t" + epa.EnterprisePropertyAccountId + "\t" + trace);
					}
				}
			}
			using (var session = OpenSessionForUpdate(waitForIndexesAfterSave))
			{
				session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));
				session.Store(entity);
				session.SaveChanges("save a "+typeof(T));
			}
		}

		private void UpdateEnterprisePropertyAccountBTotalsBucket<T>(T entity)
			where T : IHaveStringId
		{
			if (!(entity is EnterprisePropertyAccount epa))
			{
				return;
			}

			var jurisdiction = _mediator.TryGetJurisdiction(epa.JurisdictionKey);
			// ReSharper disable once ConditionIsAlwaysTrueOrFalse
			if (jurisdiction is null)
			{
				return; // unit test
			}

			if (jurisdiction.BTotalPriorities.Count == 0)
			{
				return; // unit test
			}
			var bTotalsBucketsByPriority = jurisdiction.BTotalPriorities.OrderBy(x => x.DisplayOrderNumber).Select(x => x.BTotalsBucketType).ToList();
			var bTotalsBucketType = bTotalsBucketsByPriority.FirstOrDefault(x => x.IsMatch(epa))??BTotalsBucketType.Default;
			epa.BTotalsBucket = bTotalsBucketType.Key;
		}

        private static readonly ConcurrentDictionary<Type, IReadOnlyList<PropertyInfo>> CachedProperties = new ConcurrentDictionary<Type, IReadOnlyList<PropertyInfo>>();


        private void ConvertDatesToUtc(object root)
		{
            if (root is null) return;
            var stack = new Stack<object>();
            stack.Push(root);
            
            while (stack.Count > 0)
            {
                var current = stack.Pop();
                var type = current.GetType();
                // Get or add the relevant properties for the current type
                var propertiesToProcess = CachedProperties.GetOrAdd(type, t =>
                {
                    return t.GetProperties()
                        .Where(p =>
                            p.PropertyType == typeof(DateTime) ||
                            Nullable.GetUnderlyingType(p.PropertyType) == typeof(DateTime) ||
                            (p.PropertyType.Namespace != null && p.PropertyType.Namespace.StartsWith("SuitSystem")) || // *** do not replace != with is check here
                            p.PropertyType.GetInterface(nameof(IEnumerable)) != null // *** do not replace != with is check here
                        )
                        .ToList();
                });

                foreach (var property in propertiesToProcess)
                {
                    var propertyType = property.PropertyType;
                    var value = property.GetValue(current);
                    if (value is null)
                    {
                        continue;
                    }

                    if (propertyType == typeof(DateTime))
                    {
                        // have a datetime field
                        UpdateDateKind(current, property, value);
                        continue;
                    }

                    if (Nullable.GetUnderlyingType(propertyType) == typeof(DateTime))
                    {
                        // have a datetime? field
                        UpdateDateKind(current, property, value);
                        continue;
                    }

                    if (!(propertyType.Namespace is null) && propertyType.Namespace.StartsWith("SuitSystem"))
                    {
                        stack.Push(value);
                        continue;
                    }

                    if (propertyType.GetInterface(nameof(IEnumerable)) is null)
                    {
                        continue;
                    }

                    var list = (IEnumerable)value;
                    foreach (var item in list)
                    {
                        var listItemType = item.GetType();

                        // ReSharper disable once PossibleNullReferenceException
                        if (!listItemType.FullName.StartsWith("SuitSystem"))
                        {
                            continue;
                        }

                        stack.Push(item);
                    }
                }

                if (current is RavenSuitCase suit)
                {
                    HandleRavenSuitCaseDates(suit);
                }
            }
        }


        private void HandleRavenSuitCaseDates(RavenSuitCase suit)
        {
            foreach (var history in suit.CaseHistory)
            {
                history.CreateDate = ToUtc(history.CreateDate);
            }

            foreach (var citation in GetCitations(suit))
            {
                citation.CitationDate = citation.CitationDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                citation.IssueDate = citation.IssueDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                citation.OutcomeDate = citation.OutcomeDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                citation.ReturnDate = citation.ReturnDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            foreach (var tract in suit.GetActiveTracts())
            {
                foreach (var propertyAccount in tract.PropertyAccounts)
                {
                    foreach (var taxRecord in propertyAccount.TaxRecords)
                    {
                        taxRecord.DelinquencyDate = taxRecord.DelinquencyDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                    }
                }
            }
        }

        private void UpdateDateKind(object entity, PropertyInfo property, object value)
        {
            if (!property.CanWrite)
            {
                return;
            }

            var date = (DateTime)value;
            if (date.Kind == DateTimeKind.Utc)
            {
                return;
            }

            var utcDate = ToUtc(date);
            property.SetValue(entity, utcDate);
        }

        private static DateTime ToUtc(DateTime dt)
            => dt.Kind == DateTimeKind.Utc ? dt : dt.ToUniversalTime();

        [NotNull]
        private IEnumerable<RavenSuitCaseDefendantCitation> GetCitations(RavenSuitCase ravenSuitCase)
        {
            var defendants = _mediator.Send(new GetSuitCaseDefendantsOrderedByDisplayOrderNumber.Request(ravenSuitCase)).Result;
            return defendants
                .SelectMany(x => x.CitationHistory)
                .Where(x => x.CitationDate.HasValue)
                .Select(x =>
                {
                    var defendant = defendants.First(y => y.DefendantId == x.DefendantId);
                    var citation = new RavenSuitCaseDefendantCitation
                    {
                        CitationId = x.CitationId,
                        CitationDate = x.CitationDate,
                        IssueDate = x.IssueDate,
                        Outcome = x.Outcome,
                        OutcomeDate = x.OutcomeDate,
                        ReturnDate = x.ReturnDate,
                        DefendantId = x.DefendantId,
                        DefendantName = defendant.Name,
                        DefendantDescriptionWithCapacity = defendant.DefendantDescriptionWithCapacity
                    };
                    return citation;
                })
                .Distinct()
                .ToArray();
        }
        private bool CheckRavenPropertyAccountsForTaxes
		{
			get
			{
				if (_checkRavenPropertyAccountsForTaxes is null)
				{
					_checkRavenPropertyAccountsForTaxes = _applicationConfigurationSettingProvider.GetSettingAsBool("CheckRavenPropertyAccountsForTaxes");
				}
				return _checkRavenPropertyAccountsForTaxes.Value;
			}
		}

		public void Delete<T>(string id) where T : IHaveStringId
		{
			using (var session = OpenSessionForUpdate())
			{
                session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));
				var dbId = id.ToFullyQualifiedRavenDbId<T>();
				session.Delete<T>(dbId);
				session.SaveChanges("delete "+dbId);
			}
		}

		public void Delete<T>(IEnumerable<string> idList) where T : IHaveStringId
		{
			using (var session = OpenSessionForUpdate())
			{
                session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));
                var deletedIds = new List<string>();
				foreach (var id in idList)
				{
					var dbId = id.ToFullyQualifiedRavenDbId<T>();
					session.Delete<T>(dbId);
                    deletedIds.Add(id);
				}
				session.SaveChanges("delete " + deletedIds.CombineAsEnglishSentence());
			}
		}

		public void Delete<T>(T entity) where T : IHaveStringId
		{
			Delete<T>(entity.Id);
		}
	}
}