using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class AddEFileConfigurationCodeIfValid : RequestHandler<AddEFileConfigurationCodeIfValid.Request, bool>
    {
        private static bool Set(ICollection<EFileTexasConfiguration> eFileTexasConfigurations, CodeModel codeModel, EFileTexasFilingType filingType, EFileTexasConfigurationType configurationType)
        {
            if (!IsValidCode(codeModel))
            {
                return false;
            }

            eFileTexasConfigurations.Add(GetCode(codeModel, filingType, configurationType));
            return true;
        }

        private static bool IsValidCode(CodeModel codeModel)
        {
            return string.IsNullOrEmpty(codeModel?.Key) == false;
        }

        private static EFileTexasConfiguration GetCode(CodeModel codeModel, EFileTexasFilingType filingType, EFileTexasConfigurationType eFileTexasConfigurationType)
        {
            return new EFileTexasConfiguration
            {
                Code = codeModel.Key,
                Name = codeModel.Value,
                FilingType = filingType,
                ConfigurationType = eFileTexasConfigurationType
            };
        }

        protected override bool Handle(Request request)
        {
            return Set(request.EFileTexasConfigurations, request.CodeModel, request.FilingType, request.ConfigurationType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(ICollection<EFileTexasConfiguration> eFileTexasConfigurations, CodeModel codeModel, EFileTexasFilingType filingType, EFileTexasConfigurationType configurationType)
            {
                EFileTexasConfigurations = eFileTexasConfigurations;
                CodeModel = codeModel;
                FilingType = filingType;
                ConfigurationType = configurationType;
            }

            public ICollection<EFileTexasConfiguration> EFileTexasConfigurations { get; }
            public CodeModel CodeModel { get; }
            public EFileTexasFilingType FilingType { get; }
            public EFileTexasConfigurationType ConfigurationType { get; }
        }
    }
}