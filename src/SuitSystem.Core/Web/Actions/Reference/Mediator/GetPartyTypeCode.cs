using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetPartyTypeCode : RequestHandler<GetPartyTypeCode.Request, EFileTexasPartyTypeConfiguration>
    {
        private static EFileTexasPartyTypeConfiguration Get(CodeWithTypeModel codeModel, EFileTexasFilingType filingType, EFileTexasConfigurationType eFileTexasConfigurationType)
        {
            return new EFileTexasPartyTypeConfiguration
            {
                Code = codeModel.Code.Key,
                Name = StripRequired(codeModel.Code.Value, codeModel.Code.Required),
                FilingType = filingType,
                CaseType = eFileTexasConfigurationType,
                PartyType = SuitCaseEntityType.GetFor(codeModel.Type)
            };
        }

        private static string StripRequired(string value, bool required)
        {
            if (required && value?.EndsWith(" *") == true)
            {
                value = value.TrimEnd(' ', '*');
            }

            return value;
        }

        protected override EFileTexasPartyTypeConfiguration Handle(Request request)
        {
            return Get(request.CodeModel, request.FilingType, request.EFileTexasConfigurationType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasPartyTypeConfiguration>
        {
            public Request(CodeWithTypeModel codeModel, EFileTexasFilingType filingType, EFileTexasConfigurationType eFileTexasConfigurationType)
            {
                CodeModel = codeModel;
                FilingType = filingType;
                EFileTexasConfigurationType = eFileTexasConfigurationType;
            }

            public CodeWithTypeModel CodeModel { get; }
            public EFileTexasFilingType FilingType { get; }
            public EFileTexasConfigurationType EFileTexasConfigurationType { get; }
        }
    }
}