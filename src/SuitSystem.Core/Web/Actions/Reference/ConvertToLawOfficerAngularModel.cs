using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ConvertToLawOfficerAngularModel : RequestHandler<ConvertToLawOfficerAngularModel.Request, LawOfficerAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToLawOfficerAngularModel(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        private LawOfficerAngularModel Convert(LawOfficer source = null)
        {
            var lawOfficerModel = source.MapTo<LawOfficerAngularModel>();
            lawOfficerModel.County.Values = _mediator.Send(new GetCountiesDropDownList.Request()).Result.Values;
            lawOfficerModel.LawOfficerType = _mediator.Send(new GetLawOfficerTypesDropDownList.Request()).Result;
            lawOfficerModel.CourtesyTitleTypes = _mediator.Send(new GetCourtesyTitleTypesDropDownList.Request()).Result.Values.ToKeyValue().ToList();
            lawOfficerModel.Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source?.Address)).Result;
            if (!(source is null))
            {
                lawOfficerModel.CanDownloadLabel = source.Address.CanPrintLabel();
                lawOfficerModel.DateLastUpdated = source.DateLastUpdated is null ? "Unknown" : source.DateLastUpdated.Value.ToShortDateString();
                lawOfficerModel.LastUpdatedBy = source.LastUpdatedBy is null ? "Unknown" : source.LastUpdatedBy.DisplayName;
                lawOfficerModel.County.SelectedValue = GetCountiesDropDownList.GetItem(source.County);
                lawOfficerModel.LawOfficerType.SelectedValue = GetLawOfficerTypesDropDownList.GetItem(source.LawOfficerType);
                lawOfficerModel.Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.Phone)).Result;
                lawOfficerModel.Fax = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.Fax)).Result;
                lawOfficerModel.Id = source.Id.ToString();
                lawOfficerModel.PrecinctNumber = source.PrecinctNumber.HasValue ? source.PrecinctNumber.ToString() : null;
            }
            else
            {
                lawOfficerModel.DateLastUpdated = "Unknown";
            }

            var validations = _validationService.GetValidations<LawOfficer>(lawOfficerModel);
            lawOfficerModel.Validation = new ValidationModel(validations);
            return lawOfficerModel;
        }

        protected override LawOfficerAngularModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LawOfficerAngularModel>
        {
            public Request([CanBeNull] LawOfficer source = null)
            {
                Source = source;
            }

            [CanBeNull]
            public LawOfficer Source { get; }
        }
    }
}