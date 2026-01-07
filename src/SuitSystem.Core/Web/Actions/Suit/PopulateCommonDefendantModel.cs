using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Converters;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class PopulateCommonDefendantModel : RequestHandler<PopulateCommonDefendantModel.Request, DefendantAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateCommonDefendantModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DefendantAngularModel Populate(RavenSuitCase suitCase, CommonDefendant commonDefendant, int requestDisplayOrderNumber, int defendantId)
        {
            if (commonDefendant is null)
            {
                commonDefendant = new CommonDefendant();
            }

            var ravenDefendant = commonDefendant.MapTo<RavenSuitCaseDefendant>();
            ravenDefendant.DefendantId = defendantId;
            ravenDefendant.DisplayOrderNumber = requestDisplayOrderNumber;
            ravenDefendant.MailingAddress = _mediator.Send(new TryConvertDomainAddressWithCountryToRavenAddressWithCountry.Request(commonDefendant.MailingAddress)).Result;
            ravenDefendant.ServiceAddress = _mediator.Send(new TryConvertDomainAddressWithCountryAndCountyToRavenAddressWithCountryAndCounty.Request(commonDefendant.ServiceAddress)).Result;

            foreach (var tract in suitCase.GetActiveTracts())
            {
                tract.DefendantIds = tract.DefendantIds.Concat(new[] { ravenDefendant.DefendantId }).ToArray();
            }

            return _mediator.Send(new ConvertToSuitCaseDefendantModel.Request(ravenDefendant, suitCase)).Result;
        }

        protected override DefendantAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DefendantAngularModel
                {
                    Alert = alert
                };
            }
            var @case = _mediator.GetSuitCase(request.CaseId); // checked
            var suitCase = _mediator.TryGetSuitCaseFromRavenDb(@case.Id);
            if (suitCase is null)
            {
                return new DefendantAngularModel
                {
                    Alert = Alert.Failure("Could not find case " + request.CaseId + " in RavenDB.")
                };
            }

            var commonDefendant = _mediator.GetCommonDefendant(request.CommonDefendantId); // checked
            var defendantId = 0;
            if (!string.IsNullOrEmpty(request.DefendantId) && request.DefendantId != "0")
            {
                var (defendant, defendantAlert) = _mediator.TryGetDefendantOrAlert(request.DefendantId);
                if (defendant is null)
                {
                    return new DefendantAngularModel
                    {
                        Alert = defendantAlert
                    };
                }

                defendantId = defendant.Id;
            }

            return Populate(suitCase, commonDefendant, request.DisplayOrderNumber, defendantId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DefendantAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendant))]
            public string CommonDefendantId { get; set; } = "";
            [TsNull, CanBeNull] // could be "0" ValidationType(typeof(Defendant))
            public string DefendantId { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; } = "";
            public int DisplayOrderNumber { get; set; }
        }
    }
}