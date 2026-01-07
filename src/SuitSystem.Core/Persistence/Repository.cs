using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics.Contracts;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.CodeQuery;

using NHibernate;
using NHibernate.Criterion;
using NHibernate.Engine;
using NHibernate.Exceptions;
using NHibernate.Transform;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service.CaseIndexWindowsService;

namespace SuitSystem.Core.Persistence
{
	[ContractClass(typeof(RepositoryContracts))]
	public interface IRepository
	{
		void Delete<T>([NotNull] T entity) where T : DomainEntity<T>;

		void DeleteAll<T>(IEnumerable<T> items) where T : DomainEntity<T>;
		int ExecuteScalar<T>([NotNull] IScalarQuery<T> query) where T : BasicDomainEntity;
		int? ExecuteScalar([NotNull] string query);

        bool Exists<T>(int id) where T : DomainEntity<T>;

        [NotNull]
		T Get<T>(int id) where T : DomainEntity<T>;

		[NotNull]
		T Get<T>([NotNull] IDomainQuery<T> whereQuery) where T : DomainEntity<T>;

		[NotNull]
		IReadOnlyList<T> GetAll<T>() where T : BasicDomainEntity;

		[NotNull]
		IReadOnlyList<T> GetAll<T>([NotNull] IDomainQuery<T> whereQuery) where T : BasicDomainEntity;

		[NotNull]
		IReadOnlyList<T> GetAll<T>([NotNull] IDomainCriterion<T> restrictions) where T : BasicDomainEntity;

		[NotNull]
		IReadOnlyList<T> GetAll<T>([NotNull] string query, params KeyValuePair<string, object>[] queryParameters);

		[NotNull]
		IReadOnlyList<TProjectionDto> GetAll<TDataType, TProjectionDto>([NotNull] QueryOver<TDataType> query) where TDataType : BasicDomainEntity;

		void Save<T>([NotNull] T entity) where T : DomainEntity<T>;

		void SaveOrUpdate<T>([NotNull] T entity) where T : DomainEntity<T>;

		[CanBeNull]
		T TryGet<T>(int id) where T : DomainEntity<T>;

		[CanBeNull]
		T TryGet<T>([NotNull] IDomainQuery<T> whereQuery) where T : DomainEntity<T>;

		[NotNull]
		IReadOnlyList<Record> ExecuteRawSqlQuery([NotNull] IRawSqlQuery query, int? timeout = null);
	}

	[ContractClassFor(typeof(IRepository))]
	internal abstract class RepositoryContracts : IRepository
	{
		public void Delete<T>(T entity) where T : DomainEntity<T>
		{
			throw new NotImplementedException();
		}

		public void DeleteAll<T>(IEnumerable<T> items) where T : DomainEntity<T>
		{
			throw new NotImplementedException();
		}

		public int ExecuteScalar<T>(IScalarQuery<T> query) where T : BasicDomainEntity
		{
			throw new NotImplementedException();
		}

		public int? ExecuteScalar(string query)
		{
			throw new NotImplementedException();
		}

        public bool Exists<T>(int id) where T : DomainEntity<T>
        {
            throw new NotImplementedException();
        }


        public T Get<T>(int id) where T : DomainEntity<T>
		{
			Contract.Ensures(Contract.Result<T>() != null); // *** do not replace != with is check here
			throw new NotImplementedException();
		}

		public T Get<T>(IDomainQuery<T> whereQuery) where T : DomainEntity<T>
		{
			Contract.Ensures(Contract.Result<T>() != null); // *** do not replace != with is check here
			throw new NotImplementedException();
		}

		public IReadOnlyList<T> GetAll<T>() where T : BasicDomainEntity
		{
			Contract.Ensures(Contract.Result<IEnumerable<T>>() != null); // *** do not replace != with is check here
			throw new NotImplementedException();
		}

		public IReadOnlyList<T> GetAll<T>(IDomainQuery<T> whereQuery) where T : BasicDomainEntity
		{
			Contract.Ensures(Contract.Result<IEnumerable<T>>() != null); // *** do not replace != with is check here
			throw new NotImplementedException();
		}

		public IReadOnlyList<T> GetAll<T>(IDomainCriterion<T> restrictions) where T : BasicDomainEntity
		{
			Contract.Ensures(Contract.Result<IEnumerable<T>>() != null); // *** do not replace != with is check here
			throw new NotImplementedException();
		}

		public IReadOnlyList<T> GetAll<T>(string query, params KeyValuePair<string, object>[] queryParameters)
		{
			Contract.Ensures(Contract.Result<IEnumerable<T>>() != null); // *** do not replace != with is check here
			throw new NotImplementedException();
		}

