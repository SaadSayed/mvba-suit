using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyParticipantAngularModel : RequestHandler<ConvertToBankruptcyParticipantAngularModel.Request, BankruptcyParticipantAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyParticipantAngularModel(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        public BankruptcyParticipantAngularModel Convert(Participant participant)
        {
            var participantType = participant.ParticipantType.OrDefault();
            var model = Convert(participant.BankruptcyCase, participantType.Key);
            model.Id = participant.Id;
            model.Name = participant.Name;
            model.CorporateTaxId = participant.CorporateTaxId;
            model.SSN = participant.SSN;
            model.Email = participant.Email;
            var proseAttorney = participant.Attorneys.FirstOrDefault(x => x.IsProSe);
            model.IsProSe = !(proseAttorney is null);
            model.Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request(participant.Address)).Result;
            model.AKAs = participant.OtherNames.Where(y => y.NameType == AlternateNameType.AKA).Select(y => y.Name).Join("\n");
            model.FKAs = participant.OtherNames.Where(y => y.NameType == AlternateNameType.FKA).Select(y => y.Name).Join("\n");
            if (!(participant.ServiceType is null))
            {
                model.ServiceType.SelectedValue = GetBankruptcyServiceTypeDropDownList.GetItem(participant.ServiceType);
            }

            if (participant.ParticipantType == BankruptcyParticipantType.Custom)
            {
                model.ParticipantType.SelectedValue = GetParticipantTypesDropDownList.GetItem(BankruptcyParticipantType.Custom);
                model.CustomParticipantType = string.IsNullOrEmpty(participant.CustomParticipantType) ? BankruptcyParticipantType.Custom.Description : participant.CustomParticipantType;
                model.Rules = new ParticipantRules
                {
                    IsCustom = true
                };
            }
            else
            {
                model.ParticipantType.SelectedValue = GetParticipantTypesDropDownList.GetItem(participantType);
                var bankruptcyParticipantType = participant.ParticipantType;
                model.Rules = new ParticipantRules
                {
                    IsDebtor = bankruptcyParticipantType == BankruptcyParticipantType.Debtor,
                    IsTrustee = bankruptcyParticipantType == BankruptcyParticipantType.Trustee || bankruptcyParticipantType == BankruptcyParticipantType.USTrustee
                };
            }

            model.Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(participant.Phone)).Result;
            model.Fax = _mediator.Send(new ConvertToAngularPhoneModel.Request(participant.Fax)).Result;
            model.Attorneys = participant.BankruptcyCase.ToNonNull().Attorneys
                .Where(x => !x.IsProSe).OrderBy(x => x.DisplayOrderNumber)
                .Select(x => new KeyValue(x.Id, $"{x.Name}")
                {
                    Selected = x.RepresentedParties.Select(y => y.Id).Contains(participant.Id)
                })
                .ToList();

            var participants = participant.BankruptcyCase.Participants.Where(x => x.ParticipantType == participantType).ToArray();
            var previous = participants.Previous(participant, participant);
            var next = participants.Next(participant, participant);
            model.Previous = new PreviousNext(previous.Id, previous.Name, previous.DisplayOrderNumber < participant.DisplayOrderNumber);
            model.Next = new PreviousNext(next.Id, next.Name, next.DisplayOrderNumber > participant.DisplayOrderNumber);

            return model;
        }

        private BankruptcyParticipantAngularModel Convert([CanBeNull] BankruptcyCase bankruptcyCase, string participantType)
        {
            var defaultBankruptcyServiceType = BankruptcyServiceType.GetDefault();
            var selectedParticipantType = BankruptcyParticipantType.GetFor(participantType);
            // ReSharper disable UseObjectOrCollectionInitializer
            var model = new BankruptcyParticipantAngularModel();
            model.BankruptcyCaseId = bankruptcyCase?.Id ?? 0;
            model.ServiceType = _mediator.Send(new GetBankruptcyServiceTypeDropDownList.Request(defaultBankruptcyServiceType)).Result;
            model.ParticipantType = _mediator.Send(new GetParticipantTypesDropDownList.Request(selectedParticipantType)).Result;
            model.CommonBankruptcyTrustee = new DropDownListModel
            {
                Values = GetCommonBankruptcyTrusteesOrderedByName().Select(x => new KeyValue(x.Id, x.Name)).ToList()
            };
            model.Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request((Address)null)).Result;
            model.Attorneys = bankruptcyCase is null ? new List<KeyValue>() 
                : bankruptcyCase.Attorneys
                .Where(x => !x.IsProSe).OrderBy(x => x.DisplayOrderNumber)
                .Select(x => new KeyValue(x.Id, $"{x.Name}"))
                .ToList();
            model.Rules = new ParticipantRules
            {
                IsDebtor = selectedParticipantType == BankruptcyParticipantType.Debtor,
                IsTrustee = selectedParticipantType == BankruptcyParticipantType.Trustee || selectedParticipantType == BankruptcyParticipantType.USTrustee,
                IsCustom = selectedParticipantType == BankruptcyParticipantType.Custom
            };
            // ReSharper restore UseObjectOrCollectionInitializer

            var validations = _validationService.For<Participant, BankruptcyParticipantAngularModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        private IOrderedEnumerable<CommonBankruptcyTrustee> GetCommonBankruptcyTrusteesOrderedByName()
        {
            return _mediator.GetAllCommonBankruptcyTrustees()
                .OrderBy(x => x.Name);
        }

        protected override BankruptcyParticipantAngularModel Handle(Request request)
        {
            if (!(request.BankruptcyCase is null))
            {
                return Convert(request.BankruptcyCase, request.ParticipantType);
            }

            return Convert(request.Participant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyParticipantAngularModel>
        {
            public Request(Participant participant)
            {
                Participant = participant;
            }

            public Request([NotNull] BankruptcyCase bankruptcyCase, string participantType)
            {
                BankruptcyCase = bankruptcyCase;
                ParticipantType = participantType;
            }

            public BankruptcyCase BankruptcyCase { get; }
            public string ParticipantType { get; }
            public Participant Participant { get; }
        }
    }
}