using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateBTotalsPrioritiesReact : RequestHandler<UpdateBTotalsPrioritiesReact.Request, ReactResponseListModel<JurisdictionBTotalsBucketPriorityReactModel>>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBTotalsPrioritiesReact(
            IRepository repository,
            IDropDownListValueService dropDownListValueService,
            IMediator mediator)
        {
            _repository = repository;
            _dropDownListValueService = dropDownListValueService;
            _mediator = mediator;
        }

        private ReactResponseListModel<JurisdictionBTotalsBucketPriorityReactModel> Update(Jurisdiction jurisdiction, IList<string> requestSortOrder)
        {
            var jurisdictionBTotalsBucketPriorities = _dropDownListValueService.GetBTotalPrioritiesForJurisdictionOrderedByDisplayOrderNumber(jurisdiction).ToList();
            var existingBTotalsPrioritiesInOrder = jurisdictionBTotalsBucketPriorities
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => x.BTotalsBucketType)
                .ToList();
            var requestBTotalsPrioritiesInOrder = requestSortOrder
                .Select(BTotalsBucketType.GetFor).Where(x=>x != BTotalsBucketType.Default).ToList();
            foreach (var defaultPriority in existingBTotalsPrioritiesInOrder.Where(x => !requestBTotalsPrioritiesInOrder.Contains(x)))
            {
                requestBTotalsPrioritiesInOrder.Add(defaultPriority);
            }

            var notification = Notification.Empty;
            var priorityChanged = Enumerable.Range(0, existingBTotalsPrioritiesInOrder.Count).Any(x => existingBTotalsPrioritiesInOrder[x] != requestBTotalsPrioritiesInOrder[x]);

            if (priorityChanged)
            {
                var priorityLookup = jurisdictionBTotalsBucketPriorities
                    .ToDictionary(x => x.BTotalsBucketType);
                for (var i = 0; i < requestBTotalsPrioritiesInOrder.Count; i++)
                {
                    var key = requestBTotalsPrioritiesInOrder[i];

                    if (priorityLookup.TryGetValue(key, out var priorityToUpdate))
                    {
                        // i is the zero-based index, so the order number is i + 1.
                        priorityToUpdate.DisplayOrderNumber = i + 1;
                    }
                }

                var defaultItem = jurisdictionBTotalsBucketPriorities.Single(x => x.BTotalsBucketType == BTotalsBucketType.Default);
                defaultItem.DisplayOrderNumber = 1000;
                foreach (var priority in jurisdictionBTotalsBucketPriorities.OrderBy(x=>x.DisplayOrderNumber))
                {
                    if (!jurisdiction.BTotalPriorities.Contains(priority))
                    {
                        jurisdiction.BTotalPriorities.Add(priority);
                    }

                    _repository.Save(priority);
                }

                notification = _mediator.SaveToSqlServer(jurisdiction).ToNotification();
            }

            var models = _dropDownListValueService.GetBTotalPrioritiesForJurisdictionOrderedByDisplayOrderNumber(jurisdiction).Select(ConvertToJurisdictionReactModel.GetJurisdictionBTotalsBucketPriorityReactModel).ToList();
            return new ReactResponseListModel<JurisdictionBTotalsBucketPriorityReactModel>
            {
                Items = models,
                Alert = notification.ToAlert("B-Totals report bucket priorities updated.")
            };
        }

        protected override ReactResponseListModel<JurisdictionBTotalsBucketPriorityReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<JurisdictionBTotalsBucketPriorityReactModel>
                {
                    Alert = alert
                };
            }
            var currentUserPermissions = _mediator.CurrentUserPermissions();
            var canChangeLookupData = currentUserPermissions.ToChangeLookupData;

            if (!canChangeLookupData)
            {
                return new ReactResponseListModel<JurisdictionBTotalsBucketPriorityReactModel>
                {
                    Alert = Alert.Failure("You don't have permission to change Lookup data.")
                };
            }

            var canChangeBtotalsBuckets = currentUserPermissions.ToChangeBTotalsBuckets;

            if (!canChangeBtotalsBuckets)
            {
                return new ReactResponseListModel<JurisdictionBTotalsBucketPriorityReactModel>
                {
                    Alert = Alert.Failure("You don't have permission to change B-Totals report bucket priorities.")
                };
            }
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Key); // checked
            return Update(jurisdiction, request.SortOrder);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<JurisdictionBTotalsBucketPriorityReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string Key { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(BTotalsBucketType))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}