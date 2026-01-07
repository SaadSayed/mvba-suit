using System;
using System.Collections.Generic;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core;
using SuitSystem.Core.Common.Exceptions;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;

namespace SuitSystem.Tests.Core.Fakes
{
	[UsedImplicitly]
	public class SaveServiceFake : ISaveService
	{
		private readonly IDomainEntityValidator _domainEntityValidator;
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public SaveServiceFake(
            IDomainEntityValidator domainEntityValidator,
// ReSharper disable once SuggestBaseTypeForParameter
		    IRepository repository, 
            IMediator mediator)
		{
			_domainEntityValidator = domainEntityValidator;
			Repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_mediator = mediator;
		}

		public IRepository Repository { get; }

		public Alert Delete<T>(int id) where T : DomainEntity<T>
		{
			var alert = Alert.Empty();

			var entity = Repository.TryGet<T>(id);
			if ((object)entity is null)
			{
				return Alert.Failure($"You are trying to delete a {DomainEntityUIDescription.GetFor(typeof(T))} that doesn't exist");
			}

			if (entity is ICanBeInactive canBeInactive)
			{
				canBeInactive.Inactive = true;
				return Save(entity);
			}
			Repository.Delete(entity);

			return alert;
		}
		public Alert Save<T>(T entity) where T : DomainEntity<T>
		{
			var notification = new Notification();

			try
			{
				notification.Add(_domainEntityValidator.Validate(entity));
				if (!notification.IsValid)
				{
					// rollback ;
				}
				else
				{
					var actionsToPerformOnSaveSuccess = new List<Action>();
					_mediator.Publish(new BeforeSaveEventRequest(entity, actionsToPerformOnSaveSuccess, notification)).Wait();
					if (!notification.IsValid)
					{
						return notification.ToAlert();
					}

					Repository.SaveOrUpdate(entity);
					foreach (var action in actionsToPerformOnSaveSuccess)
					{
						action();
					}
				}
			}
			catch (InsertException)
			{
				var messageText = $"Unable to add new {DomainEntityUIDescription.GetFor(typeof(T))}.";
                return Alert.Failure(messageText);
            }
            catch (UpdateException)
			{
				var messageText = $"Unable to save {DomainEntityUIDescription.GetFor(typeof(T))}.";
                return Alert.Failure(messageText);
            }
            return notification.ToAlert();
		}

		public void ExecuteNonQuery(INonQuery query, int? timeout = null)
		{
			query.Execute(Repository);
		}
	}
}