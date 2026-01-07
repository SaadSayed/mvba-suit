using JetBrains.Annotations;

using NHibernate;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Tests.Core.Domain.Mappings
{
	public interface IFluentNHibernateSessionProvider
	{
		ISession GetSession();
// ReSharper disable UnusedParameter.Global
		ISession GetSessionWithEntity<T>(T entity) where T : DomainEntity<T>;
// ReSharper restore UnusedParameter.Global
		void ResetSession();
	}

	public class FluentNHibernateSessionProvider : IFluentNHibernateSessionProvider
	{
		private readonly ISessionFactory _sessionFactory;
        [CanBeNull]
		private ISession _session;

		public FluentNHibernateSessionProvider()
		{
			var sessionFactoryBuilder = IoCUtility.GetInstance<ISessionFactoryBuilder>();
			_sessionFactory = sessionFactoryBuilder.Build();
			sessionFactoryBuilder.BuildSchema();
		}

		public ISession GetSession()
		{
			return _session ?? (_session = _sessionFactory.WithOptions().OpenSession());
		}

		public void ResetSession()
		{
			if (!(_session is null))
			{
				_session.Close();
				_session.Dispose();
			}
			_session = null;
		}

		public ISession GetSessionWithEntity<T>(T entity) where T : DomainEntity<T>
		{
			return GetSession();
		}
	}
}