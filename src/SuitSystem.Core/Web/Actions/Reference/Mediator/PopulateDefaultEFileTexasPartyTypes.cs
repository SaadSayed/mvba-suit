using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateDefaultEFileTexasPartyTypes : RequestHandler<PopulateDefaultEFileTexasPartyTypes.Request>
    {
        private static void Populate(EFileTexasModelWithType partyTypeConfiguration, EFileTexasModelWithType defaultPartyTypeConfiguration)
        {
            foreach (var partyTypeCode in partyTypeConfiguration.Codes)
            {
                var defaultCodeForPartyType = defaultPartyTypeConfiguration.Codes.FirstOrDefault(x => x.Type == partyTypeCode.Type);
                if (defaultCodeForPartyType is null)
                {
                    continue;
                }

                {
                    var code = partyTypeConfiguration.Values.FirstOrDefault(x => StripRequired(x.Value, x.Required) == defaultCodeForPartyType.Code.Value);
                    if (!(code is null))
                    {
                        partyTypeCode.Code.Key = code.Key;
                        partyTypeCode.Code.Value = StripRequired(code.Value, code.Required);
                    }
                }
            }
        }

        private static string StripRequired(string value, bool required)
        {
            if (required && value?.EndsWith(" *") == true)
            {
                value = value.Substring(0, value.LastIndexOf('*') - 1);
            }

            return value;
        }

        protected override void Handle(Request request)
        {
            Populate(request.PartyTypeConfiguration, request.DefaultPartyTypeConfiguration);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(EFileTexasModelWithType partyTypeConfiguration, EFileTexasModelWithType defaultPartyTypeConfiguration)
            {
                PartyTypeConfiguration = partyTypeConfiguration;
                DefaultPartyTypeConfiguration = defaultPartyTypeConfiguration;
            }

            public EFileTexasModelWithType PartyTypeConfiguration { get; }
            public EFileTexasModelWithType DefaultPartyTypeConfiguration { get; }
        }
    }
}