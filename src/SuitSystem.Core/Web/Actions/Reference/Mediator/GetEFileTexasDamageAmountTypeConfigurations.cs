using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasDamageAmountTypeConfigurations : RequestHandler<GetEFileTexasDamageAmountTypeConfigurations.Request, List<EFileTexasDamageAmountTypeConfiguration>>
    {
        public static List<EFileTexasDamageAmountTypeConfiguration> Get(EFilingConfigurationModel eFilingConfigurationModel)
        {
            if (eFilingConfigurationModel.DamageAmountType?.Codes is null)
            {
                return new List<EFileTexasDamageAmountTypeConfiguration>();
            }

            var filingType = EFileTexasFilingType.GetFor(eFilingConfigurationModel.FilingType);
            var list = eFilingConfigurationModel.DamageAmountType.Codes
                .Where(IsValidCode)
                .Select(damageAmountTypeCode => GetDamageAmountTypeCode(damageAmountTypeCode, filingType))
                .ToList();
            return list;
        }

        private static EFileTexasDamageAmountTypeConfiguration GetDamageAmountTypeCode(CodeWithTypeModel codeModel, EFileTexasFilingType filingType)
        {
            return new EFileTexasDamageAmountTypeConfiguration
            {
                Code = codeModel.Code.Key,
                Name = codeModel.Code.Value,
                FilingType = filingType,
                DamageAmountType = DamageAmountType.GetFor(codeModel.Type)
            };
        }

        private static bool IsValidCode(CodeWithTypeModel codeModel)
        {
            return GetEFileTexasTaxWarrantPartyTypeConfigurations.IsValidCode(codeModel);
        }

        protected override List<EFileTexasDamageAmountTypeConfiguration> Handle(Request request)
        {
            return Get(request.EFilingConfigurationModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<EFileTexasDamageAmountTypeConfiguration>>
        {
            public Request(EFilingConfigurationModel eFilingConfigurationModel)
            {
                EFilingConfigurationModel = eFilingConfigurationModel;
            }

            public EFilingConfigurationModel EFilingConfigurationModel { get; }
        }
    }
}