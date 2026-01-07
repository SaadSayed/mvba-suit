using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSubjurisdictionModel : RequestHandler<ConvertToSubjurisdictionModel.Request, SubjurisdictionModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSubjurisdictionModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SubjurisdictionModel Convert(Subjurisdiction source)
        {
            var penaltyAndInterestRates = _mediator.Send(new GetAllPenaltyAndInterestRates.Request()).Result
                .GroupBy(x => x.Name).Select(x => x.First()) // names are overloaded, show each name once
                .ToDictionary(x => x.Name, x => x);

            var model = new SubjurisdictionModel
            {
                Id = source.Id,
                Key = source.Key,
                ContractSortName = source.ContractSortName,
                ContractLongName = source.ContractLongName,
                ContractShortName = source.ContractShortName,
                Active = source.Active,
                IsClient = source.IsClient,
                SuitName = source.SuitName,
                DisplayOrderNumber = source.DisplayOrderNumber,
                PenaltyAndInterestRate = _mediator.Send(new GetPenaltyAndInterestRatesDropDownList.Request(string.IsNullOrEmpty(source.PenaltyAndInterestRateName) ? null : penaltyAndInterestRates[source.PenaltyAndInterestRateName])).Result,
                SubjurisdictionCode = source.SubjurisdictionCode,
                SelfCollect = source.SelfCollect,
                JurisdictionId = source.Jurisdiction.Id,
                JurisdictionKey = source.Jurisdiction.Key,
                JurisdictionName = source.Jurisdiction.ContractSortName,
                Entity = _mediator.Send(new GetEntitiesDropDownList.Request(source.Entity, source.Jurisdiction)).Result,
                AttorneyFeeRate = source.AttorneyFeeRate,
                BankruptcyCollectionFeeRate = source.BankruptcyCollectionFeeRate,
                IsReport = source.IsReport,
                IsSelectForProcessing = source.IsSelectForProcessing,
                Fee3311Rate = source.Fee3311Rate,
                Fee3311Enabled = source.Fee3311Enabled,
                ContractStatus = _mediator.Send(new GetContractStatusesDropDownList.Request(source.ContractStatus)).Result,
                CollectionFees = source.SubjurisdictionCollectionFees
                    .OrderBy(x => x.EffectiveYear)
                    .Select(x => _mediator.Send(new ConvertToSubjurisdictionCollectionFeeModel.Request(x)).Result)
                    .ToList(),
                SubjurisdictionDataloadComment = _mediator.Send(new TryGetSubjurisdictionDataloadCommentByKey.Request(source.Key)).Result?.Comment,
                SubjurisdictionType = _mediator.Send(new GetSubjurisdictionTypesDropDownList.Request(source.SubjurisdictionType)).Result
            };

            var jurisdiction = source.Jurisdiction;
            var subjurisdictions = jurisdiction.Subjurisdictions.Where(x => x.Active == source.Active).ToArray();
            var previous = subjurisdictions.Previous(source, source);
            var next = subjurisdictions.Next(source, source);
            model.Previous = new PreviousNext(previous.Id, previous.ContractSortName, previous.DisplayOrderNumber < source.DisplayOrderNumber && previous.Active == source.Active);
            model.Next = new PreviousNext(next.Id, next.ContractSortName, next.DisplayOrderNumber > source.DisplayOrderNumber && next.Active == source.Active);

            return model;
        }

        protected override SubjurisdictionModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubjurisdictionModel>
        {
            public Request([NotNull] Subjurisdiction source)
            {
                Source = source;
            }

            [NotNull]
            public Subjurisdiction Source { get; }
        }
    }
}