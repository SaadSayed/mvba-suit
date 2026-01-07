using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateOrUpdateCitationAngular : RequestHandler<CreateOrUpdateCitationAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateOrUpdateCitationAngular(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert Update(Citation citation, IHavePopulateCitationFields request)
        {
            var populateAlert = _mediator.Send(new PopulateCitation.Request(request, citation)).Result;
            if (!populateAlert.IsSuccess())
            {
                return populateAlert;
            }
            
            var groupedByNaturalKey = citation.Defendant.Case.ActiveDefendants
                .SelectMany(x => x.CitationHistory)
                .GroupBy(x => new { x.CitationDate, x.Defendant, x.ServiceAddress })
                .ToDictionary(x => x.Key, x => x.ToList());
            // it sometimes happens that we somehow create a citation with identical natural keys
            // we clean these up here otherwise they can cause the citation update to fail
            var keysWithMultiple = groupedByNaturalKey.Keys.Where(x => groupedByNaturalKey[x].Count > 1).ToList();
            if (keysWithMultiple.Any())
            {
                foreach (var key in keysWithMultiple)
                {
                    foreach (var dup in groupedByNaturalKey[key].Skip(1).ToList())
                    {
                        _saveService.ExecuteNonQuery(new DeleteCitationNonQuery(dup.Id));
                        // have to delete it directly from the db b/c natural key check checks the db directly
                        // and will fail even if we tell nhibernate to delete the citation here
                        groupedByNaturalKey[key].Remove(dup);
                    }
                }
            }

            if (citation.Id > 0 &&
                (citation.ServiceType == ServiceType.CitationByPosting ||
                 citation.ServiceType == ServiceType.CitationByPublication))
            {
                // we store one record per defendant but that isn't quite the right
                // model for CitationByPosting and CitationByPublication, so make
                // them act like a single one for those by updating the others whenever
                // the user changes one of a set (by type and citation date).
                var simultaneousCitations = groupedByNaturalKey.Values.Select(x => x.First())
                    .Where(x => x.CitationDate == citation.CitationDate)
                    .Where(x => x.ServiceType == citation.ServiceType)
                    .Where(x => x.Id != citation.Id)
                    .ToList();
                foreach (var simultaneousCitation in simultaneousCitations)
                {
                    // mirror everything but the comments and natural keys
                    simultaneousCitation.IssueDate = citation.IssueDate;
                    simultaneousCitation.Outcome = citation.Outcome;
                    simultaneousCitation.OutcomeDate = citation.OutcomeDate;
                    simultaneousCitation.ReturnDate = citation.ReturnDate;
                    simultaneousCitation.FirstPublicationDate = citation.FirstPublicationDate;
                    simultaneousCitation.SecondPublicationDate = citation.SecondPublicationDate;
                    _mediator.SaveToSqlServer(simultaneousCitation);
                }
            }

            var notification = _mediator.SaveToSqlServer(citation);
            var alert = notification.BuildAlert<Citation>(Operation.Save);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            Citation citation;
            if (request.Id is null) // create
            {
                citation = new Citation();
            }
            else // update
            {
                if (request.Id is null)
                {
                    return Alert.Failure("Citation Id is required.");
                }
                citation = _mediator.GetCitation(request.Id); // checked
            }

            return Update(citation, request);
        }


        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHavePopulateCitationFields
        {
            [TsNull]
            public string CitationDate { get; set; }
            public string Comments { get; set; }
            [TsNull]
            public string FirstPublicationDate { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Citation))]
            public string Id { get; set; }
            [TsNull]
            public string IssueDate { get; set; }
            public DropDownListRequestModelHavingSelectedValueWithKey Outcome { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string OutcomeDate { get; set; }
            [TsNull]
            public string ReturnDate { get; set; }
            [TsNull]
            public string SecondPublicationDate { get; set; }
        }
    }

    public interface IHavePopulateCitationFields : IAmValidatable
    {
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        string CitationDate { get; set; }
        [TsNull, CanBeNull]
        string Comments { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        string FirstPublicationDate { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        string IssueDate { get; set; }
        [TsNull, CanBeNull, ValidationType(typeof(ServiceOutcomeType))]
        DropDownListRequestModelHavingSelectedValueWithKey Outcome { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        string OutcomeDate { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        string ReturnDate { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        string SecondPublicationDate { get; set; }
    }
}