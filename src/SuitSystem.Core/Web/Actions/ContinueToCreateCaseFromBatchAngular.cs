using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ContinueToCreateCaseFromBatchAngular : RequestHandler<ContinueToCreateCaseFromBatchAngular.Request, SuitCaseEditModel>
    {
        public const string SelectAtLeastOnePropertyAccount = "Select at least one PropertyAccount!";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ContinueToCreateCaseFromBatchAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCaseEditModel Continue(string suitType, IList<string> requestEnterprisePropertyAccountIds)
        {
            var result = _mediator.Send(new CreateCaseFromSelectedPropertyAccountsAngular.Request
                {
                    EnterprisePropertyAccountIds = requestEnterprisePropertyAccountIds,
                    SuitType = suitType,
                    IgnoreExistingCases = true
                })
                .Result;

            return result;
        }

        protected override SuitCaseEditModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCaseEditModel
                {
                    Alert = alert
                };
            }
            if (request.EnterprisePropertyAccountIds.Count == 0)
            {
                return new SuitCaseEditModel
                {
                    Alert = Alert.Failure(SelectAtLeastOnePropertyAccount)
                };
            }
            return Continue(request.SuitType, request.EnterprisePropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseEditModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
            [TsNull, CanBeNull, ValidationType(typeof(SuitType))]
            public string SuitType { get; set; }
        }
    }
}