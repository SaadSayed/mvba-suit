using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToAttorneyAngularModel : RequestHandler<ConvertToAttorneyAngularModel.Request, AttorneyAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToAttorneyAngularModel(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        public AttorneyAngularModel Convert(Attorney attorney)
        {
            if (attorney is null)
            {
                return new AttorneyAngularModel();
            }

            var firmAttorneys = _mediator.Send(new GetEFileTexasFirmAttorneys.Request()).Result;
            var attorneys = firmAttorneys.Item2.IsValid ? firmAttorneys.Item1.ToList() : new List<EFileTexasAttorneyModel>();
            var selectedAttorney = attorneys.FirstOrDefault(x => x.Id == attorney.EFileTexasGuid);
            var model = new AttorneyAngularModel
            {
                Id = attorney.Id.ToString(),
                Name = attorney.Name,
                BarNumber = attorney.BarNumber,
                IsLitigationAttorney = attorney.IsLitigationAttorney,
                Email = attorney.EmailAddress,
                Gender = attorney.Gender.Key,
                AddressInString = attorney.Office.MailingAddress.FormatUsingSeparator(", ")??"",
                SignatureEmail = attorney.SignatureEmail,
                EFileTexasServiceContactGuid = attorney.EFileTexasServiceContactGuid,
                EFileTexasGuid = new DropDownListModel
                {
                    Values = attorneys.Select(x => new KeyValue(x.Id, GetDisplayName(x))).ToList(),
                    SelectedValue = new KeyValue(selectedAttorney?.Id, GetDisplayName(selectedAttorney))
                },
                EFileTexasServiceContactEmail = attorney.EFileTexasServiceContactEmail,
                IsDefaultBankruptcyAttorney = attorney.IsDefaultBankruptcyAttorney
            };

            var validations = _validationService.For<Attorney, AttorneyLookupModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);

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

        protected override AttorneyAngularModel Handle(Request request)
        {
            return Convert(request.Attorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AttorneyAngularModel>
        {
            public Request([CanBeNull] Attorney attorney)
            {
                Attorney = attorney;
            }

            [CanBeNull]
            public Attorney Attorney { get; }
        }
    }
}