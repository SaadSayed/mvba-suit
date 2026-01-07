using System;

using log4net;

using Raven.Client.Documents.Operations.Indexes;
using Raven.Client.Documents.Session;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class DocumentSessionUpdateWrapper : IDisposable
	{
		private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

		private readonly IDocumentSession _documentSession;
        private bool _disposed;

        [System.Diagnostics.DebuggerStepThrough]
		public DocumentSessionUpdateWrapper(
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
        ~DocumentSessionUpdateWrapper()
        {
            Dispose(false);
        }

        public void Delete<T>(T entity)
			where T : IHaveStringId
		{
			_documentSession.Delete(entity.Id.ToFullyQualifiedRavenDbId<T>());
		}
		
		public void Delete<T>(string id)
			where T : IHaveStringId
		{
			id = id.ToFullyQualifiedRavenDbId<T>();
			_documentSession.Delete(id);
		}

		public void DeleteIndex(string indexName)
		{
			Advanced.DocumentStore.Maintenance.Send(new DeleteIndexOperation(indexName));
		}
		
		public void SaveChanges(string activityDescription)
		{
			try
			{
				_documentSession.SaveChanges();
			}
			catch (TimeoutException e)
			{
				aeridyAndDevLogger.Error("Timed out updating RavenDB while trying to: "+ activityDescription, e);
			}
		}
		
		public void Store<T>(T entity)
			where T : IHaveStringId
		{
			_documentSession.Store(entity);
		}
		
		public void Store(object entity, string id)
		{
			_documentSession.Store(entity, id);
		}

		public void Store(EnterprisePropertyAccount enterprisePropertyAccount)
		{
			enterprisePropertyAccount.ResetCurrentTotalDue();
			enterprisePropertyAccount.ResetNextTotalDue();
			_documentSession.Store(enterprisePropertyAccount);
		}

		public IAdvancedSessionOperations Advanced => _documentSession.Advanced;
	}
}