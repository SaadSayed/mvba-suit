using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;

using TypeGen.Core.TypeAnnotations;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateBTotalsPrioritiesAngular : RequestHandler<UpdateBTotalsPrioritiesAngular.Request, Alert>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBTotalsPrioritiesAngular(
            IRepository repository,
            IDropDownListValueService dropDownListValueService,
            IMediator mediator)
        {
            _repository = repository;
            _dropDownListValueService = dropDownListValueService;
            _mediator = mediator;
        }

        private Alert Update(Jurisdiction jurisdiction, IList<string> requestSortOrder)
        {
            var jurisdictionBTotalsBucketPriorities = _dropDownListValueService.GetBTotalPrioritiesForJurisdictionOrderedByDisplayOrderNumber(jurisdiction).ToList();
            var defaultOrder = jurisdictionBTotalsBucketPriorities
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => x.BTotalsBucketType)
                .ToList();
            var bTotalsBucketsByPriority = requestSortOrder
                .Select(BTotalsBucketType.GetFor).Concat(new[] { BTotalsBucketType.Default })
                .ToList();

            var notification = Notification.Empty;
            var priorityChanged = Enumerable.Range(0, defaultOrder.Count).Any(x => defaultOrder[x] != bTotalsBucketsByPriority[x]);
            if (priorityChanged)
            {
                for (var i = 0; i < requestSortOrder.Count; i++)
                {
                    var j = i;
                    var jurisdictionBTotalsBucketPriority = jurisdictionBTotalsBucketPriorities.FirstOrDefault(x => x.BTotalsBucketType.Key == requestSortOrder[j]);
                    if (!(jurisdictionBTotalsBucketPriority is null))
                    {
                        jurisdictionBTotalsBucketPriority.DisplayOrderNumber = j + 1;
                    }
                }

                jurisdiction.BTotalPriorities.NormalizeDisplayOrderNumbers();
                var defaultItem = jurisdictionBTotalsBucketPriorities.Single(x => x.BTotalsBucketType == BTotalsBucketType.Default);
                defaultItem.DisplayOrderNumber = 1000;
                foreach (var priority in jurisdictionBTotalsBucketPriorities)
                {
                    _repository.Save(priority);
                }

                notification = _mediator.SaveToSqlServer(jurisdiction).ToNotification();
            }

            return notification.ToAlert("B-Totals report bucket priorities updated.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var currentUserPermissions = _mediator.CurrentUserPermissions();
            var canChangeLookupData = currentUserPermissions.ToChangeLookupData;

            if (!canChangeLookupData)
            {
                return Alert.Failure("You don't have permission to change Lookup data.");
            }

            var canChangeBtotalsBuckets = currentUserPermissions.ToChangeBTotalsBuckets;

            if (!canChangeBtotalsBuckets)
            {
                return Alert.Failure("You don't have permission to change B-Totals report bucket priorities.");
            }
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Id); // checked
            return Update(jurisdiction, request.SortOrder);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(BTotalsBucketType))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}