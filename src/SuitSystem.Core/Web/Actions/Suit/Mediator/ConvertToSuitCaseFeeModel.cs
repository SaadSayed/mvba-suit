using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseFeeModel : RequestHandler<ConvertToSuitCaseFeeModel.Request, CaseFeeModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseFeeModel(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        private CaseFeeModel Convert(CaseFee source)
        {
            var @case = source.Case;
            var model = Initialize(@case);
            model.Id = source.Id;
            model.CaseFeeType.SelectedValue = GetSuitCaseFeeTypesDropDownList.GetItem(source.Type);
            model.Paid = source.Paid;
            model.Payee = source.Payee;
            model.Amount = source.Amount;
            model.DisplayOrderNumber = source.DisplayOrderNumber;
            model.Description = source.Description;
            model.IsDeactivated = @case.Inactive;

            var caseFees = @case.CaseFees.ToArray();
            var previous = caseFees.Previous(source, source);
            var next = caseFees.Next(source, source);
            model.Previous = new PreviousNext(previous.Id, previous.Type.Description, previous.DisplayOrderNumber < source.DisplayOrderNumber);
            model.Next = new PreviousNext(next.Id, next.Type.Description, next.DisplayOrderNumber > source.DisplayOrderNumber);

            return model;
        }

        private CaseFeeModel Convert(Case source)
        {
            return Initialize(source);
        }

        private CaseFeeModel Initialize(Case @case)
        {
            var defaultCaseFeeType = SuitCaseFeeType.GetDefault();
            var caseFeeModel = new CaseFeeModel
            {
                CaseId = @case.Id,
                CaseDetails = @case.GetCaseDetails(),
                CaseFeeType = _mediator.Send(new GetSuitCaseFeeTypesDropDownList.Request(defaultCaseFeeType)).Result,
                Description = defaultCaseFeeType.DefaultDescription,
                Payee = defaultCaseFeeType.Payee,
                IsDeactivated = @case.Inactive
            };
            var validations = _validationService.For<CaseFee, CaseFeeModel>().GetValidations(caseFeeModel);
            caseFeeModel.Validation = new ValidationModel(validations);
            return caseFeeModel;
        }

        protected override CaseFeeModel Handle(Request request)
        {
            return !(request.CaseFee is null)
                ? Convert(request.CaseFee)
                : Convert(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CaseFeeModel>
        {
            public Request(CaseFee caseFee)
            {
                CaseFee = caseFee;
            }

            public Request(Case @case)
            {
                Case = @case;
            }

            public CaseFee CaseFee { get; }
            public Case Case { get; }
        }
    }
}