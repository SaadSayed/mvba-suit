using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ShareWorkingSetsWithUserAngular : RequestHandler<ShareWorkingSetsWithUserAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ShareWorkingSetsWithUserAngular(
            IRepository repository,
            IMediator mediator,
            ISaveService saveService)
        {
            _repository = repository;
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert Share(User destinationUser, List<WorkingSet> workingSets, string requestComment)
        {
            var currentUser = _mediator.CurrentUser();

            var settings = _mediator.Send(new LoadEmailSettings.Request()).Result;
            var currentDateTime = _mediator.CurrentDateTime();

            foreach (var workingSet in workingSets)
            {
                var destinationUSerWorkingSets = _mediator.Send(new GetWorkingSetsForUserAngular.Request(destinationUser)).Result;
                var destinationWorkingSetName = workingSet.Name;
                if (destinationUSerWorkingSets.Items.Any(x => x.Name == workingSet.Name))
                {
                    var formattedDate = DateTime.Now.DisplayAs_19760923_UNDERSCORE_211532();
                    destinationWorkingSetName = $"{workingSet.Name}_{formattedDate}";
                }

                var newWorkingSet = new WorkingSet
                {
                    Name = destinationWorkingSetName,
                    IsCurrent = false,
                    Owner = destinationUser,
                    CreatedBy = workingSet.CreatedBy,
                    SharedBy = currentUser,
                    SharedDate = currentDateTime,
                    CreateDate = workingSet.CreateDate,
                    ReferenceId = workingSet.ReferenceId,
                    WorkingSetType = workingSet.WorkingSetType,
                    Comment = requestComment??""
                };
                var theirWorkingSets = _mediator.Send(new GetWorkingSetsForUserOrderedByDisplayOrderNumber.Request(destinationUser)).Result.ToList();
                newWorkingSet.DisplayOrderNumber = theirWorkingSets.LastOrDefault()?.DisplayOrderNumber ?? 0;

                var alert = _saveService.Save(newWorkingSet);

                if (!alert.IsSuccess())
                {
                    return alert;
                }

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
                            var subject = currentUser.DisplayName + " shared working set: " + workingSet.Name;
                            var url = "http://" + Core.Constants.ServerName + Core.Constants.Routes.WorkingSetEdit(workingSet.Id);
                            var comment = $"{newWorkingSet.SharedDate}: {requestComment}";
                            var body = Environment.NewLine + Environment.NewLine + comment + Environment.NewLine + Environment.NewLine + url + Environment.NewLine + Environment.NewLine + "Note: You must be connected to the MVBA network to view this working set" + Environment.NewLine;
                            _mediator.Send(new SendEmail.Request(new[] { destinationUser.Email }, subject, body, NotificationSeverity.Info, replyToUser)).Wait();
                        }
                    }
                }
            }

            return Alert.Success("Working Set(s) have been successfully shared with the selected user.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            if (!request.IsValid<WorkingSet>(out var domainAlert)) // checks comment length
            {
                return domainAlert;
            }

            // ReSharper disable once PossibleNullReferenceException
            var destinationUser = _repository.TryGet(new TryGetUserByLoginNameResolveAlias.Request(request.User.SelectedValue.Key)); // checked not null
            if (destinationUser is null)
            {
                return Alert.Failure("Please pick an existing user.");
            }

            var workingSets = new List<WorkingSet>();
            foreach (var workingSetId in request.WorkingSetIds)
            {
                var workingSet = _mediator.GetWorkingSet(workingSetId); // checked
                workingSets.Add(workingSet);
            }

            return Share(destinationUser, workingSets, request.Comment);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IAmValidatable
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(WorkingSet)), ValidationFieldLabel("Working Set")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> WorkingSetIds { get; set; } = new List<string>();
            [TsNotNull, NotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey User { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull, CanBeNull]
            public string Comment { get; set; }
        }
    }
}