using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasFilingCode : RequestHandler<GetEFileTexasFilingCode.Request, FilingCodeModel>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasFilingCode(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private FilingCodeModel Get(SelectedEFilingCodes selectedEFilingCodes)
        {
            var filingType = EFileTexasFilingType.GetFor(selectedEFilingCodes.FilingType);
            var county = _mediator.GetCounty(selectedEFilingCodes.CountyId);
            var filingCode = new FilingCodeModel
            {
                County = GetCountiesDropDownList.GetItem(county),
                CourtCode = selectedEFilingCodes.CourtCode,
                LegalDocumentId = selectedEFilingCodes.LegalDocumentId
            };

            if (filingType is null)
            {
                filingCode.Alert = Alert.Failure("No Filing Type specified!");
                return filingCode;
            }

            Tuple<IList<SimpleEFileTexasCode>, Notification> eFileTexasConfigurations;
            try
            {
                eFileTexasConfigurations = _mediator.GetFilingCodes(selectedEFilingCodes.CourtCode, selectedEFilingCodes.CaseCategoryCode, selectedEFilingCodes.CaseTypeCode, filingType);
            }
            catch (Exception ex)
            {
                efileErrorsLogger.Error("Exception while filtering efiletexas filing codes for court " + selectedEFilingCodes.CourtCode + " case type " + selectedEFilingCodes.CaseTypeCode + " filing type " + filingType + ":" + ex.Message);
                eFileTexasConfigurations = _mediator.GetFilingCodes(selectedEFilingCodes.CourtCode, selectedEFilingCodes.CaseCategoryCode, selectedEFilingCodes.CaseTypeCode, filingType);
            }

            var eFileTexasConfigurationType = EFileTexasConfigurationType.GetFor(selectedEFilingCodes.EFileTexasConfigurationType);
            EFileTexasFilingCodeConfiguration eFileTexasFilingCodeConfiguration;
            if (selectedEFilingCodes.StateCourtId is null)
            {
                filingCode.Description = county.Name;
                eFileTexasFilingCodeConfiguration = county.EFileTexasFilingCodeConfigurations.FirstOrDefault(x => x.StateCourt is null && x.CaseType == eFileTexasConfigurationType && x.LegalDocument.Id == selectedEFilingCodes.LegalDocumentId);
            }
            else
            {
                var stateCourt = _mediator.GetStateCourt(selectedEFilingCodes.StateCourtId.Value);
                filingCode.StateCourt = new KeyValue(stateCourt.Id, stateCourt.GetCourtDescription());
                filingCode.Description = $"{stateCourt.GetCourtDescription()} ({county.Name})";
                // ReSharper disable once PossibleNullReferenceException
                eFileTexasFilingCodeConfiguration = stateCourt.EFileTexasFilingCodeConfigurations.FirstOrDefault(x => x.County.Id == county.Id && x.CaseType == eFileTexasConfigurationType && x.LegalDocument.Id == selectedEFilingCodes.LegalDocumentId);
            }

            if (!eFileTexasConfigurations.Item2.IsValid)
            {
                return filingCode;
            }

            filingCode.Values = eFileTexasConfigurations.Item1.Select(x => GetCodeModel(x.Code, x.Name)).ToList();
            if (!(eFileTexasFilingCodeConfiguration is null))
            {
                var code = selectedEFilingCodes.CompareNameOnly
                    ? filingCode.Values.FirstOrDefault(x => x.Value == eFileTexasFilingCodeConfiguration.Name)
                    : filingCode.Values.FirstOrDefault(x => x.Key == eFileTexasFilingCodeConfiguration.Code && x.Value == eFileTexasFilingCodeConfiguration.Name);
                if (!(code is null))
                {
                    filingCode.Code.Key = code.Key;
                    filingCode.Code.Value = code.Value;
                    filingCode.Code.Id = eFileTexasFilingCodeConfiguration.Id;
                    selectedEFilingCodes.FilingCode = code.Key;
                    selectedEFilingCodes.CodeId = eFileTexasFilingCodeConfiguration.Id;
                    filingCode.DocumentType = _mediator.Send(new GetEFileTexasDocumentTypesAngular.Request(selectedEFilingCodes)).Result;
                }
                else
                {
                    filingCode.Code.Alert = SetCodeNotFoundAlert($"{eFileTexasFilingCodeConfiguration.Name} ({eFileTexasFilingCodeConfiguration.EFileTexasDocumentTypeName})");
                }
            }

            return filingCode;
        }

        private static Alert SetCodeNotFoundAlert(string code)
        {
            return Alert.Failure(code);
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

        protected override FilingCodeModel Handle(Request request)
        {
            return Get(request.SelectedEFilingCodes);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FilingCodeModel>
        {
            public Request(SelectedEFilingCodes selectedEFilingCodes)
            {
                SelectedEFilingCodes = selectedEFilingCodes;
            }

            public SelectedEFilingCodes SelectedEFilingCodes { get; }
        }
    }
}