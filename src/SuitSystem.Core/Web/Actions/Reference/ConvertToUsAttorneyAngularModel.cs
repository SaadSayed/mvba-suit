using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ConvertToUsAttorneyAngularModel : RequestHandler<ConvertToUsAttorneyAngularModel.Request, USAttorneyAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToUsAttorneyAngularModel(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        private USAttorneyAngularModel Convert(USAttorney source = null)
        {
            var federalAttorneyModel = new USAttorneyAngularModel
            {
                CourtDistrict =
                {
                    Values = GetActiveBankruptcyCourtsInStateOrderedByDistrict(State.Texas).ToKeyValue().ToList()
                },
                Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source?.Address)).Result
            };
            if (!(source is null))
            {
                federalAttorneyModel.Id = source.Id;
                federalAttorneyModel.CourtDistrict.SelectedValue = new KeyValue(source.District, source.District);
                federalAttorneyModel.CourtDivision = source.Division;
                federalAttorneyModel.CanDownloadLabel = source.Address.CanPrintLabel();
            }

            var validations = _validationService
                .For<USAttorney, USAttorneyAngularModel>()
                .Rename(x => x.District, x => x.CourtDistrict)
                .Rename(x => x.Division, x => x.CourtDivision)
                .GetValidations(federalAttorneyModel);

            federalAttorneyModel.Validation = new ValidationModel(validations);
            return federalAttorneyModel;
        }

        private IOrderedEnumerable<BankruptcyCourt> GetActiveBankruptcyCourtsInStateOrderedByDistrict(State state)
        {
            return _mediator.GetAllBankruptcyCourts()
                .Where(x => !x.Inactive)
                .Where(x => x.State == state)
                .OrderBy(x => x.District);
        }

        protected override USAttorneyAngularModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<USAttorneyAngularModel>
        {
            public Request([CanBeNull] USAttorney source = null)
            {
                Source = source;
            }

            [CanBeNull]
            public USAttorney Source { get; }
        }
    }
}