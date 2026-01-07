using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GetSuitCaseDefendantAngular : RequestHandler<GetSuitCaseDefendantAngular.Request, DefendantAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseDefendantAngular(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private DefendantAngularModel Edit(Defendant defendant)
        {
            CheckForDuplicateCitations(defendant);
            var model = _mediator.Send(new ConvertToSuitCaseDefendantModel.Request(defendant)).Result;
            return model;
        }

        private void CheckForDuplicateCitations(Defendant defendant)
        {
            // it sometimes happens that we somehow create a citation with identical natural keys
            // we clean these up here otherwise they can cause the citation update to fail

            var duplicateCitations = defendant.CitationHistory
                .GroupBy(x => new { x.CitationDate, x.ServiceAddress })
                .Where(x => x.Count() > 1)
                .ToList();
            if (duplicateCitations.Count == 0)
            {
                return;
            }

            foreach (var group in duplicateCitations)
            {
                var toKeep = group.First();
                var toRemove = group.Where(x => x.Id != toKeep.Id).ToList();
                foreach (var citation in toRemove)
                {
                    _repository.Delete(citation);
                    defendant.CitationHistory.Remove(citation);
                }
            }

            _repository.Save(defendant);
        }

        protected override DefendantAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DefendantAngularModel
                {
                    Alert = alert
                };
            }

            var defendant = _mediator.GetDefendant(request.DefendantId); // checked

            return Edit(defendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DefendantAngularModel>
        {
            public Request([NotNull] string defendantId)
            {
                DefendantId = defendantId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Defendant))]
            public string DefendantId { get; }
        }
    }
}