using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ListCauseLists : RequestHandler<ListCauseLists.Request, CauseListModel>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCauseLists(
            IRepository repository,
            IValidationService validationService,
            IMediator mediator)
        {
            _repository = repository;
            _validationService = validationService;
            _mediator = mediator;
        }

        private CauseListModel List(string causeListControlNumber)
        {
            var cases = _repository.GetAll(new GetAllCasesWithCauseListControlNumberQuery(causeListControlNumber)).ToList();
            var firstCase = cases.FirstOrDefault();
            var county = firstCase?.FilingCounty;
            var model = new CauseListModel
            {
                CauseListControlNumber = causeListControlNumber,
                FilingCounty = GetCountiesDropDownList.GetItem(county),
                PlaintiffStyling = firstCase?.PlaintiffStyling,
                Items = cases
                    .OrderBy(x => x.CauseListDisplayOrderNumber)
                    .ThenBy(x => x.DateCreated)
                    .Select(ConvertCase)
                    .ToList(),
                CourtTypes = _mediator.Send(new GetCourtTypesDropDownList.Request()).Result.Values.ToKeyValue().ToList()
            };
            var validations = _validationService.For<CauseListModel, CauseListModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            if (model.Items.Count == 0)
            {
                model.Alert = Alert.Failure("Cause List doesn't exist. Please verify if the Cause List is valid.");
            }

            return model;
        }

        private CauseListItemModel ConvertCase(Case x)
        {
            var filingCourt = x.FilingCourt ?? new StateCourt();
            return new CauseListItemModel
            {
                Id = x.Id.ToString(),
                Inactive = x.Inactive,
                CauseNumber = x.CauseNumber,
                DefendantStyling = x.DefendantStyling,
                ControlNumber = x.ControlNumber,
                FileDate = x.FileDate,
                CourtType = new KeyValue(x.FilingCourtType?.Key, x.FilingCourtType?.Description),
                CourtNumber = new DropDownListModel
                {
                    SelectedValue = new KeyValue(filingCourt.Id, filingCourt.CourtNumber),
                    Values = _mediator.Send(new GetActiveStateCourtsAndCaseCourtInCountyOrderedByCourtNumber.Request(x.FilingCounty, x.FilingCourt)).Result
                        .Where(y => y.CourtType == x.FilingCourtType)
                        .Select(y => new KeyValue(y.Id, y.CourtNumber)).ToList()
                }
            };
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

            return List(request.CauseListControlNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CauseListModel>
        {
            public Request(string causeListControlNumber)
            {
                CauseListControlNumber = causeListControlNumber;
            }

            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string CauseListControlNumber { get; }
        }
    }
}