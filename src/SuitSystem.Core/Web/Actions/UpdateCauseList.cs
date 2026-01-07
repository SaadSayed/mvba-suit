using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UpdateCauseList : RequestHandler<UpdateCauseList.Request, CauseListModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCauseList(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private CauseListModel Update(IReadOnlyCollection<CauseListItemUpdateModel> requestItems)
        {
            var causeListControlNumber = requestItems
                .Select(x => x.Id)
                .Select(x => _mediator.TryGetSuitCase(x))
                .Where(x => null != x)
                .Select(x => x.CauseListControlNumber)
                .First(x => null != x); // making an assumption here

            var originalCauseListModel = _mediator.Send(new ListCauseLists.Request(causeListControlNumber)).Result;
            var original = originalCauseListModel.Items.ToDictionary(x=>x.Id);
            var result = new CauseListModel
            {
                HasRowErrors = false,
                CourtTypes = originalCauseListModel.CourtTypes,
                Validation = originalCauseListModel.Validation,
                ClassName = originalCauseListModel.ClassName,
                CauseListControlNumber = originalCauseListModel.CauseListControlNumber,
                FilingCounty = originalCauseListModel.FilingCounty,
                PlaintiffStyling = originalCauseListModel.PlaintiffStyling
            };

            foreach (var item in requestItems.Where(x => !x.Inactive))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var found = original.TryGetValue(item.Id, out var updated);
#if DEBUG
                if (!found)
                {
                    continue; // should only happen in real-data test
                }
#endif

                updated.CourtType = item.CourtType?.Key is null ? null : new KeyValue(item.CourtType.Key, CourtType.GetFor(item.CourtType.Key).Description);
                updated.CourtNumber.SelectedValue = updated.CourtNumber.Values.FirstOrDefault(x => x.Id == item.CourtNumber?.SelectedValue?.Id);
                updated.FileDate = item.FileDate.TryGetDate();
                updated.Inactive = item.Inactive;
                updated.CauseNumber = item.CauseNumber;
                result.Items.Add(updated);
                Alert alert;
                if (string.IsNullOrEmpty(item.CauseNumber) && !(item.FileDate is null))
                {
                    alert = UpdateCase(item);
                    if (!alert.IsSuccess())
                    {
                        result.HasRowErrors = true;
                        updated.Alert = alert;
                    }

                    continue;
                }

                if (item.CourtType?.Key is null || string.IsNullOrEmpty(item.CourtType.Key))
                {
                    updated.Alert = Alert.Failure("Court Type cannot be empty");
                    result.HasRowErrors = true;
                    continue;
                }

                if (item.CourtNumber?.SelectedValue is null)
                {
                    updated.Alert = Alert.Failure("Court Number cannot be empty");
                    result.HasRowErrors = true;
                    continue;
                }

                if (item.CourtNumber?.SelectedValue.Id == 0)
                {
                    updated.Alert = Alert.Failure("Court Number must be selected");
                    result.HasRowErrors = true;
                    continue;
                }

                if (item.FileDate is null)
                {
                    updated.Alert = Alert.Failure("Date Filed cannot be empty");
                    result.HasRowErrors = true;
                    continue;
                }

                if (item.CauseNumber is null)
                {
                    updated.Alert = Alert.Failure("Cause Number cannot be empty");
                    result.HasRowErrors = true;
                    continue;
                }

                alert = UpdateCase(item);
                if (!alert.IsSuccess())
                {
                    result.HasRowErrors = true;
                    updated.Alert = alert;
                }
            }

            result.Alert = result.HasRowErrors
                ? Alert.Failure("There were errors saving some or all the cases. Please update the cases based on corresponding error and try again.")
                : Alert.Success("Cause List successfully updated.");

            return result;
        }

        private Alert UpdateCase(CauseListItemUpdateModel item)
        {
            var @case = _mediator.GetSuitCase(item.Id); // checked

            @case.CauseNumber = item.CauseNumber is null || item.CauseNumber.Trim().Length == 0 ? null : item.CauseNumber.Trim();
            @case.FileDate = item.FileDate.TryGetDate(); // checked
            var (stateCourt, stateCourtAlert) = _mediator.TryGetStateCourtOrAlert(item.CourtNumber?.SelectedValue?.Id.ToString());
            if (stateCourt is null)
            {
                return Alert.Failure(stateCourtAlert.Text);
            }
            @case.FilingCourt = stateCourt;
            @case.FilingCourtType = CourtType.GetFor(item.CourtType?.Key); // checked
            if (!(@case.CauseNumber is null) && @case.FileDate.HasValue && !(@case.FilingCounty is null) && !(@case.FilingCourt is null) && !(@case.FilingCourtType is null))
            {
                _ravenDbMessageRepository.Save(new UpdateCaseFilingInfoAsync.Request(@case.Id, @case.CauseNumber, @case.FileDate, @case.FilingCounty.Key, stateCourt.Id, item.CourtType?.Key), _mediator.CurrentUser().LoginName);
            }

            return _mediator.SaveToSqlServer(@case);
        }

        protected override CauseListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CauseListModel
                {
                    Alert = alert
                };
            }

            var items = request.Items.Where(x => !x.Inactive).ToList();

            foreach (var item in items)
            {
                if (!item.IsValidRequestComponent(out var componentAlert))
                {
                    return new CauseListModel
                    {
                        Alert = componentAlert
                    };
                }
            }

            return Update(items);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CauseListModel>, IHaveCauseListAfterActionFields
        {
            [TsNotNull]
            public IList<CauseListItemUpdateModel> Items { get; set; } = new List<CauseListItemUpdateModel>();
        }
    }
}