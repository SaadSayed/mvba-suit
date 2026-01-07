using System;

using FluentNHibernate.Cfg.Db;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class BuildMsSqlServerConfiguration : RequestHandler<BuildMsSqlServerConfiguration.Request, IPersistenceConfigurer>
    {
        private readonly string _databaseName;
        private readonly string _databaseServerName;

        [System.Diagnostics.DebuggerStepThrough]
        public BuildMsSqlServerConfiguration(
            IMediator mediator)
        {
            _databaseServerName = mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SuitSystem.DatabaseServerName);
            if (_databaseServerName is null)
            {
                throw new NullReferenceException("The ApplicationConfigurationKeys.SuitSystem.DatabaseServerName key is null. It is a required field to build the PersistenceConfiguration for FluentNHibernate");
            }

            _databaseName = mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SuitSystem.DatabaseName);
            if (_databaseName is null)
            {
                throw new NullReferenceException("The ApplicationConfigurationKeys.SuitSystem.DatabaseName key is null. It is a required field to build the PersistenceConfiguration for FluentNHibernate");
            }
        }

        private IPersistenceConfigurer Build()
        {
            var msSqlConfiguration = MsSqlConfiguration.MsSql2008
                .ConnectionString($"Data Source={_databaseServerName};Initial Catalog={_databaseName};Integrated Security=True;MultipleActiveResultSets=True;Max Pool Size=300");
            return msSqlConfiguration;
        }

        protected override IPersistenceConfigurer Handle(Request request)
        {
            return Build();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IPersistenceConfigurer>
        {
        }
    }
}