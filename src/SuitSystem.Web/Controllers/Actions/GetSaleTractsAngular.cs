using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

using JetBrains.Annotations;

using Lucene.Net.Support;

using MediatR;

using MvbaMapper;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.NamedConstant;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions
{
    [UsedImplicitly]
    public sealed class GetSaleTractsAngular : RequestHandler<GetSaleTractsAngular.Request, SaleModel2>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSaleTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public static SaleModel2 Convert(SaleModel result)
        {
            var model = result.MapTo<SaleModel2>();
            model.SaleCases = result.SaleCases.Select(Convert).ToList();
            model.WithdrawnSaleCases = result.WithdrawnSaleCases.Select(Convert).ToList();
            return model;
        }

        private static SaleCaseModel2 Convert(SaleCaseModel result)
        {
            var model = result.MapTo<SaleCaseModel2>();
            model.SaleTracts = result.SaleTracts.Select(x => x.MapTo<TractModel2>()).ToList();
            return model;
        }

        protected override SaleModel2 Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SaleModel2
                {
                    Alert = alert
                };
            }
            var sale = _mediator.GetSale(request.SaleId); // checked
            var action = SaleTractAction.GetFor(request.Action); // checked

            var result = _mediator.Send(new GetSaleTracts.Request(sale, action)).Result;
            var model = Convert(result);
            return model;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SaleModel2>
        {
            public Request([NotNull] string saleId, [NotNull] string action)
            {
                SaleId = saleId;
                Action = action;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Sale))]
            public string SaleId { get; }
            [TsNotNull, NotNull, ValidationType(typeof(SaleTractAction))]
            public string Action { get; }
        }
    }

    public class SaleModel2 : IHaveAlert, IHaveValidation
    {
        public string CountyName { get; set; }
        public string DeputySaleOfficer { get; set; }
        public bool UseBlankDeputy { get; set; }
        public int Id { get; set; }
        public DropDownListModel IssueDay { get; set; } = new DropDownListModel();
        public DropDownListModel IssueMonth { get; set; } = new DropDownListModel();
        public DropDownListModel ReturnDay { get; set; } = new DropDownListModel();
        public DropDownListModel ReturnMonth { get; set; } = new DropDownListModel();
        public DropDownListModel Newspaper { get; set; } = new DropDownListModel();
        public DropDownListModel SaleOfficer { get; set; } = new DropDownListModel();
        public int? IssueYear { get; set; }
        public string Name { get; set; }
        public DateTime? PublicationDate1 { get; set; }
        public DateTime? PublicationDate2 { get; set; }
        public DateTime? PublicationDate3 { get; set; }
        public int? ReturnYear { get; set; }
        public DateTime SaleDate { get; set; }
        public string SaleTime { get; set; }
        public string SaleLocation { get; set; }
        public bool IsOnline { get; set; }
        public WorkingSetDetailsModel WorkingSet { get; set; } = new WorkingSetDetailsModel();
        public bool CanBeDeleted { get; set; }
        public List<SaleCaseModel2> SaleCases { get; set; } = new List<SaleCaseModel2>();
        public List<SuitCaseListing> Cases { get; set; } = new List<SuitCaseListing>();
        public List<SaleCaseModel2> WithdrawnSaleCases { get; set; } = new List<SaleCaseModel2>();
        public int TractCount { get; set; }
        public int WithdrawnTractCount { get; set; }
        public SemanticRadioButtonListModel ReasonToRemoveTractFromSale { get; set; } = new SemanticRadioButtonListModel();
        public bool HasSaleTractsToAct { get; set; }
        public bool CanRemoveTractsFromSale { get; set; }
        public bool CanAddTractsToSale { get; set; }
        public int CasesCount { get; set; }
        public bool HasSelectedWorkingSetToAdd { get; set; }
        public KeyValue SelectedWorkingSetToAdd { get; set; } = new KeyValue();
        public List<KeyValue> OtherWorkingSetsToAdd { get; set; } = new List<KeyValue>();
        public string EntityType { get; set; }
        public EntitySortModel CaseOrder { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }

    public class SaleCaseModel2
    {
        public int Id { get; set; }
        public string CaseDescription { get; set; }
        public List<TractModel2> SaleTracts { get; set; } = new List<TractModel2>();
        public bool Selected { get; set; }
    }

    public class TractModel2 : NextPreviousModel, IHaveMessage
    {
        public string AccountNumber { get; set; }
        public string AccountNumberWithLegalDescription { get; set; }
        public string AccountType { get; set; }
        public NonMvbaClientTractModel AddNonMvbaClientTax { get; set; } = new NonMvbaClientTractModel();
        public string AssessedName { get; set; }
        public decimal BaseTax { get; set; }
        public int CaseId { get; set; }
        public string DeedReference { get; set; }
        public bool DisableSelection { get; set; }
        public string GeoNumber { get; set; }
        public string HasNoDefendantsMessage { get; set; }
        public int Id { get; set; }
        public bool IsChecked { get; set; }
        public string IsResale { get; set; }
        public int JurisdictionId { get; set; }
        [AllowHtml]
        public string LegalDescription { get; set; }
        public decimal? MarketValue { get; set; }
        public List<NonMvbaClientTractModel> NonMvbaClients { get; set; } = new List<NonMvbaClientTractModel>();
        public decimal OtherAmounts { get; set; }
        public string PartyType { get; set; }
        public PriorSaleAngularModel PriorSale { get; set; } = new PriorSaleAngularModel();
        public int SaleId { get; set; }
        public string SaleName { get; set; }
        public string SaleSummary { get; set; }
        public int SaleTractId { get; set; }
        public List<SaleTractModel> SaleTracts { get; set; }
        public string Status { get; set; }
        public int TaxYear { get; set; }
        public AddressModel SitusAddress { get; set; } = new AddressModel();
        public decimal? TotalDue { get; set; }
        public decimal TotalTax { get; set; }
        public List<TractCoPlaintiffModel> TractCoPlaintiffs { get; set; } = new List<TractCoPlaintiffModel>();
        public List<int> TractDefendantIds { get; set; } = new List<int>();
        public List<PropertyAccountModel> TractPropertyAccounts { get; set; } = new List<PropertyAccountModel>();
        public string TractSaleStatus { get; set; }
        public string YearsDue { get; set; }
        public int DisplayOrderNumber { get; set; }
        public bool CaseInactive { get; set; }
        public string CaseStatusDescription { get; set; }
        public bool InActive { get; set; }
        public string CaseDetails { get; set; }
        public string MobileHomeNumber { get; set; }
        public string MobileHomeLienType { get; set; }
        public string MobileHomeLienYears { get; set; }
        public string MobileHomeLienTotal { get; set; }
        public List<string> MobileHomeTractIds { get; set; } = new EquatableList<string>();
        /// <summary>
        ///     placeholder for DeactivateCaseTractsModel.SelectedTractIds
        /// </summary>
        public int[] SelectedTractIds { get; set; }
        public Message Message { get; set; }
    }
}