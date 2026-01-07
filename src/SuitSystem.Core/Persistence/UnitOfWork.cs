using System;
using System.Threading;

using JetBrains.Annotations;

using log4net;

using NHibernate;
using NHibernate.Exceptions;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService;

namespace SuitSystem.Core.Persistence
{
	[UsedImplicitly]
    public sealed class UnitOfWork : IUnitOfWork
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private static long _globalCounter;
        private readonly PreCommitIndexingQueue _preCommitIndexingQueue;

        private bool _isDisposed;
        private ITransaction _transaction;
        private ISession _session; // <--- The injected, per-request session

        [System.Diagnostics.DebuggerStepThrough]
        public UnitOfWork(
            ISession session  // <--- Accept the ISession from StructureMap
            )
        {

            Id = Interlocked.Increment(ref _globalCounter);
            _session = session;
            UpdateTouchedEntities = nameof(UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);

            _session.FlushMode = FlushMode.Commit;
            _preCommitIndexingQueue = new PreCommitIndexingQueue();
        }

        public long Id { get; private set; }

        public ISession CurrentSession
        {
            get
            {
#if DEBUG
                if (_isDisposed)
                {
                    throw new Exception("_isDisposed in UoW.CurrentSession " + Id);
                }
#endif             
                // 1. Force transaction start BEFORE returning the session for use
                var _ = CurrentTransaction;

                // 2. The session is now ready for persistence
                return _session;
            }
        }

        public ITransaction CurrentTransaction
        {
            get
            {
#if DEBUG
                if (_isDisposed)
                {
                    throw new Exception("_isDisposed in UoW.CurrentTransaction " + Id);
                }
#endif             
                if (_transaction is null || !_transaction.IsActive)
                {
                    if (!(_transaction is null))
                    {
                        _transaction.Dispose();
                        _transaction = null;
                    }
                    _transaction = _session.GetCurrentTransaction();
                    if (_transaction is null)
                    {
                        _transaction = _session.BeginTransaction();
                    }
                }
#if DEBUG
                if (_transaction is null)
                {
                    throw new Exception("_transaction is null in UoW.CurrentTransaction " + Id);
                }
#endif                
                return _transaction;
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            // 1. Rollback any active/uncommitted transaction
            if (!(_transaction is null) && _transaction.IsActive)
            {
                _transaction.Rollback();
            }

            // 2. Dispose resources
            _transaction?.Dispose();

            try
            {
                // CRITICAL STEP: Close the NHibernate session.
                //    This releases the ADO.NET connection back to the connection pool.
                if (_session?.IsOpen == true)
                {
                    // Close() releases the connection; Dispose() is handled by StructureMap
                    _session.Close();
                }
            }
            catch (Exception ex)
            {
                // Log if session disposal fails, but suppress to allow cleanup continuation
                aeridyAndDeveloperLogger.Error("UoW: Failed to dispose ISession.", ex);
            }
            finally
            {
                _isDisposed = true;

                // 3. Clean up fields
                _transaction = null;
                _session = null;
            }

        }

        public void Commit(bool errorIfNoTransaction = true)
        {
#if DEBUG
            if (_isDisposed)
            {
                throw new Exception("_isDisposed in UoW.Commit() " + Id);
            }
#endif
            if (_transaction is null)
            {
                if (!UpdateTouchedEntities || !errorIfNoTransaction)
                {
                    // Read-only action like Address.GetStatesForCountry, no transaction to commit or cleanup, OR
                    // errorIfNoTransaction is set to false for Message/Handle action which may or may not make a change to the db
                    return;
                }
#if DEBUG
                throw new Exception("_transaction is null in UoW.Commit() " + Id);
#else
                return;
#endif
            }

#if DEBUG
            if (!_transaction.IsActive)
            {
                throw new Exception("_transaction is not active in UoW.Commit() " + Id);
            }
#endif

            if (_transaction?.IsActive == true)
            {

                try
                {
                    try
                    {
                        var indexer = IoCUtility.GetInstance<ICaseIndexer>();
                        // handle deleted entities first as they may trigger export of their aggregate roots
                        var deletedEntities = _preCommitIndexingQueue.GetDeletedEntities();
                        foreach (var entity in deletedEntities)
                        {
                            indexer.DeleteFromIndex(entity.Item1, entity.Item2, entity.Item3);
                        }

                        var savedEntities = _preCommitIndexingQueue.GetSavedEntities();
                        indexer.UpdateIndex(savedEntities);
                    }
                    catch (Exception exception)
                    {
                        // don't fail to save to sql server if saving to ravendb fails
                        aeridyAndDeveloperLogger.Error("UoW: Unable to send changes to ravendb, only saved to sql server " + exception.Message, exception);
                    }

                    _session.Flush(); 
                    _transaction.Commit();
                }
                catch (GenericADOException genericAdoException)
                {
                    var exception = genericAdoException as Exception;
                    while (!(exception.InnerException is null))
                    {
                        exception = exception.InnerException;
                    }

                    if (exception.Message.Contains("Rerun the transaction."))
                    {
                        try
                        {
                            _transaction.Commit();
                            return;
                        }
                        catch
                        {
                            aeridyAndDeveloperLogger.Error("UoW: Unable to commit change to the DB after 2 attempts - " + exception.Message, genericAdoException);
                        }
                    }

                    // MUST ROLLBACK THE TRANSACTION ON FAILURE TO RELEASE LOCKS
                    try
                    {
                        _transaction.Rollback();
                    }
                    catch (Exception rbEx)
                    {
                        aeridyAndDeveloperLogger.Error("UoW: Failed to rollback transaction after failed commit.", rbEx);
                    }

                    // RETHROW the original/final exception to fail the test/operation
                    throw;

                }
                finally
                {
                    // CRITICAL: Dispose of the transaction object.
                    // This happens whether the commit succeeded or failed (and rolled back).
                    _transaction.Dispose();
                    _transaction = null;
                    _preCommitIndexingQueue.Clear();
                }
            }
        }

        public void Rollback()
        {
#if DEBUG
            if (_isDisposed)
            {
                throw new Exception("_isDisposed in UoW.Rollback " + Id);
            }
#endif

            if (!(_transaction is null))
            {
                try
                {
                    if (!_transaction.WasRolledBack && _transaction.IsActive)
                    {
                        _transaction.Rollback();
                    }
                }

                finally
                {
                    // CRITICAL: Dispose of the transaction object.
                    _transaction.Dispose();
                    _transaction = null;
                    _preCommitIndexingQueue.Clear();
                }
            }
        }

        public void Save<T>(T entity)
            where T : DomainEntity<T>
        {
            CurrentSession.Save(entity);
            _preCommitIndexingQueue.AddSavedEntity(entity);
        }

        public void Delete<T>(T entity)
            where T : DomainEntity<T>
        {
            _preCommitIndexingQueue.AddDeletedEntity(entity);
            CurrentSession.Delete(entity);
        }

        public void SaveOrUpdate<T>(T entity)
            where T : DomainEntity<T>
        {
            CurrentSession.SaveOrUpdate(entity);
            _preCommitIndexingQueue.AddSavedEntity(entity);
        }

        public void Reinitialize()
        {
        }

        public bool UpdateTouchedEntities { get; set; }
    }
}