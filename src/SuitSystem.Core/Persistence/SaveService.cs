using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using NHibernate;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Exceptions;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Persistence
{
    public interface ISaveService
	{
		[NotNull]
		IRepository Repository { get; }
		/// <summary>
		/// Remember, call Delete before calling Remove on a parent container.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="id"></param>
		/// <returns></returns>
		Alert Delete<T>(int id) where T : DomainEntity<T>;

		[NotNull]
		Alert Save<T>([NotNull] T entity) where T : DomainEntity<T>;

		void ExecuteNonQuery([NotNull] INonQuery query, int? timeout = null);
	}

	[UsedImplicitly]
	public class SaveService : ISaveService
	{
		private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

		private readonly IDomainEntityValidator _domainEntityValidator;
		private readonly IRepository _repository;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SaveService(
			IUnitOfWork unitOfWork,
			IDomainEntityValidator domainEntityValidator,
			IRepository repository,
			IMediator mediator)
		{
			_unitOfWork = unitOfWork;
			_repository = repository;
			_mediator = mediator;
			_domainEntityValidator = domainEntityValidator;
		}

		public Alert Delete<T>(int id) where T : DomainEntity<T>
		{
			if (!nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(false) &&
                _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SourceApp) != Common.Messaging.Constants.SourceApp.MvbaMessageProcessor)
			{
				throw new Exception("Delete called from action marked with DoesNotWriteToSqlServer");
			}
			var alert = Alert.Empty();

			try
			{
				var entity = _repository.TryGet<T>(id);
				if (entity is null)
				{
					return Alert.Failure($"You are trying to delete a {DomainEntityUIDescription.GetFor(typeof(T))} that doesn't exist");
				}

				if (entity is ICanBeInactive canBeInactive)
				{
					canBeInactive.Inactive = true;
					return Save(entity);
				}
				_repository.Delete(entity);
			}
			catch (ADOException exception)
			{
				if (exception.Message.StartsWith("could not delete"))
				{
					var messageText = $"Unable to delete {DomainEntityUIDescription.GetFor(typeof(T))}: {exception.Message}";
					aeridyAndDeveloperLogger.Error(messageText, exception);
					return Alert.Failure(messageText, 500);
				}
				aeridyAndDeveloperLogger.Error("Trying to delete a " + typeof(T).FullName, exception);
				throw;
			}
			catch (Exception exception)
			{
				aeridyAndDeveloperLogger.Error("Trying to delete a " + typeof(T).FullName, exception);
				throw;
			}
			return alert;
		}

		public Alert Save<T>(T entity) where T : DomainEntity<T>
		{
			if (!nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(false) &&
                _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SourceApp) != Common.Messaging.Constants.SourceApp.MvbaMessageProcessor)
			{
				throw new Exception("Save called from action marked with DoesNotWriteToSqlServer");
			}
			var notification = new Notification();

			try
			{
				notification.Add(_domainEntityValidator.Validate(entity));
				if (!notification.IsValid)
				{
					_unitOfWork.Rollback();
				}
				else
				{
					var actionsToPerformOnSaveSuccess = new List<Action>();
					_mediator.Publish(new BeforeSaveEventRequest(entity, actionsToPerformOnSaveSuccess, notification)).Wait();
					if (!notification.IsValid)
					{
						return notification.ToAlert();
					}

					_repository.SaveOrUpdate(entity);
					foreach (var action in actionsToPerformOnSaveSuccess)
					{
						action();
					}
				}
			}
			catch (InsertException exception)
			{
				var messageText = $"Unable to add new {DomainEntityUIDescription.GetFor(typeof(T))}.";
				aeridyAndDeveloperLogger.Error(messageText, exception);
                return Alert.Failure(messageText, 500);
			}
            catch (UpdateException exception)
			{
				var messageText = $"Unable to save {DomainEntityUIDescription.GetFor(typeof(T))}.";
				aeridyAndDeveloperLogger.Error(messageText, exception);
                return Alert.Failure(messageText, 500);
            }
			catch (ADOException exception)
			{
				if (!(exception.InnerException is null))
				{
					if (exception.InnerException.Message.IndexOf("unique constraint", StringComparison.CurrentCulture) > 0 ||
					    exception.InnerException.Message.IndexOf("UNIQUE KEY constraint", StringComparison.CurrentCulture) > 0)
					{
						var messageText = $"Unable to save {DomainEntityUIDescription.GetFor(typeof(T))} because it is not unique. {exception.InnerException.Message}";
						aeridyAndDeveloperLogger.Error(messageText, exception);
						return Alert.Failure(messageText, 500);
					}
					if (exception.InnerException.Message.IndexOf("SqlDateTime overflow. Must be between 1/1/1753 12:00:00 AM and 12/31/9999 11:59:59 PM", StringComparison.CurrentCulture) != -1)
					{
						var messageText = $"Unable to save {typeof(T).Name} because one of the dates is invalid. {exception.InnerException.Message}";
						aeridyAndDeveloperLogger.Error(messageText, exception);
						return Alert.Failure(messageText, 500);
					}
				}
				aeridyAndDeveloperLogger.Error("Trying to save a " + typeof(T).FullName, exception);
				throw;
			}
			catch (Exception exception)
			{
				aeridyAndDeveloperLogger.Error("Trying to save a " + typeof(T).FullName, exception);
				throw;
			}
			return notification.ToAlert();
		}

		public IRepository Repository => _repository;

        public void ExecuteNonQuery(INonQuery query, int? timeout = null)
        {
            var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
            var session = unitOfWork.CurrentSession;

            // Use NHibernate's native CreateSQLQuery, which correctly handles 
            // transaction enlistment and command execution within the session context.
            var sqlQuery = session.CreateSQLQuery(query.SqlQuery);

            // Set timeout if provided
            if (timeout.HasValue)
            {
                sqlQuery.SetTimeout(timeout.Value);
            }

            // Execute the command. ExecuteUpdate() is for non-query SQL (DML).
            sqlQuery.ExecuteUpdate();
        }

    }
}