		public IReadOnlyList<TProjectionDto> GetAll<TDataType, TProjectionDto>(QueryOver<TDataType> query) where TDataType : BasicDomainEntity
		{
			Contract.Ensures(Contract.Result<IEnumerable<TProjectionDto>>() != null); // *** do not replace != with is check here
			throw new NotImplementedException();
		}

		public void Save<T>(T entity) where T : DomainEntity<T>
		{
			throw new NotImplementedException();
		}

		public void SaveOrUpdate<T>(T entity) where T : DomainEntity<T>
		{
			throw new NotImplementedException();
		}

		public T TryGet<T>(int id) where T : DomainEntity<T>
		{
			throw new NotImplementedException();
		}
		
		public T TryGet<T>(IDomainQuery<T> whereQuery) where T : DomainEntity<T>
		{
			throw new NotImplementedException();
		}

		public IReadOnlyList<Record> ExecuteRawSqlQuery(IRawSqlQuery query, int? timeout = null)
		{
			Contract.Ensures(Contract.Result<List<Record>>() != null); // *** do not replace != with is check here
			throw new NotImplementedException();
		}
	}

	[UsedImplicitly]
	public class Repository : IRepository
	{
        private readonly ICaseIndexer _caseIndexer;
        private readonly IMediator _mediator;
        public const int ControlNumberLength = 5;

        public Repository(
            ICaseIndexer caseIndexer,
            IMediator mediator)
        {
            _caseIndexer = caseIndexer;
            _mediator = mediator;
        }

        private IUnitOfWork GetUnitOfWork()
        {
            return IoCUtility.GetInstance<IUnitOfWork>();
        }

        public void DeleteAll<T>(IEnumerable<T> items) where T : DomainEntity<T>
        {
			if (!nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(false))
			{
				throw new Exception("DeleteAll called from action marked with ReadOnlyAction");
			}

			foreach (var item in items)
			{
				Delete(item);
			}
		}

        public bool Exists<T>(int id)
            where T : DomainEntity<T>
        {
            var unitOfWork = GetUnitOfWork();
            var exists = unitOfWork.CurrentSession.Query<T>()
                .Any(e => e.Id == id);
            if (exists)
            {
                return true;
            }

            // could be that it is not yet saved in the db, check the session cache
            var sessionImpl = unitOfWork.CurrentSession.GetSessionImplementation();
            var persistenceContext = sessionImpl.PersistenceContext;
            var entityKey = new EntityKey(id, sessionImpl.Factory.GetEntityPersister(typeof(T).FullName));

            var existsInCache = persistenceContext.ContainsEntity(entityKey);
            return existsInCache;
        }

		public T Get<T>(int id) where T : DomainEntity<T>
        {
            var item = TryGet<T>(id);
			if (item is null)
			{
				throw new ArgumentOutOfRangeException(nameof(id), id, "Failed to find " + typeof(T).Name + " with id '" + id+"'");
			}
			return item;
		}

		public T Get<T>(IDomainQuery<T> whereQuery) where T : DomainEntity<T>
		{
			var item = TryGet(whereQuery);
			if (item is null)
			{
				throw new ArgumentOutOfRangeException(nameof(whereQuery), "Failed to find " + typeof(T).Name+" with "+whereQuery.GetExpression(QueryProcessorType.NHibernate));
			}
			return item;
		}

		public T TryGet<T>(int id) where T : DomainEntity<T>
        {
            T item = null;
			TryWithRecoveryForBadConnection(() =>
			{
				item = GetUnitOfWork().CurrentSession.Get<T>(id);
			});
			return item;
		}

		public T TryGet<T>(IDomainQuery<T> whereQuery) where T : DomainEntity<T>
		{
            var expression = whereQuery.GetExpression(QueryProcessorType.NHibernate);
			T item = null;
			TryWithRecoveryForBadConnection(() =>
			{
				item = GetUnitOfWork().CurrentSession.Query<T>().FirstOrDefault(expression);
			});
			return item;
		}

		public IReadOnlyList<T> GetAll<T>() where T : BasicDomainEntity
		{
            IReadOnlyList<T> criteria = null;
			TryWithRecoveryForBadConnection(() => { criteria = GetUnitOfWork().CurrentSession.CreateCriteria<T>().List<T>().ToList(); });
			return criteria;
		}

		public IReadOnlyList<T> GetAll<T>(IDomainQuery<T> whereQuery) where T : BasicDomainEntity
		{
            IReadOnlyList<T> result = null;
			TryWithRecoveryForBadConnection(() => { result = GetUnitOfWork().CurrentSession.Query<T>().Where(whereQuery.GetExpression(QueryProcessorType.NHibernate)).ToList(); });
			return result;
		}

