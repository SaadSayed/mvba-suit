using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertNullBankruptcyCourtToDropDownListValue : RequestHandler<ConvertNullBankruptcyCourtToDropDownListValue.Request, string>
    {
        private const string NullDropDownListValue = ConvertNullBankruptcyCourtDropDownListValueToNull.NullDropDownListValue;

        private static string Convert(string value)
        {
            return value ?? NullDropDownListValue;
        }

        protected override string Handle(Request request)
        {
            return Convert(request.BankruptcyCourtKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string bankruptcyCourtKey)
            {
                BankruptcyCourtKey = bankruptcyCourtKey;
            }

            public string BankruptcyCourtKey { get; }
        }
    }
}