using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertNullBankruptcyCourtDropDownListValueToNull : RequestHandler<ConvertNullBankruptcyCourtDropDownListValueToNull.Request, string>
    {
        public const string NullDropDownListValue = "-NONE-";

        [CanBeNull]
        private static string Convert(string value)
        {
            if (value is NullDropDownListValue)
            {
                return null;
            }

            return value;
        }

        protected override string Handle(Request request)
        {
            return Convert(request.DropDownListValue);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string dropDownListValue)
            {
                DropDownListValue = dropDownListValue;
            }

            public string DropDownListValue { get; }
        }
    }
}