		public IReadOnlyList<T> GetAll<T>(IDomainCriterion<T> restrictions) where T : BasicDomainEntity
		{
            IReadOnlyList<T> list = null;
			TryWithRecoveryForBadConnection(() =>
			{
				var criteria = GetUnitOfWork().CurrentSession.CreateCriteria(typeof(T));
				criteria.Add(restrictions.Expression);
				list = criteria.List<T>().ToList();
			});
			return list;   // close the data reader as soon as possible
		}

		/// <summary>
		///     queryParameters are specified by a colon e.g. :name
		///     see: https://docs.jboss.org/hibernate/core/3.3/reference/en/html/querysql.html#d0e13930
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="query"></param>
		/// <param name="queryParameters"></param>
		/// <returns></returns>
		public IReadOnlyList<T> GetAll<T>(string query, params KeyValuePair<string, object>[] queryParameters)
		{
            IReadOnlyList<T> list = null;
			TryWithRecoveryForBadConnection(() =>
			{
				var sqlQuery = GetUnitOfWork().CurrentSession.CreateSQLQuery(query);
				foreach (var parameter in queryParameters)
				{
					var setter = QueryParameterType.GetFor(parameter.Value.GetType());
					setter.SetValue(sqlQuery, parameter);
				}

				foreach (var property in typeof(T).GetProperties().ThatHaveASetter())
				{
					if (property.PropertyType == typeof(DateTime) || property.PropertyType == typeof(DateTime?))
					{
						sqlQuery.AddScalar(property.Name, NHibernateUtil.DateTime);
					}
					else if (property.PropertyType == typeof(int) || property.PropertyType == typeof(int?))
					{
						sqlQuery.AddScalar(property.Name, NHibernateUtil.Int32);
					}
					else if (property.PropertyType == typeof(decimal))
					{
						sqlQuery.AddScalar(property.Name, NHibernateUtil.Decimal);
					}
					else if (property.PropertyType == typeof(string))
					{
						sqlQuery.AddScalar(property.Name, NHibernateUtil.String);
					}
					else if (property.PropertyType == typeof(bool))
					{
						sqlQuery.AddScalar(property.Name, NHibernateUtil.Boolean);
					}
					else
					{
						throw new NotImplementedException("don't know how to map property type " + property.PropertyType.FullName);
					}
				}
				if (typeof(BasicDomainEntity).IsAssignableFrom(typeof(T)))
				{
					sqlQuery.SetResultTransformer(Transformers.AliasToBean(typeof(T)));
				}
				list = sqlQuery.List<T>().ToList();
			});
			return list;
		}

		public void SaveOrUpdate<T>(T entity) where T : DomainEntity<T>
		{
            if (!nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(false) &&
                _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SourceApp) != Common.Messaging.Constants.SourceApp.MvbaMessageProcessor)
			{
				throw new Exception("SaveOrUpdate called from action marked with DoesNotWriteToSqlServer");
            }
            var unitOfWork = GetUnitOfWork();
            unitOfWork.SaveOrUpdate(entity);
		}

		public IReadOnlyList<TProjectionDto> GetAll<TDataType, TProjectionDto>(QueryOver<TDataType> query) where TDataType : BasicDomainEntity
		{
            return query.GetExecutableQueryOver(GetUnitOfWork().CurrentSession)
				.Future<TProjectionDto>()
				.ToList();
		}

		public void Save<T>(T entity) where T : DomainEntity<T>
		{
            if (!nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(false) &&
                _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SourceApp) != Common.Messaging.Constants.SourceApp.MvbaMessageProcessor)
			{
				throw new Exception("Save called from action marked with DoesNotWriteToSqlServer");
            }
            var unitOfWork = GetUnitOfWork();
            unitOfWork.Save(entity);
		}

		public void Delete<T>(T entity) where T : DomainEntity<T>
		{
            if (!nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(false) &&
                _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SourceApp) != Common.Messaging.Constants.SourceApp.MvbaMessageProcessor)
			{
				throw new Exception("Delete called from action marked with DoesNotWriteToSqlServer");
			}
#if DEBUG
            if (EnvironmentExtensions.IsProgrammerBox())
            {
                if (_caseIndexer.TryGetUpdater(entity, out var updater))
                {
                    if (updater.GetAggregateRoot(entity) is null)
                    {
                        throw new Exception("Delete cannot be called on entity where root object was already removed.");
                    }
                }
            }
