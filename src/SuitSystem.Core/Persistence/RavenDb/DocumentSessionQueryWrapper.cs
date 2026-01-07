using System;
using System.Collections.Generic;
using System.Linq;

using Raven.Client.Documents.Indexes;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Session;
using Raven.Client.Documents.Session.Loaders;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class DocumentSessionQueryWrapper : IDisposable
	{
		private readonly IDocumentSession _documentSession;
        private bool _disposed;

        [System.Diagnostics.DebuggerStepThrough]
		public DocumentSessionQueryWrapper(
			IDocumentSession documentSession)
		{
			_documentSession = documentSession;
		}

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this); // Prevent finalizer from running
        }
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }
            if (disposing)
            {
                // Dispose managed resources
                _documentSession?.Dispose();
            }
            _disposed = true;
        }
        ~DocumentSessionQueryWrapper()
        {
            Dispose(false);
        }

        public ILoaderWithInclude<object> Include(string path)
		{
			return _documentSession.Include(path);
		}
		
		public T Load<T>(string id)
			where T : class, IHaveStringId
		{
			id = id.ToFullyQualifiedRavenDbId<T>();
            var item = _documentSession.Load<T>(id);
            if (item is IHaveLoadedFromRavenDb epa)
            {
                epa.IsLoadedFromRavenDb = true;
            }
            return item;
		}
		
		public Dictionary<string,T> Load<T>(IEnumerable<string> ids)
			where T : IHaveStringId
		{
			var fixedIds = ids.Select(x=>x.ToFullyQualifiedRavenDbId<T>()).ToList();
            var dictionary = _documentSession.Load<T>(fixedIds);
            foreach (var item in dictionary.Values)
            {
                if (item is IHaveLoadedFromRavenDb epa)
                {
                    epa.IsLoadedFromRavenDb = true;
                }
            }
            return dictionary;
		}
		
		public T Load<T>(ValueType id) 
            where T: class
        {
            var item = _documentSession.Load<T>(id.ToString().ToFullyQualifiedRavenDbId<T>());
            if (item is IHaveLoadedFromRavenDb epa)
            {
                epa.IsLoadedFromRavenDb = true;
            }
            return item;
        }

        public IRavenQueryable<T> QueryMapReduce<T, TIndex>()
            where TIndex : AbstractGenericIndexCreationTask<T>, new()
        {
            return _documentSession.Query<T, TIndex>();
        }

        public IRavenQueryable<T> Query<T>(string indexName, bool isMapReduce = false)
		{
			return _documentSession.Query<T>(indexName, null, isMapReduce);
		}
		
		public IRavenQueryable<T> Query<T>()
		{
			return _documentSession.Query<T>();
		}
		
		public IRavenQueryable<T> Query<T, TIndexCreator>()
			where TIndexCreator : AbstractIndexCreationTask, new()
		{
            if (EnvironmentExtensions.IsProductionServer())
            {
                return _documentSession.Query<T, TIndexCreator>();
            }

            var index = new TIndexCreator();
            if (index.IsMapReduce)
            {
                // verify that T is the stored type
                if (!(index is AbstractGenericIndexCreationTask<T>))
                {
                    throw new ArgumentException("Use the stored type when querying map-reduce indexes, otherwise you will get null fields.");
                }
            }
            return _documentSession.Query<T, TIndexCreator>();
		}

		public IAdvancedSessionOperations Advanced => _documentSession.Advanced;

		public IEnumerable<T> GetAllFrom<T>(IQueryable<T> query, uint maxResultsToReturn = int.MaxValue)
		{
			var count = 0;
			using (var enumerator = _documentSession.Advanced.Stream(query))
			{
				while (enumerator.MoveNext())
				{
					if (count == maxResultsToReturn)
					{
						yield break;
					}
					// ReSharper disable once PossibleNullReferenceException
					var item = enumerator.Current.Document;
                    if (item is IHaveLoadedFromRavenDb epa)
                    {
                        epa.IsLoadedFromRavenDb = true;
                    }
                    yield return item;
					count++;
				}
			}
		}
	}
}