using System.Collections.Generic;
using System.Web.Mvc;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Suit
{
    [UsedImplicitly]
    public sealed class PopulateTractFromBatchPropertyAccountAngular : RequestHandler<PopulateTractFromBatchPropertyAccountAngular.Request, SuitCaseTractModel3>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateTractFromBatchPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCaseTractModel3 Populate(Request request)
        {
            var result = _mediator.Send(new PopulateTractFromBatchPropertyAccount.Request(request.CaseId, request.EnterprisePropertyAccountId)).Result;
            var model = result.MapTo<SuitCaseTractModel3>();
            return model;
        }

        protected override SuitCaseTractModel3 Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCaseTractModel3
                {
                    Alert = alert
                };
            }
            return Populate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseTractModel3>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string CaseId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
        }
    }

    public class SuitCaseTractModel3 : NavigationAngularModel, IHaveAlert, IHaveValidation
    {
        public string Id { get; set; }
        public int CaseId { get; set; }
        public string AccountNumber { get; set; }
        public string DeedReference { get; set; }
        public string AssessedName { get; set; }
        [AllowHtml]
        public string LegalDescription { get; set; }
        public AngularUsAddressModel SitusAddress { get; set; } = new AngularUsAddressModel();
        public decimal? MarketValue { get; set; }
        public bool IsDeactivated { get; set; }
        public bool CanBeDeleted { get; set; }
        public bool IsCaseDeactivated { get; set; }
        public bool HasJudgment { get; set; }
        public int DisplayOrderNumber { get; set; }
        public SemanticDropDownListModel PropertyType { get; set; } = new SemanticDropDownListModel();
        public List<TractPropertyAccountListItemAngularModel> PropertyAccounts { get; set; } = new List<TractPropertyAccountListItemAngularModel>();
        public List<KeyValue> TractDefendants { get; set; } = new List<KeyValue>();
        public int TractNumber { get; set; }
        public string CaseDetails { get; set; }
        public List<TractCoPlaintiffListItemModel> CoPlaintiffs { get; set; } = new List<TractCoPlaintiffListItemModel>();
        public PriorSaleAngularModel PriorSale { get; set; } = new PriorSaleAngularModel();
        public MobileHomeLienAngularModel MobileHomeLien { get; set; } = new MobileHomeLienAngularModel();
        public NonMvbaClientTractAngularModel NonMvbaClient { get; set; } = new NonMvbaClientTractAngularModel();
        public bool HasPotentialCoPlaintiffs { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public DropDownListModel BatchJurisdiction { get; set; } = new DropDownListModel();
        public bool HasBatchJurisdictions { get; set; }
        public BankruptcyPropertyAccountAngularModel PropertyAccount { get; set; } = new BankruptcyPropertyAccountAngularModel();
        public Alert NoNewPropertyAccountAlert { get; set; } = Alert.Success("");
        public Alert NoNewCoPlaintiffAlert { get; set; } = Alert.Success("");
        public List<BankruptcyClaimModel2> BankruptcyClaims { get; set; } = new List<BankruptcyClaimModel2>();
        public List<TractPropertyAccountListItemAngularModel> InactivePropertyAccounts { get; set; } = new List<TractPropertyAccountListItemAngularModel>();
        public bool CanAddTracts { get; set; }
        public string CaseControlNumber { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }

}