#endif

            var unitOfWork = GetUnitOfWork();
            unitOfWork.Delete(entity);
		}

		public int ExecuteScalar<T>(IScalarQuery<T> query) where T : BasicDomainEntity
		{
			var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
			var session = unitOfWork.CurrentSession;

            // 2. Use NHibernate's native CreateSQLQuery. 
            //    This automatically handles transaction enlistment.
            var sqlQuery = session.CreateSQLQuery(query.SqlQuery);

            // 3. Use UniqueResult<T>() for scalar queries.
            //    NHibernate will execute the command and return the first column of the first row.
            var result = sqlQuery.UniqueResult<int>();

            return result;
		}

        public int? ExecuteScalar(string query)
        {
            var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
            var session = unitOfWork.CurrentSession;

            // 2. Use NHibernate's native CreateSQLQuery. 
            //    This automatically handles transaction enlistment.
            var sqlQuery = session.CreateSQLQuery(query);

            // 3. Use UniqueResult<T>() for scalar queries.
            //    NHibernate will execute the command and return the first column of the first row.
            var result = sqlQuery.UniqueResult<int?>();

            return result;
        }

        public IReadOnlyList<Record> ExecuteRawSqlQuery(IRawSqlQuery query, int? timeout = null)
        {
            var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
            var session = unitOfWork.CurrentSession;
            IDbCommand command = null;

            try
            {
                // 1. Create the command from the session's connection
                command = session.Connection.CreateCommand();
                command.CommandText = query.SqlQuery;

                if (timeout.HasValue)
                {
                    command.CommandTimeout = timeout.Value;
                }

                // 2. Enlist the raw ADO.NET command in the active NHibernate transaction.
                // This is the correct, standard way to ensure the command runs within the UoW scope.
                var dbCommand = (DbCommand)command;
                unitOfWork.CurrentTransaction.Enlist(dbCommand);

                var toReturn = new List<Record>();

                using (var reader = command.ExecuteReader())
                {
                    // Get column headings before loading the data
                    var columnHeadings = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToList();

                    // Use DataTable to load all records and facilitate easy row/column access
                    using (var dt = new DataTable())
                    {
                        dt.Load(reader);

                        foreach (DataRow row in dt.Rows)
                        {
                            // Map the DataRow to a custom Record object
                            var fields = columnHeadings.Select(x => row[x] is DBNull ? string.Empty : row[x].ToString()).ToList();
                            toReturn.Add(new Record(fields, columnHeadings));
                        }
                    }
                }

                return toReturn;
            }
            catch (Exception ex)
            {
                throw new GenericADOException("Error executing maintenance command.", ex);
            }
            finally
            {
                // Dispose of the command object
                command?.Dispose();

                // IMPORTANT: DO NOT close the connection here. The connection is managed by 
                // the NHibernate session/unit of work and must remain open for the UoW's lifetime.
            }
        }
        private void TryWithRecoveryForBadConnection(Action action)
		{
            try
            {
                action();
            }
			catch (InvalidOperationException exception)
			{
				if (!exception.Message.Contains("connection"))
				{
					throw;
				}
				action();
			}
			catch (GenericADOException exception)
			{
				if (!exception.Message.Contains("connection"))
				{
					var ex = exception.InnerException;
					while (!(ex is null))
					{
						if (ex.Message.Contains("connection"))
						{
							action();
							return;
						}
						ex = ex.InnerException;
					}
					throw;
				}
				action();
			}
		}
    }

	public class QueryParameterType : NamedConstant<QueryParameterType>
	{
		public static readonly QueryParameterType DateTime = new QueryParameterType(typeof(DateTime), (q, x) => q.SetDateTime(x.Key, (DateTime)x.Value));
		public static readonly QueryParameterType Decimal = new QueryParameterType(typeof(decimal), (q, x) => q.SetDecimal(x.Key, (decimal)x.Value));
		public static readonly QueryParameterType Double = new QueryParameterType(typeof(double), (q, x) => q.SetDouble(x.Key, (double)x.Value));
		public static readonly QueryParameterType Float = new QueryParameterType(typeof(float), (q, x) => q.SetSingle(x.Key, (float)x.Value));
		public static readonly QueryParameterType Int = new QueryParameterType(typeof(int), (q, x) => q.SetInt32(x.Key, (int)x.Value));
		public static readonly QueryParameterType String = new QueryParameterType(typeof(string), (q, x) => q.SetString(x.Key, (string)x.Value));

		private QueryParameterType(Type type, Action<ISQLQuery, KeyValuePair<string, object>> setValue)
		{
			SetValue = setValue;
			Add(type.FullName, this);
		}

		public Action<ISQLQuery, KeyValuePair<string, object>> SetValue { get; }

		public static QueryParameterType GetFor(Type type)
		{
			return GetFor(type.FullName);
		}
	}
}