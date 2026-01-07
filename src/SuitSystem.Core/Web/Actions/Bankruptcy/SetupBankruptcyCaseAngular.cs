using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SetupBankruptcyCaseAngular : RequestHandler<SetupBankruptcyCaseAngular.Request, BankruptcyCaseEditAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupBankruptcyCaseAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private BankruptcyCaseEditAngularModel GetBankruptcyCaseEditModel2()
        {
            var defaultState = State.GetDefault();
            var bankruptcyCourt = new BankruptcyCourt();
            var district = _mediator.Send(new ConvertBankruptcyCourtDistrictToDropDownListValue.Request(bankruptcyCourt)).Result;
            var division = _mediator.Send(new ConvertBankruptcyCourtDivisionToDropDownListValue.Request(bankruptcyCourt)).Result;

            var model = new BankruptcyCaseEditAngularModel
            {
                CourtState = new SemanticDropDownListModel
                {
                    SelectedValue = GetStateDropDownListForCountryAngular.GetItem(defaultState),
                    Values = _mediator.GetAllBankruptcyCourts()
                        .Select(x => x.State).Distinct().OrderBy(x => x.DisplayOrder).Select(GetStateDropDownListForCountryAngular.GetItem).ToList()
                },
                CourtDistrict = _mediator.Send(new GetBankruptcyCourtDistrictsDropDownList.Request(state:defaultState)).Result,
                CourtDivision = new DropDownListModel
                {
                    SelectedValue = new KeyValue(division, division),
                    Values = _mediator.GetAllBankruptcyCourts().Where(x => x.State == bankruptcyCourt.State).Where(x => x.District == district).WhereActiveOrInUse(bankruptcyCourt)
                        .Select(x => _mediator.Send(new ConvertNullBankruptcyCourtToDropDownListValue.Request(x.Division)).Result)
                        .Distinct()
                        .OrderBy(x => x)
                        .Select(x => new KeyValue(x, x))
                        .ToList()
                },
                ChapterType = _mediator.Send(new GetChapterTypesDropDownList.Request()).Result,
                Status = _mediator.Send(new GetBankruptcyStatusTypesDropDownList.Request()).Result
            };

            var validations = _validationService.For<BankruptcyCase, BankruptcyCaseEditAngularModel>().GetValidations(model);
            validations = validations.Where(x => x.Property != nameof(BankruptcyCase.SigningAttorney)).ToList();
            model.Validation = new ValidationModel(validations);
            return model;
        }

        protected override BankruptcyCaseEditAngularModel Handle(Request request)
        {
            return GetBankruptcyCaseEditModel2();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseEditAngularModel>
        {
        }
    }
}