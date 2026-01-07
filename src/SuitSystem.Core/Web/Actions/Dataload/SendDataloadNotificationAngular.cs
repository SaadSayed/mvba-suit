using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using IEnumerableTExtensions = System.Collections.Generic.IEnumerableTExtensions;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class SendDataloadNotificationAngular : RequestHandler<SendDataloadNotificationAngular.Request, Alert>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SendDataloadNotificationAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Notification Notify(ICollection<int> recipients, string subject, string message, Jurisdiction jurisdiction)
        {
            var selectedUsers = _mediator.Send(new GetAllUsersResolveAliases.Request()).Result.Where(x => recipients.Contains(x.Id)).Where(x => !IEnumerableTExtensions.IsNullOrEmpty(x.Email)).ToList();
            var users = selectedUsers.Select(x => x.Email).ToList();
            try
            {
                _mediator.Send(new SendEmail.Request(users, subject, message, NotificationSeverity.Info, string.Empty)).Wait();
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error("Unable to send dataload notifications", exception);
                return Notification.ErrorFor("Failed to send notifications -- " + exception.Message);
            }

            SynchronizeJurisdictionDataloadNotificationRecipients(selectedUsers, jurisdiction);

            return Notification.InfoFor("Notifications were sent.");
        }

        private void SynchronizeJurisdictionDataloadNotificationRecipients(IEnumerable<User> users, Jurisdiction jurisdiction)
        {
            try
            {
                var anyChanged = SynchronizeJurisdictionDataloadNotificationRecipients2(users, jurisdiction);
                if (anyChanged)
                {
                    _mediator.SaveToSqlServer(jurisdiction);
                }
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error("Unable to synchronize dataload notification changes for Jurisdiction " + jurisdiction.Key, exception);
            }
        }

        public static bool SynchronizeJurisdictionDataloadNotificationRecipients2(IEnumerable<User> users, Jurisdiction jurisdiction)
        {
            var collectionSynchronizer = new CollectionSynchronizer<User>(users, jurisdiction.DataloadNotificationRecipients);
            collectionSynchronizer.Synchronize();
            collectionSynchronizer.Added.ForEach(jurisdiction.DataloadNotificationRecipients.Add);
            collectionSynchronizer.Removed.ForEach(x => jurisdiction.DataloadNotificationRecipients.Remove(x));
            return collectionSynchronizer.Added.Any() || collectionSynchronizer.Removed.Any();
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            // ReSharper disable once PossibleNullReferenceException
            var jurisdiction = _mediator.GetJurisdiction(request.Jurisdiction.SelectedValue.Id); // checked
            return Notify(request.Notification.Users.ToList(), request.Notification.Subject, request.Notification.Message, jurisdiction).ToAlert();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
            public DropDownListRequestModelHavingSelectedValueWithId Jurisdiction { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNotNull, NotNull]
            public DataloadNotificationRequest Notification { get; set; } = new DataloadNotificationRequest();
        }
    }
}