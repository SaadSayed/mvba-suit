using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseCoPlaintiffModel : RequestHandler<ConvertToSuitCaseCoPlaintiffModel.Request, SuitCoPlaintiffModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseCoPlaintiffModel(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        private SuitCoPlaintiffModel Convert(Party source)
        {
            var @case = source.Case;
            var model = Initialize(@case);
            model.Id = source.Id;
            var values = _mediator.Send(new GetAllCoPlaintiffsForTheCountiesInTheCase.Request(@case, source)).Result.OrderBy(x => x.Name).Select(x => new KeyValue(x.Id, x.Name)).ToList();
            model.CoPlaintiff = new DropDownListModel
            {
                SelectedValue = values.FirstOrDefault(x => x.Id == source.CoPlaintiff?.Id),
                Values = values
            };
            model.IsCaseDeactivated = source.Case.Inactive;
            model.IsDeactivated = source.Inactive || model.IsCaseDeactivated;
            model.CanBeDeleted = !model.IsDeactivated;
            var activeCoPlaintiffs = @case.CoPlaintiffs.Where(x => !x.Inactive).ToArray();
            var previous = activeCoPlaintiffs.Previous(source, source);
            var next = activeCoPlaintiffs.Next(source, source);
            model.Previous = new PreviousNext(previous.Id, previous.Name, previous.DisplayOrderNumber < source.DisplayOrderNumber && previous.Inactive == source.Inactive);
            model.Next = new PreviousNext(next.Id, next.Name, next.DisplayOrderNumber > source.DisplayOrderNumber && next.Inactive == source.Inactive);

            return model;
        }

        private SuitCoPlaintiffModel Convert(Case @case)
        {
            return Initialize(@case);
        }

        private SuitCoPlaintiffModel Initialize(Case @case)
        {
            var model = new SuitCoPlaintiffModel
            {
                CaseId = @case.Id,
                CaseDetails = @case.GetCaseDetails(),
                CoPlaintiff = new DropDownListModel
                {
                    Values = _mediator.Send(new GetAllCoPlaintiffsForTheCountiesInTheCase.Request(@case)).Result.OrderBy(x => x.Name).Select(x => new KeyValue(x.Id, x.Name)).ToList()
                }
            };
            var validations = _validationService.For<SuitCoPlaintiffModel, SuitCoPlaintiffModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);

            return model;
        }

        protected override SuitCoPlaintiffModel Handle(Request request)
        {
            if (!(request.Case is null))
            {
                return Convert(request.Case);
            }

            return Convert(request.Party);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCoPlaintiffModel>
        {
            public Request(Party party)
            {
                Party = party;
            }

            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
            public Party Party { get; }
        }
    }
}