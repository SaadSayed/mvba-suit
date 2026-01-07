using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Pacer
{
    [UsedImplicitly]
    public sealed class ParsePacerDataPhone : RequestHandler<ParsePacerDataPhone.Request, Phone>
    {
        public static Phone Parse(string line)
        {
            var digits = new string((line ?? "").Where(char.IsDigit).ToArray());
            if (digits.Length == 10)
            {
                digits = digits.Substring(0, 3) + "-" + digits.Substring(3, 3) + "-" + digits.Substring(6);
            }

            var phone = new Phone
            {
                Number = digits
            };
            return phone;
        }

        protected override Phone Handle(Request request)
        {
            return Parse(request.Line);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Phone>
        {
            public Request(string line)
            {
                Line = line;
            }

            public string Line { get; }
        }
    }
}