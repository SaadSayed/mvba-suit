using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainBankruptcyCaseToRavenBankruptcyCase : RequestHandler<ConvertDomainBankruptcyCaseToRavenBankruptcyCase.Request, RavenBankruptcyCase>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainBankruptcyCaseToRavenBankruptcyCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public RavenBankruptcyCase Convert(BankruptcyCase item)
        {
            var result = item.MapTo<RavenBankruptcyCase>(x => x.Id);
            result.BankruptcyCaseId = item.Id;
            result.AssetType = item.AssetType.AssetTypeForSearch.Key;

            result.CaseNumber = item.CaseNumber;
            result.DateFiled = item.DateFiled.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.CreatedBy = item.CreatedBy.LoginName;
            result.CreateDate = item.CreateDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.ChapterType = item.ChapterType.Key;
            result.ChapterConversionDate = item.ChapterConversionDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.Status = item.Status.Key;
            result.StatusDate = item.StatusDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.SuitsLastChecked = item.SuitsLastChecked.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.TaxesLastChecked = item.TaxesLastChecked.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.HasPropertyAccounts = item.BankruptcyTracts.Select(x => x.BankruptcyPropertyAccounts).Any();
            result.CourtId = item.Court.Id;
            result.SigningAttorney = item.SigningAttorney.LoginName;
            result.CaseAlert = item.CaseAlert;

            result.History = item.BankruptcyCaseHistory
                .Select(x => _mediator.Send(new ConvertDomainBankruptcyHistoryToRavenBankruptcyHistory.Request(x)).Result)
                .ToArray();
            result.Attorneys = item.Attorneys
                .Select(x => _mediator.Send(new TryConvertDomainBankruptcyAttorneyToRavenBankruptcyAttorney.Request(x)).Result)
                .ToArray();
            result.OtherBusinessNames = item.OtherBusinessNames
                .Select(x => _mediator.Send(new ConvertDomainAlternateBusinessNameToRavenBankruptcyDebtorDBA.Request(x)).Result)
                .Where(x => !string.IsNullOrEmpty(x.Name))
                .ToArray();
            result.Participants = item.Participants
                .Select(x => _mediator.Send(new ConvertDomainParticipantToRavenBankruptcyParticipant.Request(x)).Result)
                .ToArray();
            result.Claimants = item.Claimants
                .Select(x => _mediator.Send(new ConvertDomainClaimantToRavenBankruptcyClaimant.Request(x)).Result)
                .ToArray();
            result.LinkedCases = item.Cases.Select(x => x.Id).ToArray();
            return result;
        }

        protected override RavenBankruptcyCase Handle(Request request)
        {
            return Convert(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyCase>
        {
            public Request(BankruptcyCase @case)
            {
                Case = @case;
            }

            public BankruptcyCase Case { get; }
        }
    }
}