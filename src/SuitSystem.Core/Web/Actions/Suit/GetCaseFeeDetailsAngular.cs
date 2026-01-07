using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GetCaseFeeDetailsAngular : RequestHandler<GetCaseFeeDetailsAngular.Request, CaseFeeDetailsRequest>
    {
        private static CaseFeeDetailsRequest GetDetails(SuitCaseFeeType caseFeeType)
        {
            var result = new CaseFeeDetailsRequest
            {
                Description = caseFeeType.DefaultDescription,
                Payee = caseFeeType.Payee
            };
            return result;
        }

        protected override CaseFeeDetailsRequest Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CaseFeeDetailsRequest
                {
                    Alert = alert
                };
            }

            var caseFeeType = SuitCaseFeeType.GetFor(request.CaseFeeType).OrDefault();
            return GetDetails(caseFeeType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CaseFeeDetailsRequest>
        {
            [TsNull, CanBeNull, ValidationType(typeof(SuitCaseFeeType))]
            public string CaseFeeType { get; set; }
        }
    }
}