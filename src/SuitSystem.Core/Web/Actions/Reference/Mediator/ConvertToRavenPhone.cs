using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToRavenPhone : RequestHandler<ConvertToRavenPhone.Request, RavenPhone>
    {
        [NotNull]
        protected override RavenPhone Handle(Request request)
        {
            return new RavenPhone
            {
                Number = string.IsNullOrEmpty(request.Number)
                    ? request.Number
                    : new string(request.Number.Where(char.IsDigit).ToArray()),
                Extension = request.Extension
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenPhone>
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

            public Request([CanBeNull] RequestPhoneModel reactPhoneModel)
            {
                Number = reactPhoneModel?.Number;
                Extension = reactPhoneModel?.Extension;
            }

            [CanBeNull]
            public string Number { get; }
            [CanBeNull]
            public string Extension { get; }
        }
    }
}