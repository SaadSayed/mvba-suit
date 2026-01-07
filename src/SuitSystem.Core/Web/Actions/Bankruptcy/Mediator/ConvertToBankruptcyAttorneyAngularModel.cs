using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyAttorneyAngularModel : RequestHandler<ConvertToBankruptcyAttorneyAngularModel.Request, BankruptcyAttorneyAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyAttorneyAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyAttorneyAngularModel Convert(BankruptcyAttorney source)
        {
            var model = new BankruptcyAttorneyAngularModel();
            Initialize(model, source.BankruptcyCase);
            Populate(source, model);
            if (source.BankruptcyCase is null)
            {
                model.Alert = Alert.Failure("Cannot find the Bankruptcy case that the attorney is associated with. The attorney could have been deleted. Please navigate to the bankruptcy case and try again.");
            }

            model.ServiceType.SelectedValue = GetBankruptcyServiceTypeDropDownList.GetItem(source.ServiceType.OrDefault());
            model.Status.SelectedKey = source.Inactive ? BankruptcyParticipantStatus.Inactive.Key : BankruptcyParticipantStatus.Active.Key;

            var representedParties = source.RepresentedParties.Select(x => x.Id);
            model.Participants.ForEach(x => x.Selected = representedParties.Contains(x.Id));
            return model;
        }

        private BankruptcyAttorneyAngularModel Convert(BankruptcyCase source)
        {
            var model = new BankruptcyAttorneyAngularModel();
            Initialize(model, source);
            Populate(null, model);
            return model;
        }

        private void Initialize(BankruptcyAttorneyAngularModel model, BankruptcyCase source)
        {
            model.CommonBankruptcyAttorney = new DropDownListModel
            {
                Values = GetCommonBankruptcyAttorneysOrderedByName().Select(x => new KeyValue(x.Id, x.Name)).ToList()
            };
            model.ServiceType = _mediator.Send(new GetBankruptcyServiceTypeDropDownList.Request()).Result;
            model.Status = _mediator.Send(new GetBusinessStatusesRadioButtonList.Request()).Result;
            model.ContactDetails.Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request((RavenUsAddress)null)).Result;
            if (source is null)
            {
                return;
            }

            model.BankruptcyCaseId = source.Id;
            model.Participants = source.Participants.Select(x => new KeyValue(x.Id, x.Name)).ToList();
        }

        private IOrderedEnumerable<CommonBankruptcyAttorney> GetCommonBankruptcyAttorneysOrderedByName()
        {
            return _mediator.GetAllCommonBankruptcyAttorneys()
                .OrderBy(x => x.Name);
        }

        private void Populate(BankruptcyAttorney source, BankruptcyAttorneyAngularModel model)
        {
            if (!(source is null))
            {
                model.Id = source.Id.ToString();
            }

            model.ContactDetails.Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(source?.Phone)).Result;
            model.ContactDetails.Fax = _mediator.Send(new ConvertToAngularPhoneModel.Request(source?.Fax)).Result;
            model.ContactDetails.Email = source?.Email;
            model.ContactDetails.Name = source?.Name ?? "";
            model.ContactDetails.FirmName = source?.FirmName;

            var address = source?.Address;
            if (!(address is null))
            {
                model.ContactDetails.Address.CareOf = address.CareOf;
                model.ContactDetails.Address.Street = address.Street;
                model.ContactDetails.Address.City = address.City;
                model.ContactDetails.Address.ZipCode = address.ZipCode;
                model.ContactDetails.Address.ZipPlus = address.ZipPlus;
                model.ContactDetails.Address.State.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(address.State);
            }
        }

        protected override BankruptcyAttorneyAngularModel Handle(Request request)
        {
            if (!(request.BankruptcyAttorney is null))
            {
                return Convert(request.BankruptcyAttorney);
            }

            return Convert(request.BankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyAttorneyAngularModel>
        {
            public Request(BankruptcyAttorney bankruptcyAttorney)
            {
                BankruptcyAttorney = bankruptcyAttorney;
            }

            public Request(BankruptcyCase bankruptcyCase)
            {
                BankruptcyCase = bankruptcyCase;
            }

            public BankruptcyCase BankruptcyCase { get; }
            public BankruptcyAttorney BankruptcyAttorney { get; }
        }
    }
}