using System;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using NHibernate;
using NHibernate.Engine;
using NHibernate.Exceptions;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Infrastructure.Messaging
{
    [UsedImplicitly]
    public sealed class RunDatabaseUpdateScripts : RequestHandler<RunDatabaseUpdateScripts.Request>
    {
        public const string ScriptPrefix = "POPULATE_";
        private readonly IMediator _mediator;
        private readonly IRavenDocumentStoreInitializer _ravenDocumentStoreInitializer;
        private readonly IRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        [DebuggerStepThrough]
        public RunDatabaseUpdateScripts(
            IRepository repository,
            IUnitOfWork unitOfWork,
            IFileSystemService fileSystemService,
            IRavenDocumentStoreInitializer ravenDocumentStoreInitializer,
            IMediator mediator)
        {
            _ravenDocumentStoreInitializer = ravenDocumentStoreInitializer;
            _mediator = mediator;
            _unitOfWork = unitOfWork;
            _repository = repository;
        }

        public void Run(string scriptPath)
        {
            _ravenDocumentStoreInitializer.RebuildIndexes();
            RunScripts(scriptPath);
            _unitOfWork.Commit(false);
        }

        private void RunScripts(string scriptPath)
        {
            var scriptFileNames = Directory.GetFiles(scriptPath).OrderBy(x => x);
            foreach (var scriptFileName in scriptFileNames)
            {
                var fileName = Path.GetFileName(scriptFileName);

                if (fileName.StartsWith(ScriptPrefix))
                {
                    if (Common.EnvironmentExtensions.IsProductionServer() || Common.EnvironmentExtensions.IsTestServer())
                    {
                        continue; // don't run db population scripts on prod or test
                    }
                }

                var databaseScript = _repository.TryGet(new GetDatabaseScriptByFileNameQuery(fileName));
                var scriptText = File.ReadAllText(scriptFileName);
                var hash = scriptText.GetMD5Hash();
                // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                if (!(databaseScript is null) && databaseScript.Hash == hash)
                {
                    continue;
                }

                // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                if (databaseScript is null)
                {
                    databaseScript = new DatabaseScript
                    {
                        FileName = fileName
                    };
                }

                databaseScript.DateExecuted = _mediator.CurrentDateTime();
                databaseScript.Hash = hash;

                var stopwatch = new Stopwatch();
                stopwatch.Start();
                Console.WriteLine("script: {0} starting ...", fileName);


                // 1. Get the NHibernate Session Factory 
                var sessionFactory = IoCUtility.GetInstance<ISessionFactory>();

                // Get the underlying NHibernate ServiceRegistry/ConnectionProvider
                var connectionProvider = ((ISessionFactoryImplementor)sessionFactory).ConnectionProvider;
                
                // 2. Obtain a direct ADO.NET connection from NHibernate's provider
                DbConnection connection = null;
                IDbCommand command = null;

                try
                {
                    // Get an open connection WITHOUT involving a Session or Transaction
                    connection = connectionProvider.GetConnection();

                    command = connection.CreateCommand();
                    command.CommandText = scriptText;

                    command.CommandTimeout = 300;

                    // CRITICAL: Ensure no transaction is associated. 
                    // This connection should not have one, but we are being safe.
                    if (!(command.Transaction is null))
                    {
                        throw new InvalidOperationException("The maintenance connection unexpectedly has an active transaction.");
                    }

                    // 3. Execute the command (ExecuteNonQuery is appropriate for DBCC)
                    command.ExecuteNonQuery();
                }
                catch (Exception ex) when (!(ex is GenericADOException))
                {
                    // Optionally log or wrap the exception
                    throw new GenericADOException("Error executing maintenance command.", ex);
                }
                finally
                {
                    // 4. IMPORTANT: Clean up and release the connection IMMEDIATELY
                    command?.Dispose();
                    if (!(connection is null))
                    {
                        // Release the connection back to the connection pool
                        connectionProvider.CloseConnection(connection);
                    }
                    
                    _repository.Save(databaseScript);
                    Console.WriteLine("script: {0} finished. Total seconds: {1}", fileName, stopwatch.Elapsed.TotalSeconds);
                }
            }
        }

        protected override void Handle(Request request)
        {
            Run(request.ScriptPath);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(string scriptPath)
            {
                ScriptPath = scriptPath;
            }

            public string ScriptPath { get; }
        }
    }
}