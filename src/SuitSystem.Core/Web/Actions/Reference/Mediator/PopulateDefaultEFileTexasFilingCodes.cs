using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateDefaultEFileTexasFilingCodes : RequestHandler<PopulateDefaultEFileTexasFilingCodes.Request>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateDefaultEFileTexasFilingCodes(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Populate(EFileTexasModel courtCode, EFileTexasModelWithType filingCodeConfiguration, EFileTexasModelWithType defaultFilingCodeConfiguration)
        {
            foreach (var filingCode in filingCodeConfiguration.Codes)
            {
                var defaultCodeForLegalDocument = defaultFilingCodeConfiguration.Codes.FirstOrDefault(x => x.LegalDocumentId == filingCode.LegalDocumentId);
                if (defaultCodeForLegalDocument is null)
                {
                    continue;
                }

                {
                    var code = filingCodeConfiguration.Values.FirstOrDefault(x => x.Value == defaultCodeForLegalDocument.Code.Value);
                    if (code is null)
                    {
                        continue;
                    }

                    {
                        filingCode.Code.Key = code.Key;
                        filingCode.Code.Value = code.Value;

                        var eFileTexasConfigurations = GetEFileTexasConfigurationValues(new SuitSystem.Core.Service.eFileTexas.GetEFileTexasDocumentTypes.Request(courtCode.Code.Key, filingCode.Code.Key));
                        filingCode.DocumentType.Values = eFileTexasConfigurations.Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();
                        var documentCode = filingCode.DocumentType.Values.FirstOrDefault(x => x.Value == defaultCodeForLegalDocument.DocumentType.Code.Value);
                        if (!(documentCode is null))
                        {
                            filingCode.DocumentType.Code.Key = documentCode.Key;
                            filingCode.DocumentType.Code.Value = documentCode.Value;
                        }
                    }
                }
            }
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
            Populate(request.CourtCode, request.FilingCodeConfiguration, request.DefaultFilingCodeConfiguration);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(EFileTexasModel courtCode, EFileTexasModelWithType filingCodeConfiguration, EFileTexasModelWithType defaultFilingCodeConfiguration)
            {
                CourtCode = courtCode;
                FilingCodeConfiguration = filingCodeConfiguration;
                DefaultFilingCodeConfiguration = defaultFilingCodeConfiguration;
            }

            public EFileTexasModel CourtCode { get; }
            public EFileTexasModelWithType FilingCodeConfiguration { get; }
            public EFileTexasModelWithType DefaultFilingCodeConfiguration { get; }
        }
    }
}