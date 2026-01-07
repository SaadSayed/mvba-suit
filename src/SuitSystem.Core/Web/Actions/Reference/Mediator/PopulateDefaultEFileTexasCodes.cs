using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateDefaultEFileTexasCodes : RequestHandler<PopulateDefaultEFileTexasCodes.Request>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateDefaultEFileTexasCodes(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Populate(EFilingConfigurationModel eFilingConfiguration, EFilingConfigurationModel defaultConfiguration)
        {
            if (eFilingConfiguration.FilingType == EFileTexasFilingType.Initial.Key && defaultConfiguration.FilingType == EFileTexasFilingType.Initial.Key)
            {
                eFilingConfiguration.EFilingEnabled = defaultConfiguration.EFilingEnabled;
                eFilingConfiguration.EFilingLinkEnabled = defaultConfiguration.EFilingLinkEnabled;
                eFilingConfiguration.RemovePunctuationForCauseNumberSearch = defaultConfiguration.RemovePunctuationForCauseNumberSearch;
            }

            var courtCode = eFilingConfiguration.CourtCode.Values.FirstOrDefault(x => x.Value == defaultConfiguration.CourtCode.Code.Value);
            if (courtCode is null)
            {
                return;
            }

            eFilingConfiguration.CourtCode.Code.Key = courtCode.Key;
            eFilingConfiguration.CourtCode.Code.Value = courtCode.Value;

            eFilingConfiguration.FilerType.Values = GetEFileTexasConfigurationValues(new SuitSystem.Core.Service.eFileTexas.GetEFileTexasFilerTypeCodes.Request(courtCode.Key)).Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();
            var filerType = eFilingConfiguration.FilerType.Values.FirstOrDefault(x => x.Value == defaultConfiguration.FilerType.Code.Value);
            if (!(filerType is null))
            {
                eFilingConfiguration.FilerType.Code.Key = filerType.Key;
                eFilingConfiguration.FilerType.Code.Value = filerType.Value;
            }

            eFilingConfiguration.CaseCategory.Values = GetEFileTexasConfigurationValues(new SuitSystem.Core.Service.eFileTexas.GetEFileTexasCaseCategories.Request(courtCode.Key)).Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();
            var caseCategory = eFilingConfiguration.CaseCategory.Values.FirstOrDefault(x => x.Value == defaultConfiguration.CaseCategory.Code.Value);
            if (caseCategory is null)
            {
                return;
            }

            eFilingConfiguration.CaseCategory.Code.Key = caseCategory.Key;
            eFilingConfiguration.CaseCategory.Code.Value = caseCategory.Value;

            eFilingConfiguration.CaseTypes.Values = GetEFileTexasConfigurationValues(new SuitSystem.Core.Service.eFileTexas.GetEFileTexasCaseTypes.Request(courtCode.Key, caseCategory.Key, true)).Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();

            var suitCaseType = eFilingConfiguration.CaseTypes.Values.FirstOrDefault(x => x.Value == defaultConfiguration.CaseTypes.SuitCode.Code.Value);
            if (!(suitCaseType is null))
            {
                eFilingConfiguration.CaseTypes.SuitCode.Code.Key = suitCaseType.Key;
                eFilingConfiguration.CaseTypes.SuitCode.Code.Value = suitCaseType.Value;
            }

            var taxWarrantCaseType = eFilingConfiguration.CaseTypes.Values.FirstOrDefault(x => x.Value == defaultConfiguration.CaseTypes.TaxWarrantCode.Code.Value);
            if (!(taxWarrantCaseType is null))
            {
                eFilingConfiguration.CaseTypes.TaxWarrantCode.Code.Key = taxWarrantCaseType.Key;
                eFilingConfiguration.CaseTypes.TaxWarrantCode.Code.Value = taxWarrantCaseType.Value;
            }

            if (eFilingConfiguration.FilingType == EFileTexasFilingType.Initial.Key && defaultConfiguration.FilingType == EFileTexasFilingType.Initial.Key)
            {
                eFilingConfiguration.RemedyType.Values = GetEFileTexasConfigurationValues(new GetEFileTexasRemedyCodes.Request(courtCode.Key, caseCategory.Key)).Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();
                var remedyType = eFilingConfiguration.RemedyType.Values.FirstOrDefault(x => x.Value == defaultConfiguration.RemedyType.Code.Value);
                if (!(remedyType is null))
                {
                    eFilingConfiguration.RemedyType.Code.Key = remedyType.Key;
                    eFilingConfiguration.RemedyType.Code.Value = remedyType.Value;
                }

                eFilingConfiguration.DamageAmountType.Values = GetEFileTexasConfigurationValues(new GetEFileTexasDamageAmountCodes.Request(courtCode.Key, caseCategory.Key)).Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();
                foreach (var defaultCode in defaultConfiguration.DamageAmountType.Codes)
                {
                    var damageAmountType = eFilingConfiguration.DamageAmountType.Codes.FirstOrDefault(x => x.Type == defaultCode.Type);
                    var code = eFilingConfiguration.DamageAmountType.Values.FirstOrDefault(x => x.Value == defaultCode.Code.Value);
                    if (!(code is null) && !(damageAmountType is null))
                    {
                        damageAmountType.Code.Key = code.Key;
                        damageAmountType.Code.Value = code.Value;
                    }
                }
            }

            _mediator.Send(new PopulateDefaultEFileTexasCaseTypeCodes.Request(eFilingConfiguration, defaultConfiguration)).Wait();
        }

        private Tuple<IList<T>, Notification> GetEFileTexasConfigurationValues<T>(IRequest<Tuple<IList<T>, Notification>> request)
            where T : IEFileTexasCode
        {
            Tuple<IList<T>, Notification> eFileTexasConfigurations;
            try
            {
                eFileTexasConfigurations = _mediator.Send(request).Result;
            }
            catch (Exception exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                eFileTexasConfigurations = _mediator.Send(request).Result;
            }

            return eFileTexasConfigurations;
        }

        private static CodeModel GetCodeModel(string code, string name, bool required = false)
        {
            return new CodeModel
            {
                Key = code,
                Value = name,
                Required = required
            };
        }

        protected override void Handle(Request request)
        {
            Populate(request.EFilingConfiguration, request.DefaultConfiguration);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(EFilingConfigurationModel eFilingConfiguration, EFilingConfigurationModel defaultConfiguration)
            {
                EFilingConfiguration = eFilingConfiguration;
                DefaultConfiguration = defaultConfiguration;
            }

            public EFilingConfigurationModel EFilingConfiguration { get; }
            public EFilingConfigurationModel DefaultConfiguration { get; }
        }
    }
}