using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToPhone : RequestHandler<ConvertToPhone.Request, Phone>
    {
        protected override Phone Handle(Request request)
        {
            var phone = new Phone
            {
                Number = request.Number is null || request.Number.Length == 0 ? request.Number : new string(request.Number.Where(char.IsDigit).ToArray()),
                Extension = request.Extension
            };
            if (phone.Number?.StartsWith("1") ?? false)
            {
                phone.Number = phone.Number.Substring(1);
            }

            return phone;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Phone>
        {
            public Request([CanBeNull] AngularPhoneModel angularPhoneModel)
            {
                Number = angularPhoneModel?.Number;
                Extension = angularPhoneModel?.Extension;
            }

            public Request([CanBeNull] ReactPhoneModel reactPhoneModel)
            {
                Number = reactPhoneModel?.Number;
                Extension = reactPhoneModel?.Extension;
            }
            public Request([CanBeNull] RequestPhoneModel phoneModel)
            {
                Number = phoneModel?.Number;
                Extension = phoneModel?.Extension;
            }

            [CanBeNull]
            public string Number { get; }
            [CanBeNull]
            public string Extension { get; }
        }
    }
}