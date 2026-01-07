using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GetEFileTexasFilingEnvelopeOptionalServicesAngular : RequestHandler<GetEFileTexasFilingEnvelopeOptionalServicesAngular.Request, OptionalServicesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasFilingEnvelopeOptionalServicesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private OptionalServicesModel Get(Case @case, LegalDocument legalDocument, string requestCourtCode)
        {
            var documentFilingCode = ConvertCaseToCivilCaseFiling.GetDocumentFilingCode(@case, legalDocument);
            IList<SimpleEFileTexasCode> optionalServices;
            try
            {
                var result = GetEFileTexasOptionalServiceCodes(requestCourtCode, documentFilingCode??"");
                optionalServices = result.Item1 ?? Array.Empty<SimpleEFileTexasCode>();
            }
            catch
            {
                optionalServices = Array.Empty<SimpleEFileTexasCode>();
            }


            var model = new OptionalServicesModel();
            {
                model.OptionalServices = optionalServices
                    .Select(GetSimpleEFileTexasCodeModel)
                    .ToList();
            }

            return model;
        }

        private static SimpleEFileTexasCodeModel GetSimpleEFileTexasCodeModel(SimpleEFileTexasCode x)
        {
            return new SimpleEFileTexasCodeModel
            {
                Name = string.IsNullOrEmpty(x.Fee) ? x.Name : $"{x.Name} ({x.Fee})",
                Code = x.Code,
                FilingType = x.FilingType,
                HasMultiplier = x.HasMultiplier,
                IsRequired = x.IsRequired
            };
        }

        private Tuple<IList<SimpleEFileTexasCode>, Notification> GetEFileTexasOptionalServiceCodes(string courtCode, string filingCode)
        {
            if (string.IsNullOrEmpty(courtCode))
            {
                return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), Notification.Empty);
            }

            var result = _mediator.Send(new GetEFileTexasOptionalServices.Request(courtCode, filingCode)).Result;
            return result;
        }

        protected override OptionalServicesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new OptionalServicesModel
                {
                    Alert = alert
                };
            }
            var @case = _mediator.GetSuitCase(request.CaseId); // checked
            var legalDocument = _mediator.GetLegalDocument(request.LegalDocument.Id); // checked

            return Get(@case, legalDocument, request.CourtCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<OptionalServicesModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; [UsedImplicitly] set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(LegalDocument))]
            public SelectedValueWithId LegalDocument { get; [UsedImplicitly] set; } = new SelectedValueWithId();
            [TsNull, CanBeNull]
            public string CourtCode { get; [UsedImplicitly] set; }
        }
    }
}