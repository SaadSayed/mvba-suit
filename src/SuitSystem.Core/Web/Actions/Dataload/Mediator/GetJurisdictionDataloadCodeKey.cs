using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class GetJurisdictionDataloadCodeKey : RequestHandler<GetJurisdictionDataloadCodeKey.Request, JurisdictionDataloadCodeKey>
    {
        private static JurisdictionDataloadCodeKey Convert(string key)
        {
            var list = key.Split('_');
            var jurisdictionDataloadCodeKey = new JurisdictionDataloadCodeKey
            {
                JurisdictionKey = list[0],
                MappingCodeType = MappingCodeType.GetFor(list[1])
            };
            if (list.Length > 2)
            {
                jurisdictionDataloadCodeKey.OurCode = list[2];
                jurisdictionDataloadCodeKey.TheirCode = list[3];
            }

            return jurisdictionDataloadCodeKey;
        }

        protected override JurisdictionDataloadCodeKey Handle(Request request)
        {
            return Convert(request.JurisdictionDataloadCodeKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<JurisdictionDataloadCodeKey>
        {
            public Request(string jurisdictionDataloadCodeKey)
            {
                JurisdictionDataloadCodeKey = jurisdictionDataloadCodeKey;
            }

            public string JurisdictionDataloadCodeKey { get; }
        }
    }
}