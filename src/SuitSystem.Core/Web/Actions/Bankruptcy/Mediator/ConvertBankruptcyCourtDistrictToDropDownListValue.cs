using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertBankruptcyCourtDistrictToDropDownListValue : RequestHandler<ConvertBankruptcyCourtDistrictToDropDownListValue.Request, string>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string NullDropDownListValue = ConvertNullBankruptcyCourtDropDownListValueToNull.NullDropDownListValue;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertBankruptcyCourtDistrictToDropDownListValue(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [NotNull]
        private string Convert(BankruptcyCourt bankruptcyCourt)
        {
            if (bankruptcyCourt is null)
            {
                return NullDropDownListValue;
            }

            if (string.IsNullOrEmpty(bankruptcyCourt.District))
            {
                if (bankruptcyCourt.Id > 0)
                {
                    return _mediator.Send(new ConvertNullBankruptcyCourtToDropDownListValue.Request(bankruptcyCourt.District)).Result;
                }
            }

            return bankruptcyCourt.District ?? "";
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