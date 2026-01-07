using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

using JetBrains.Annotations;

using Raven.Client.Documents;
using Raven.Client.Documents.Indexes;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Operations;
using Raven.Client.Documents.Session;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence.RavenDb.AggregateRootConverters;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public interface IRavenDbRepository
	{
		DocumentSessionQueryWrapper OpenSessionForQuery { get; }
		DocumentSessionUpdateWrapper OpenSessionForUpdate { get; }
        IRavenQueryable<T> Query<T, TIndex>(DocumentSessionQueryWrapper querySession) where TIndex : AbstractIndexCreationTask, new();
        IRavenQueryable<T> Query<T>(DocumentSessionQueryWrapper querySession);
		[CanBeNull]
        T Get<T>(int id) where T : class, IHaveStringId;
		[CanBeNull]
        T Get<T>([NotNull] string id) where T : class, IHaveStringId;
		[CanBeNull]
        T Get<T>([NotNull] RavenControlNumber ravenControlNumber) where T : class, IHaveStringId;

		bool Exists<T>(string id) where T : class, IHaveStringId;
	}

	[UsedImplicitly]
	public class RavenDbRepository : IRavenDbRepository
	{
		private readonly IRavenDocumentStoreInitializer _ravenDocumentStoreInitializer;
		private readonly IAggregateRootConverter[] _aggregateRootConverters;

		[DebuggerStepThrough]
		public RavenDbRepository(
			IRavenDocumentStoreInitializer ravenDocumentStoreInitializer,
			IEnumerable<IAggregateRootConverter> aggregateRootConverters)
		{
			_ravenDocumentStoreInitializer = ravenDocumentStoreInitializer;
			_aggregateRootConverters = aggregateRootConverters.ToArray();
		}

		private IDocumentStore DocumentStore => _ravenDocumentStoreInitializer.Initialize();

		public DocumentSessionQueryWrapper OpenSessionForQuery
		{
			get
			{
			    var documentStore = DocumentStore;
			    return new DocumentSessionQueryWrapper(documentStore.OpenSession());
			}
		}

		public DocumentSessionUpdateWrapper OpenSessionForUpdate
		{
			get
			{
			    var documentStore = DocumentStore;
			    var updateSession = new DocumentSessionUpdateWrapper(documentStore.OpenSession());
			    updateSession.Advanced.WaitForIndexesAfterSaveChanges();
				return updateSession;
			}
		}

        public IRavenQueryable<T> Query<T, TIndex>(DocumentSessionQueryWrapper querySession) where TIndex : AbstractIndexCreationTask, new()
        {
            return querySession.Query<T, TIndex>();
        }

	    public IRavenQueryable<T> Query<T>(DocumentSessionQueryWrapper querySession)
	    {
            return querySession.Query<T>();
	    }

		public T Get<T>(int id) where T : class, IHaveStringId
		{
			using (var session = OpenSessionForQuery)
			{
				var item = session.Load<T>(id);
				if (!(item is null))
				{
					return item;
				}
				var converter = _aggregateRootConverters.FirstOrDefault(x => x.IsMatch(typeof(T)));
                return (T)converter?.Get(id);
			}
		}

		public T Get<T>(string id) where T : class, IHaveStringId
		{
			using (var session = DocumentStore.OpenSession(new SessionOptions
			{
				NoCaching = true
			}))
			{
				var item = session.Load<T>(id.ToFullyQualifiedRavenDbId<T>());
				return item;
			}
		}

		public T Get<T>(RavenControlNumber ravenControlNumber) where T : class, IHaveStringId
		{
			if (ravenControlNumber is null || !ravenControlNumber.HasControlNumber)
			{
				throw new ArgumentNullException(nameof(ravenControlNumber));
			}
			using (var session = DocumentStore.OpenSession(new SessionOptions
			{
				NoCaching = true
			}))
			{
				var item = session.Load<T>(ravenControlNumber.ControlNumber.ToFullyQualifiedRavenDbId<T>());
				return item;
			}
		}

		public bool Exists<T>(string id) where T : class, IHaveStringId
		{
			id = id.ToFullyQualifiedRavenDbId<T>();
			using (var session = OpenSessionForQuery)
			{
				var exists = session.Advanced.Exists(id);
				return exists;
			}
		}

		public static void WaitForNonStaleIndexes(int maxStaleIndexes=1, int maxSecondsToWait = 30)
		{
			if (maxStaleIndexes < 0)
			{
				maxStaleIndexes = 1;
			}
			var stopwatch = new Stopwatch();
			stopwatch.Start();
			int numStaleIndexes;
			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
			do
			{
				using (var session = ravenDbRepository.OpenSessionForQuery)
				{
					var stats = session.Advanced.DocumentStore.Maintenance.Send(new GetStatisticsOperation());
					numStaleIndexes = stats.StaleIndexes.Length;
				}
				if (numStaleIndexes > maxStaleIndexes)
				{
					new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1));
				}
			} while (numStaleIndexes > maxStaleIndexes && stopwatch.Elapsed.TotalSeconds < maxSecondsToWait);
		}
	}
}