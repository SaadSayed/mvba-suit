using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyAttorneyReactModel : RequestHandler<ConvertToBankruptcyAttorneyReactModel.Request, BankruptcyAttorneyReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyAttorneyReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyAttorneyReactModel Convert(BankruptcyAttorney source)
        {
            var model = new BankruptcyAttorneyReactModel();
            Initialize(model, source.BankruptcyCase);
            Populate(source, model);

            model.ServiceType = new KeyAndDescriptionReactModel(source.ServiceType.OrDefault());
            model.Inactive = source.Inactive;

            model.Inactive = source.Inactive;
            model.IsProSe = source.IsProSe;
            model.LinkedParticipants = source.RepresentedParties.Select(x => x.Id.ToString()).ToList();
            return model;
        }

        private BankruptcyAttorneyReactModel Convert(BankruptcyCase source)
        {
            var model = new BankruptcyAttorneyReactModel();
            Initialize(model, source);
            Populate(null, model);
            return model;
        }

        private void Initialize(BankruptcyAttorneyReactModel model, BankruptcyCase source)
        {
            model.ContactDetails.Address = _mediator.Send(new ConvertToReactUsAddressModel.Request((RavenUsAddress)null)).Result;
            if (source is null)
            {
                return;
            }

            model.BankruptcyCaseId = source.Id.ToString();
        }
        
        private void Populate(BankruptcyAttorney source, BankruptcyAttorneyReactModel model)
        {
            if (!(source is null))
            {
                model.Id = source.Id.ToString();
            }

            model.ContactDetails.Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(source?.Phone)).Result;
            model.ContactDetails.Fax = _mediator.Send(new ConvertToReactPhoneModel.Request(source?.Fax)).Result;
            model.ContactDetails.Email = source?.Email ?? "";
            model.ContactDetails.Name = source?.Name ?? "";
            model.ContactDetails.FirmName = source?.FirmName ?? "";

            var address = source?.Address;
            if (!(address is null))
            {
                model.ContactDetails.Address.CareOf = address.CareOf ?? "";
                model.ContactDetails.Address.Street = address.Street ?? "";
                model.ContactDetails.Address.City = address.City ?? "";
                model.ContactDetails.Address.ZipCode = address.ZipCode ?? "";
                model.ContactDetails.Address.ZipPlus = address.ZipPlus ?? "";
                model.ContactDetails.Address.State = new KeyAndDescriptionReactModel(address.State);
            }
        }

        protected override BankruptcyAttorneyReactModel Handle(Request request)
        {
            if (!(request.BankruptcyAttorney is null))
            {
                return Convert(request.BankruptcyAttorney);
            }

            return Convert(request.BankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyAttorneyReactModel>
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