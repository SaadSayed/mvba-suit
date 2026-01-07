using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateCaseFeeAngular : RequestHandler<CreateCaseFeeAngular.Request, AngularResponseModel<CaseFeeModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCaseFeeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<CaseFeeModel> Save(Case @case, IHavePopulateCaseFeeFields request)
        {
            var caseFee = new CaseFee();

            var populateAlert = _mediator.Send(new PopulateSuitCaseFee.Request(request, caseFee)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<CaseFeeModel>(null, populateAlert);
            }

            caseFee.Case = @case;
            @case.CaseFees.Add(caseFee);

            var notification = _mediator.SaveToSqlServer(caseFee);
            var alert = notification.BuildAlert<CaseFee>(Operation.Save);
            var model = _mediator.Send(new ConvertToSuitCaseFeeModel.Request(caseFee)).Result;
            return new AngularResponseModel<CaseFeeModel>(model, alert);
        }

        protected override AngularResponseModel<CaseFeeModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<CaseFeeModel>(null, alert);
            }

            var @case = _mediator.GetSuitCase(request.CaseId); // checked

            return Save(@case, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<CaseFeeModel>>, IHavePopulateCaseFeeFields
        {
            [TsNotNull]
            public string Amount { get; set; } = "";
            [TsNull]
            public string CaseFeeTypeKey { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; } = "";
            [TsNull]
            public string Description { get; set; }
            public bool Paid { get; set; }
            [TsNull]
            public string Payee { get; set; }
        }
    }
}