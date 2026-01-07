using System;

using FluentNHibernate.Cfg;

using JetBrains.Annotations;

using log4net;

using MediatR;

using NHibernate;
using NHibernate.Cfg;
using NHibernate.Tool.hbm2ddl;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.Mappings.Conventions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service;

using Environment = NHibernate.Cfg.Environment;

namespace SuitSystem.Core.Infrastructure.Persistence
{
	[UsedImplicitly]
	public class SessionFactoryBuilder : ISessionFactoryBuilder
	{
		private readonly IMediator _mediator;
        private readonly string _showSql;
		private Configuration _configuration;
		private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

		[System.Diagnostics.DebuggerStepThrough]
		public SessionFactoryBuilder(
			IMediator mediator)
		{
			_mediator = mediator;
            _showSql = mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.NHibernate.ShowSql);
		}

		public ISessionFactory Build()
		{
			try
            {
                var sessionFactory = Fluently.Configure()
					.Database(_mediator.Send(new BuildMsSqlServerConfiguration.Request()).Result)
					.Mappings(mapping => mapping.FluentMappings
						.AddFromAssemblyOf<CountyMap>()
						.Conventions.Add<IdGenerationConvention>()
						.Conventions.Add<CollectionAccessConvention>()
						//.Conventions.Add<NaturalKeyConvention>()
						//.Conventions.Add<NaturalKeyConventionForReferences>()
						//.Conventions.Add<ComponentConvention>()
						//.Conventions.Add<ForeignKeyConvention>()
						.Conventions.Add<ReferenceConvention>()
						.Conventions.Add<ManyToManyConvention>())
                    .ExposeConfiguration(c => c.SetProperty("connection.release_mode", "on_close"))
					.ExposeConfiguration(c => c.SetProperty(Environment.BatchSize, "1"))
					.ExposeConfiguration(c => c.SetProperty(Environment.ShowSql, _showSql))
					.ExposeConfiguration(c => c.SetProperty(Environment.CommandTimeout, TimeSpan.FromMinutes(2).TotalSeconds.ToString()))
					.ExposeConfiguration(cfg => _configuration = cfg)
					.BuildSessionFactory();

				return sessionFactory;
			}
			catch (Exception exception)
			{
				aeridyAndDeveloperLogger.Error("Database may be down: " + exception.Message, exception.InnerException);
				throw;
			}
		}

		public void BuildSchema()
		{
			new SchemaExport(_configuration).Create(false, true);
		}

		public void DropSchema()
		{
			// http://sradack.blogspot.com/2007/04/remove-all-tables-and-constraints-from.html
			// Get the NHibernate Session (this line will change depending how you do it)
			var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
			var session = unitOfWork.CurrentSession;
			// Create a SQL Command
			var command = session.Connection.CreateCommand();
			unitOfWork.CurrentTransaction.Enlist(command);
			command.ExecuteNonQuery();
			// Set the query you're going to run
			command.CommandText = @"
DECLARE @TableName NVARCHAR(MAX)
DECLARE @ConstraintName NVARCHAR(MAX)
DECLARE @ViewName varchar(MAX)
DECLARE Constraints CURSOR FOR
 SELECT TABLE_NAME, CONSTRAINT_NAME FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE

OPEN Constraints

FETCH NEXT FROM Constraints INTO @TableName, @ConstraintName

WHILE @@FETCH_STATUS = 0
BEGIN
 EXEC('ALTER TABLE [' + @TableName + '] DROP CONSTRAINT [' + @ConstraintName + ']')
 FETCH NEXT FROM Constraints INTO @TableName, @ConstraintName
END

CLOSE Constraints
DEALLOCATE Constraints

DECLARE Views CURSOR FOR 
	SELECT [name] FROM sys.objects WHERE type = 'v'
OPEN Views
FETCH NEXT FROM Views INTO @ViewName
WHILE @@FETCH_STATUS = 0
BEGIN
	EXEC('DROP VIEW ' + @ViewName)
    FETCH NEXT FROM Views INTO @ViewName
END
CLOSE Views
DEALLOCATE Views

DECLARE Tables CURSOR FOR
 SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES

OPEN Tables
FETCH NEXT FROM Tables INTO @TableName

WHILE @@FETCH_STATUS = 0
BEGIN
 EXEC('DROP TABLE [' + @TableName + ']')
 FETCH NEXT FROM Tables INTO @TableName
END

CLOSE Tables
DEALLOCATE Tables
";
			// Run the query
			command.ExecuteNonQuery();
			unitOfWork.Commit();

			//            new SchemaExport(_configuration).Drop(false, true);
		}
	}
}