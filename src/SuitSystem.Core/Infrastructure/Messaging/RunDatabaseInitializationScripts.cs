using System;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using NHibernate;
using NHibernate.Engine;
using NHibernate.Exceptions;

using SuitSystem.Core.Common.InversionOfControl;

namespace SuitSystem.Core.Infrastructure.Messaging
{
    [UsedImplicitly]
    public sealed class RunDatabaseInitializationScripts : RequestHandler<RunDatabaseInitializationScripts.Request>
    {
        private readonly IFileSystemService _fileSystemService;

        [System.Diagnostics.DebuggerStepThrough]
        public RunDatabaseInitializationScripts(
            IFileSystemService fileSystemService)
        {
            _fileSystemService = fileSystemService;
        }

        public void Run(string scriptPath)
        {
            var scriptFileNames = Directory.GetFiles(scriptPath).OrderBy(x => x);
            foreach (var scriptFileName in scriptFileNames)
            {
                Console.WriteLine("script: {0} starting ...", scriptFileName);
                var scriptText = _fileSystemService.ReadAllText(scriptFileName);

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
                }
            }
        }

        protected override void Handle(Request request)
        {
            Run(request.ScriptPath);
        }

        [System.Diagnostics.DebuggerStepThrough]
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