using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToAttorneyReactModel : RequestHandler<ConvertToAttorneyReactModel.Request, AttorneyReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToAttorneyReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AttorneyReactModel Convert(Attorney attorney)
        {
            var model = new AttorneyReactModel
            {
                Key = attorney.Key,
                Name = attorney.Name,
                BarNumber = attorney.BarNumber,
                Email = attorney.EmailAddress,
                Gender = new KeyAndDescriptionReactModel(attorney.Gender),
                MailingAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(attorney.Office.MailingAddress)).Result,
                SignatureEmail = attorney.SignatureEmail ?? "",
                EFileTexasServiceContactGuid = attorney.EFileTexasServiceContactGuid ?? "",
                EFileTexasGuid = attorney.EFileTexasGuid ?? "",
                EFileTexasServiceContactEmail = attorney.EFileTexasServiceContactEmail ?? "",
                IsDefaultBankruptcyAttorney = attorney.IsDefaultBankruptcyAttorney
            };

            return model;
        }

        public static string GetDisplayName([CanBeNull] EFileTexasAttorneyModel attorney)
        {
            if (!string.IsNullOrEmpty(attorney?.FirstName))
            {
                return attorney.FirstName + " " + attorney.LastName;
            }

            if (!string.IsNullOrEmpty(attorney?.MiddleName))
            {
                return attorney.MiddleName + " " + attorney.LastName;
            }

            return attorney?.LastName;
        }

        protected override AttorneyReactModel Handle(Request request)
        {
            return Convert(request.Attorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AttorneyReactModel>
        {
            public Request([NotNull] Attorney attorney)
            {
                Attorney = attorney;
            }

            [CanBeNull]
            public Attorney Attorney { get; }
        }
    }
}