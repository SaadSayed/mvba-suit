using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SetupMergeSuitTractsAngular : RequestHandler<SetupMergeSuitTractsAngular.Request, MergeTractsListAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupMergeSuitTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static MergeTractsListAngularModel Edit(Case @case)
        {
            var items = @case.ActiveTracts
                .OrderBy(x => x.DisplayOrderNumber)
                .SelectMany(x => x.TractPropertyAccounts)
                .Select(GetTractListItemModel)
                .ToList();
            return new MergeTractsListAngularModel(items)
            {
                IsDeactivated = @case.Inactive
            };
        }

        private static TractListItemAngularModel GetTractListItemModel(TractPropertyAccount x)
        {
            return new TractListItemAngularModel
            {
                Id = x.Id.ToString(),
                TractId = x.Tract.Id,
                TractNumber = x.Tract.DisplayOrderNumber,
                AccountNumber = x.AccountNumber,
                LegalDescription = x.LegalDescription,
                Jurisdiction = x.Jurisdiction.ContractSortName,
                IsInSale = x.Tract.SaleTracts.Any()
            };
        }

        protected override MergeTractsListAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new MergeTractsListAngularModel
                {
                    Alert = alert
                };
            }
            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Edit(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MergeTractsListAngularModel>
        {
            public Request(string caseIdOrKey)
            {
                CaseIdOrKey = caseIdOrKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string CaseIdOrKey { get; }
        }
    }
}