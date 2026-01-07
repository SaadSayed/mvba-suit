using System;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class CreateSuitCaseDefendantCitation : RequestHandler<CreateSuitCaseDefendantCitation.Request, Citation>
    {

        private readonly IMediator _mediator;
        [DebuggerStepThrough]
        public CreateSuitCaseDefendantCitation(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        private Citation Convert(DateTime? citationDate, IHaveCitationHistory defendant, DateTime? issueDate, DateTime? returnDate, Newspaper newspaper, DateTime? firstPublicationDate, DateTime? secondPublicationDate, string defendantServiceParty, ServicePartyType defendantServicePartyType, ServiceType defendantServiceType, SecretaryOfStateType defendantSecretaryOfStateType, string defendantServiceAddress)
        {
            var citation = new Citation
            {
                ServiceParty = defendantServiceParty,
                ServicePartyType = defendantServicePartyType,
                ServiceType = defendantServiceType,
                SecretaryOfStateType = defendantSecretaryOfStateType,
                ServiceAddress = defendantServiceAddress,
                CitationDate = citationDate ?? _mediator.CurrentDateTime()
            };

            if (issueDate.HasValue)
            {
                citation.IssueDate = issueDate;
            }

            if (returnDate.HasValue)
            {
                citation.ReturnDate = returnDate;
            }

            if (defendantServiceType == ServiceType.CitationByPublication)
            {
                citation.Newspaper = newspaper;
                if (firstPublicationDate.HasValue)
                {
                    citation.FirstPublicationDate = firstPublicationDate;
                }

                if (secondPublicationDate.HasValue)
                {
                    citation.SecondPublicationDate = secondPublicationDate;
                }
            }

            // uniqueness is based on same: defendant, citation date, and service address
            var same = defendant.CitationHistory
                .Where(x => !citationDate.HasValue || x.CitationDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString() == citationDate.ToString())
                .Where(x => x.ServiceAddress == citation.ServiceAddress)
                .ToList();
            if (!same.Any())
            {
                defendant.CitationHistory.Add(citation);
                return citation;
            }

            return null;
        }

        protected override Citation Handle(Request request)
        {
            return Convert(request.CitationDate, request.Defendant, request.IssueDate, request.ReturnDate, request.Newspaper, request.FirstPublicationDate, request.SecondPublicationDate, request.DefendantServiceParty, request.DefendantServicePartyType, request.DefendantServiceType, request.DefendantSecretaryOfStateType, request.DefendantServiceAddress);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Citation>
        {
            public IHaveCitationHistory Defendant { get; }
            public DateTime? IssueDate { get; }
            public DateTime? ReturnDate { get; }
            public Newspaper Newspaper { get; }
            public DateTime? FirstPublicationDate { get; }
            public DateTime? SecondPublicationDate { get; }
            public DateTime? CitationDate { get; }
            public string DefendantServiceParty { get; }
            public ServicePartyType DefendantServicePartyType { get; }
            public ServiceType DefendantServiceType { get; }
            public SecretaryOfStateType DefendantSecretaryOfStateType { get; }
            public string DefendantServiceAddress { get; }
            
            public Request(DateTime? citationDate, IHaveCitationHistory defendant, DateTime? issueDate, DateTime? returnDate, DateTime? firstPublicationDate, DateTime? secondPublicationDate, Newspaper newspaper, string defendantServiceParty, ServicePartyType defendantServicePartyType, ServiceType defendantServiceType, SecretaryOfStateType defendantSecretaryOfStateType, string defendantServiceAddress)
            {
                CitationDate = citationDate;
                Defendant = defendant;
                IssueDate = issueDate;
                ReturnDate = returnDate;
                Newspaper = newspaper;
                DefendantServiceParty = defendantServiceParty;
                DefendantServicePartyType = defendantServicePartyType;
                DefendantServiceType = defendantServiceType;
                DefendantSecretaryOfStateType = defendantSecretaryOfStateType;
                DefendantServiceAddress = defendantServiceAddress;
                FirstPublicationDate = firstPublicationDate;
                SecondPublicationDate = secondPublicationDate;
            }
        }
    }
}