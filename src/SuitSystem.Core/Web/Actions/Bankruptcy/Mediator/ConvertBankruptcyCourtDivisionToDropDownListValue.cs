using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertBankruptcyCourtDivisionToDropDownListValue : RequestHandler<ConvertBankruptcyCourtDivisionToDropDownListValue.Request, string>
    {
        private const string NullDropDownListValue = ConvertNullBankruptcyCourtDropDownListValueToNull.NullDropDownListValue;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertBankruptcyCourtDivisionToDropDownListValue(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Convert(BankruptcyCourt bankruptcyCourt)
        {
            if (bankruptcyCourt is null)
            {
                return NullDropDownListValue;
            }

            if (string.IsNullOrEmpty(bankruptcyCourt.Division))
            {
                if (bankruptcyCourt.Id > 0)
                {
                    return _mediator.Send(new ConvertNullBankruptcyCourtToDropDownListValue.Request(bankruptcyCourt.Division)).Result;
                }
            }

            return bankruptcyCourt.Division ?? "";
        }

        protected override string Handle(Request request)
        {
            return Convert(request.BankruptcyCourt);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(BankruptcyCourt bankruptcyCourt)
            {
                BankruptcyCourt = bankruptcyCourt;
            }

            public BankruptcyCourt BankruptcyCourt { get; }
        }
    }
}