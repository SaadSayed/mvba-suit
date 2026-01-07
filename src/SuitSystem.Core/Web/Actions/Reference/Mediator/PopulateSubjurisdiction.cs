using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateSubjurisdiction : RequestHandler<PopulateSubjurisdiction.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateSubjurisdiction(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private Alert Populate(IHavePopulateSubjurisdictionFields source, Subjurisdiction subjurisdiction)
        {
            if (!source.IsValid<Subjurisdiction>(out var alert))
            {
                return alert;
            }

            subjurisdiction.ContractLongName = source.ContractLongName;
            subjurisdiction.ContractShortName = source.ContractShortName;
            subjurisdiction.ContractSortName = source.ContractSortName;

            {
                var contractStatus = ContractStatus.GetFor(source.ContractStatus.SelectedValue?.Key);
                if (contractStatus is null)
                {
                    return Alert.GetIdInvalidForEnumAlert<ContractStatus>(source.ContractStatus.SelectedValue?.Key??"", "Contract Status");
                }
                subjurisdiction.ContractStatus = contractStatus;
            }

            {
                // ReSharper disable once AssignNullToNotNullAttribute
                subjurisdiction.SubjurisdictionType = null;
                if (!(source.SubjurisdictionType.SelectedValue is null) && !string.IsNullOrEmpty(source.SubjurisdictionType.SelectedValue.Key))
                {
                    var subjurisdictionType = SubjurisdictionType.GetFor(source.SubjurisdictionType.SelectedValue.Key);
                    if (subjurisdictionType is null)
                    {
                        return Alert.GetIdInvalidForEnumAlert<SubjurisdictionType>(source.SubjurisdictionType.SelectedValue.Key??"", "Subjurisdiction Type");
                    }
                    subjurisdiction.SubjurisdictionType = subjurisdictionType;
                }
            }

            subjurisdiction.SuitName = source.SuitName ?? "";
            subjurisdiction.SelfCollect = source.SelfCollect;

            {
                if (source.Entity?.SelectedValue?.Id is null || source.Entity.SelectedValue.Id == 0) // todo
                {
                    subjurisdiction.Entity = null;
                }
                else
                {
                    var entity = _mediator.GetEntity(source.Entity.SelectedValue.Id); // checked
                    subjurisdiction.Entity = entity;
                }
            }

            subjurisdiction.IsReport = source.IsReport;

            var calculationFieldChanged = source.IsClient != subjurisdiction.IsClient;
            subjurisdiction.IsClient = source.IsClient;

            if (source.PenaltyAndInterestRate?.SelectedValue?.Key != subjurisdiction.PenaltyAndInterestRateName)
            {
                if (!(source.PenaltyAndInterestRate?.SelectedValue?.Key is null) && !string.IsNullOrEmpty(source.PenaltyAndInterestRate.SelectedValue.Key))
                {
                    var matches = _mediator.GetPenaltyAndInterestRatesByName(source.PenaltyAndInterestRate.SelectedValue.Key);
                    if (!matches.Any())
                    {
                        return Alert.Failure("'"+ source.PenaltyAndInterestRate.SelectedValue.Key+"' is not a valid Penalty and Interest Rate name");
                    }
                }
                calculationFieldChanged = true;
                subjurisdiction.PenaltyAndInterestRateName = source.PenaltyAndInterestRate?.SelectedValue?.Key;
            }

            var attorneyFeeRate = source.AttorneyFeeRate.TryGetDecimal();
            if (attorneyFeeRate != subjurisdiction.AttorneyFeeRate)
            {
                calculationFieldChanged = true;
                subjurisdiction.AttorneyFeeRate = attorneyFeeRate.Value;
            }

            if (subjurisdiction.PenaltyAndInterestRateName == "NC")
            {
                if (0 != subjurisdiction.BankruptcyCollectionFeeRate)
                {
                    calculationFieldChanged = true;
                    subjurisdiction.BankruptcyCollectionFeeRate = 0;
                }
            }
            else
            {
                var bankruptcyCollectionFeeRate = source.BankruptcyCollectionFeeRate.TryGetDecimal();
                if (bankruptcyCollectionFeeRate != subjurisdiction.BankruptcyCollectionFeeRate)
                {
                    calculationFieldChanged = true;
                    subjurisdiction.BankruptcyCollectionFeeRate = bankruptcyCollectionFeeRate.Value;
                }
            }

            calculationFieldChanged |= source.IsSelectForProcessing != subjurisdiction.IsSelectForProcessing;
            subjurisdiction.IsSelectForProcessing = source.IsSelectForProcessing;

            var fee3311Rate = source.Fee3311Rate.TryGetDecimal();
            if (fee3311Rate != subjurisdiction.Fee3311Rate)
            {
                calculationFieldChanged = true;
                subjurisdiction.Fee3311Rate = fee3311Rate.Value;
            }

            calculationFieldChanged |= source.Fee3311Enabled != subjurisdiction.Fee3311Enabled;
            subjurisdiction.Fee3311Enabled = source.Fee3311Enabled;

            if (!(source.CollectionFees is null) && source.CollectionFees.Any())
            {
                var lookup = subjurisdiction.SubjurisdictionCollectionFees.ToDictionary(x => x.Id, x => x);
                foreach (var collectionFee in source.CollectionFees)
                {
                    if (!lookup.TryGetValue(collectionFee.Id.ToInt32(), out var match)) // checked that id is int
                    {
                        return Alert.Failure("Cannot find Collection Fee with id '"+collectionFee.Id+"'");
                    }

                    var year = collectionFee.EffectiveYear.GetYear(); // checked
                    if (year != match.EffectiveYear)
                    {
                        calculationFieldChanged = true;
                        match.EffectiveYear = year;
                    }

                    var rate = collectionFee.CollectionFeeRate.GetDecimal(); // range checked
                    if (rate != match.CollectionFeeRate)
                    {
                        calculationFieldChanged = true;
                        match.CollectionFeeRate = rate;
                    }
                }
            }
            else if (subjurisdiction.SubjurisdictionCollectionFees.Any())
            {
                calculationFieldChanged = true; // removed them all
                subjurisdiction.SubjurisdictionCollectionFees.Clear();
            }

            if (calculationFieldChanged && !(subjurisdiction.Jurisdiction is null))
            {
                var request = new RecalculateTaxesForJurisdictionOrSubjurisdictionAsync.Request(subjurisdiction.Jurisdiction.JurisdictionCode, reason:RecalculateTaxesForJurisdictionOrSubjurisdictionAsync.RecalcReasonFieldChanged);
                var currentDateTime = _mediator.CurrentDateTime();
                var runAt = currentDateTime.AddMinutes(5);
                _ravenDbMessageRepository.Save(request,
                    _mediator.CurrentUser().LoginName,
                    runAt > currentDateTime ? runAt : (DateTime?)null,
                    nameof(RecalculateTaxesForJurisdictionOrSubjurisdictionAsync) + "_" + subjurisdiction.Jurisdiction.Key);
            }

            var dataloadComment = _mediator.Send(new TryGetSubjurisdictionDataloadCommentByKey.Request(subjurisdiction.Key)).Result;
            if (dataloadComment is null && !string.IsNullOrEmpty(source.SubjurisdictionDataloadComment))
            {
                dataloadComment = new SubjurisdictionDataloadComment
                {
                    SubjurisdictionKey = subjurisdiction.Key
                };
            }

            if (!(dataloadComment is null))
            {
                dataloadComment.Comment = source.SubjurisdictionDataloadComment;
                _mediator.Send(new SaveSubjurisdictionDataloadCommentToRavenDb.Request(dataloadComment)).Wait();
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Subjurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateSubjurisdictionFields source, Subjurisdiction subjurisdiction)
            {
                Source = source;
                Subjurisdiction = subjurisdiction;
            }

            public IHavePopulateSubjurisdictionFields Source { get; }
            public Subjurisdiction Subjurisdiction { get; }
        }
    }
}