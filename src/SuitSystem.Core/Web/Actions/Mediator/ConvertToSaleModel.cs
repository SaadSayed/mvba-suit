using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSaleModel : RequestHandler<ConvertToSaleModel.Request, SaleModel>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSaleModel(
            IDropDownListValueService dropDownListValueService,
            IMediator mediator,
            IValidationService validationService,
            IRepository repository)
        {
            _dropDownListValueService = dropDownListValueService;
            _mediator = mediator;
            _validationService = validationService;
            _repository = repository;
        }

        private SaleModel Convert(Sale source)
        {
            var cases = _mediator.Send(new GetCaseModelsWithSaleActive.Request(source)).Result.ToList();
            var casesForWithdrawnTracts = _mediator.Send(new GetCaseModelsWithSaleWithdrawn.Request(source)).Result;

            var model = new SaleModel
            {
                Id = source.Id,
                Name = source.SearchName,
                CountyName = source.County.Name,
                IsOnline = source.SaleType.OrDefault() == SaleType.Online,
                SaleDate = source.SaleDate,
                SaleTime = source.SaleTime,
                SaleLocation = source.SaleLocation,
                DeputySaleOfficer = source.DeputySaleOfficer,
                UseBlankDeputy = source.UseBlankDeputy,
                EntityType = DocumentSelectionType.Sale.Key,
                SaleOfficer = new DropDownListModel
                {
                    Values = _dropDownListValueService.GetActiveLawOfficersInCountyAndCaseLawOfficerOrderedByName(source.County, source.SaleOfficer).Select(x => new KeyValue(x.Id, x.Name)).ToList()
                },
                IssueDay = _mediator.Send(new GetDaysDropDownList.Request()).Result,
                ReturnDay = _mediator.Send(new GetDaysDropDownList.Request()).Result,
                IssueMonth = _mediator.Send(new GetMonthsDropDownList.Request()).Result,
                ReturnMonth = _mediator.Send(new GetMonthsDropDownList.Request()).Result,
                IssueYear = source.IssueYear,
                ReturnYear = source.ReturnYear,
                PublicationDate1 = source.PublicationDate1,
                PublicationDate2 = source.PublicationDate2,
                PublicationDate3 = source.PublicationDate3,
                Newspaper = new DropDownListModel
                {
                    Values = GetActiveNewspapersInCountyAndCaseNewspaperOrderedByName(source.County, source.Newspaper).Select(x => new KeyValue(x.Id, x.Name)).ToList()
                },
                CanBeDeleted = !source.Tracts.Any(),
                SaleCases = cases
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(x =>
                    {
                        x.Tracts.OrderBy(y => y.DisplayOrderNumber).ForEach(y => y.SaleSummary = $"{y.SaleSummary} {(y.CaseInactive ? y.CaseStatusDescription : "")}");
                        return new SaleCaseModel
                        {
                            Id = x.Id,
                            Selected = true,
                            CaseDescription = x.CaseDetails,
                            SaleTracts = x.Tracts
                        };
                    })
                    .ToList(),
                WithdrawnSaleCases = casesForWithdrawnTracts
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetSaleCaseModel)
                    .ToList()
            };
            model.TractCount = model.SaleCases.SelectMany(x => x.SaleTracts).Count();
            model.CanRemoveTractsFromSale = source.Tracts.Any(x => x.Status == TractSaleStatus.SalePending);
            model.CanAddTractsToSale = _mediator.Send(new GetSaleHasAnyUnselectedTracts.Request(source)).Result;
            model.WithdrawnTractCount = model.WithdrawnSaleCases.SelectMany(x => x.SaleTracts).Count();
            model.CaseOrder = _mediator.Send(new GetEntitySortOrder.Request(nameof(SettingCase))).Result;
            if (!(source.SaleOfficer is null))
            {
                model.SaleOfficer.SelectedValue = new KeyValue(source.SaleOfficer.Id, source.SaleOfficer.Name);
            }

            if (!(source.Newspaper is null))
            {
                model.Newspaper.SelectedValue = new KeyValue(source.Newspaper.Id, source.Newspaper.Name);
            }

            if (!(source.IssueDay is null))
            {
                model.IssueDay.SelectedValue = GetDaysDropDownList.GetItem(source.IssueDay);
            }

            if (!(source.IssueMonth is null))
            {
                model.IssueMonth.SelectedValue = GetMonthsDropDownList.GetItem(source.IssueMonth);
            }

            if (!(source.ReturnDay is null))
            {
                model.ReturnDay.SelectedValue = GetDaysDropDownList.GetItem(source.ReturnDay);
            }

            if (!(source.ReturnMonth is null))
            {
                model.ReturnMonth.SelectedValue = GetMonthsDropDownList.GetItem(source.ReturnMonth);
            }

            var user = _mediator.CurrentUser();
            var workingSet = _mediator.TryGetWorkingSetByWorkingSetTypeAndReferenceIdAndOwner(WorkingSetType.Sale, source.Id, user);
            if (!(workingSet is null))
            {
                model.WorkingSet = new WorkingSetDetailsModel
                {
                    Id = workingSet.Id,
                    WorkingSetName = workingSet.Name,
                    IsInMyWorkingSet = true
                };
            }

            var validations = _validationService.For<Sale, SaleModel>().GetValidations(model);
            validations.Where(x => x.Property == nameof(Sale.IssueYear) || x.Property == nameof(Sale.ReturnYear)).ForEach(x => x.Rules.NumbersOnly = true);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        private static SaleCaseModel GetSaleCaseModel(SuitCaseModel x)
        {
            return new SaleCaseModel
            {
                Id = x.Id,
                CaseDescription = x.CaseDetails,
                SaleTracts = x.Tracts.OrderBy(y => y.DisplayOrderNumber).ToList()
            };
        }

        private IOrderedEnumerable<Newspaper> GetActiveNewspapersInCountyAndCaseNewspaperOrderedByName(County county, Newspaper newspaper)
        {
            return _repository.GetAll(new GetNewspapersByCountyQuery(county))
                .WhereActiveOrInUse(newspaper)
                .OrderBy(x => x.Name);
        }

        protected override SaleModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleModel>
        {
            public Request([NotNull] Sale source)
            {
                Source = source;
            }

            [NotNull]
            public Sale Source { get; }
        }
    }
}