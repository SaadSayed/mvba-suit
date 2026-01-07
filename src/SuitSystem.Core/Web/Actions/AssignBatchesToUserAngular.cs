using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class AssignBatchesToUserAngular : RequestHandler<AssignBatchesToUserAngular.Request, BatchListModel>
    {
        public static readonly string Error_PleasePickAUser = "Please pick a user.";
        public static readonly string Error_PleaseChooseOneOrMoreBatches = "Please choose one or more batches.";
        public static readonly string Error_PleasePickAnExistingUser = "Please pick an existing user.";
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public AssignBatchesToUserAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private BatchListModel Assign(User destinationUser, ICollection<string> requestBatchIds, string requestComment)
        {
            var currentUser = _mediator.CurrentUser();

            var settings = _mediator.Send(new LoadEmailSettings.Request()).Result;
            foreach (var batchId in requestBatchIds)
            {
                var batch = _mediator.Send(new TryGetBatchByKey.Request(batchId)).Result;
                if (batch is null)
                {
                    continue;
                }

                batch.IsDefault = false;
                batch.OwnerLoginName = destinationUser.LoginName;

                var batchHistory = new RavenBatchHistory
                {
                    HistoryType = BatchHistoryType.AssignedTo,
                    EventDate = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                    UserLoginName = currentUser.LoginName,
                    OtherUser = destinationUser.LoginName,
                    Comment = requestComment
                };

                batch.History.Add(batchHistory);

                _mediator.Send(new SaveBatchInRavenDb.Request(batch)).Wait();
                if (!EnvironmentExtensions.IsBuildServer())
                {
                    if (settings.Item2.IsValid && !string.IsNullOrEmpty(destinationUser.Email))
                    {
                        var destinationUserPermissions = _mediator.Send(new GetUserPermissionsAngular.Request(destinationUser)).Result;
                        if (EnvironmentExtensions.IsProductionServer() ||
                            (EnvironmentExtensions.IsTestServer() && (destinationUserPermissions.IsAdmin || _mediator.CurrentUserPermissions().IsAdmin)) ||
                            (EnvironmentExtensions.IsProgrammerBox() && destinationUserPermissions.IsAdmin))
                        {
                            var replyToUser = currentUser.Email;
                            var subject = currentUser.DisplayName + " assigned batch: " + batch.Name;
                            var url = "http://" + Core.Constants.ServerName + Core.Constants.Routes.BatchEdit(batch.BatchId);
                            var comment = $"{batchHistory.EventDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC()}: {batchHistory.Comment}";
                            var body = Environment.NewLine + Environment.NewLine + comment + Environment.NewLine + Environment.NewLine + url + Environment.NewLine + Environment.NewLine + "Note: You must be connected to the MVBA network to view this batch" + Environment.NewLine;
                            _mediator.Send(new SendEmail.Request(new[] { destinationUser.Email }, subject, body, NotificationSeverity.Info, replyToUser)).Wait();
                        }
                    }
                }
            }

            var message = "Batch" + (requestBatchIds.Count == 1 ? " was" : "es were") + " assigned to " + destinationUser.DisplayName;
            var batchListModel = _mediator.Send(new ListBatchesForUserAngular.Request()).Result;
            batchListModel.Alert = Alert.Success(message);
            return batchListModel;
        }

        protected override BatchListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BatchListModel
                {
                    Alert = alert
                };
            }
            if (string.IsNullOrEmpty(request.UserKey))
            {
                return new BatchListModel
                {
                    Alert = Alert.Failure(Error_PleasePickAUser)
                };
            }

            if (request.BatchIds.Count == 0)
            {
                return new BatchListModel
                {
                    Alert = Alert.Failure(Error_PleaseChooseOneOrMoreBatches)
                };
            }
            var destinationUser = _repository.TryGet(new TryGetUserByLoginNameResolveAlias.Request(request.UserKey));
            if (destinationUser is null)
            {
                return new BatchListModel
                {
                    Alert = Alert.Failure(Error_PleasePickAnExistingUser)
                };
            }
            return Assign(destinationUser, request.BatchIds, request.Comment);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchListModel>
        {
            [TsNotNull, NotNull, ValidationFieldRequiredMessage("Please pick a user.")]
            public string UserKey { get; set; } = "";
            [TsNotNull, NotNull, ValidationFieldRequiredMessage("Please pick one or more batches.")]
            public IList<string> BatchIds { get; set; } = new List<string>();
            [TsNull, CanBeNull]
            public string Comment { get; set; }
        }
    }
}