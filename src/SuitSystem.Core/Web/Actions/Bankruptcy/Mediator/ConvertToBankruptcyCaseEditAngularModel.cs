using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyCaseEditAngularModel : RequestHandler<ConvertToBankruptcyCaseEditAngularModel.Request, BankruptcyCaseEditAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyCaseEditAngularModel(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        public BankruptcyCaseEditAngularModel Convert(BankruptcyCase source)
        {
            var bankruptcyCourt = source.Court; // can be null if PACER failed to parse
            // ReSharper disable once ConstantNullCoalescingCondition
            var signingAttorney = source.SigningAttorney ?? _mediator.Send(new TryGetBankruptcySigningAttorney.Request()).Result; 
            var assetType = source.AssetType.OrDefault();

            var division = _mediator.Send(new ConvertBankruptcyCourtDivisionToDropDownListValue.Request(bankruptcyCourt)).Result;

            var bankruptcyStatusType = source.Status.OrDefault();
            var allBankruptcyCourts = _mediator.GetAllBankruptcyCourts();
            var model = new BankruptcyCaseEditAngularModel();
            model.Id = source.Id > 0 ? source.Id.ToString() : null;
            model.CaseNumber = source.CaseNumber;
            model.CourtState = new SemanticDropDownListModel
            {
                // ReSharper disable once ConstantConditionalAccessQualifier
                SelectedValue = GetStateDropDownListForCountryAngular.GetItem(bankruptcyCourt?.State),
                Values = allBankruptcyCourts.Select(x => x.State).Distinct().OrderBy(x => x.DisplayOrder).Select(GetStateDropDownListForCountryAngular.GetItem).ToList()
            };
            model.CourtDistrict = _mediator.Send(new GetBankruptcyCourtDistrictsDropDownList.Request(court:bankruptcyCourt)).Result;
            model.CourtDivision = new DropDownListModel
            {
                SelectedValue = division == ConvertNullBankruptcyCourtDropDownListValueToNull.NullDropDownListValue ? null : new KeyValue(division, division),
                // ReSharper disable once ConstantConditionalAccessQualifier
                Values = allBankruptcyCourts.Where(x => x.State == bankruptcyCourt?.State).Where(x => x.District == bankruptcyCourt.District).WhereActiveOrInUse(bankruptcyCourt)
                    .Select(x => _mediator.Send(new ConvertNullBankruptcyCourtToDropDownListValue.Request(x.Division)).Result)
                    .Distinct()
                    .OrderBy(x => x)
                    .Select(x => new KeyValue(x, x))
                    .ToList()
            };
            model.DateFiled = source.DateFiled;
            model.SigningAttorney = _mediator.Send(new GetActiveAndSelectedAttorneysDropDownList.Request(signingAttorney)).Result;
            model.ChapterType = _mediator.Send(new GetChapterTypesDropDownList.Request(source.ChapterType)).Result;
            model.Asset = _mediator.Send(new GetAssetTypesDropDownList.Request(assetType)).Result;
            model.ChapterConversionDate = source.ChapterConversionDate;
            model.Status = _mediator.Send(new GetBankruptcyStatusTypesDropDownList.Request(bankruptcyStatusType)).Result;
            model.StatusDate = source.StatusDate;
            model.CaseAlert = source.CaseAlert;
            model.Judge = source.Judge;

            var validations = _validationService.For<BankruptcyCase, BankruptcyCaseEditAngularModel>().GetValidations(model);
            validations = validations.Where(x => x.Property != nameof(BankruptcyCase.SigningAttorney)).ToList();
            model.Validation = new ValidationModel(validations);
            return model;
        }

        protected override BankruptcyCaseEditAngularModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseEditAngularModel>
        {
            public Request(BankruptcyCase source)
            {
                Source = source;
            }

            public BankruptcyCase Source { get; }
        }
    }
}