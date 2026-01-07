using System;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.LastActions;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class AddDefendantCitationAsync : RequestHandler<AddDefendantCitationAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public AddDefendantCitationAsync(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification<ResultType> Add(Request request)
		{
			var defendant = _mediator.GetDefendant(request.DefendantId);
			var newspaper = request.NewspaperId > 0 ? _mediator.GetNewspaper(request.NewspaperId) : null;
			var citation = _mediator.Send(new CreateSuitCaseDefendantCitation.Request(request.CitationDate, defendant, request.IssueDate, request.ReturnDate, request.FirstPublicationDate, request.SecondPublicationDate, newspaper, request.DefendantServiceParty, ServicePartyType.GetFor(request.DefendantServicePartyTypeKey), ServiceType.GetFor(request.DefendantServiceTypeKey), SecretaryOfStateType.GetFor(request.DefendantSecretaryOfStateTypeKey), request.DefendantServiceAddress)).Result;
			if (citation is null)
			{
				return new Notification<ResultType>(Notification.WarningFor("Ignoring duplicate citation for Case: {0}, Defendant: {1} -- {2}", request.DocumentDescription, request.CaseNumber, defendant.Name))
				{
					Item = ResultType.Processed
				};
			}
			var result = _mediator.SaveToSqlServer(citation);
			if (!result.IsSuccess())
			{
				return new Notification<ResultType>(Notification.ErrorFor("Failed to record {0} citation for Case: {1}, Defendant: {2} -- {3}", request.DocumentDescription, request.CaseNumber, defendant.Name, result))
				{
					Item = ResultType.Error
				};
			}

			return new Notification<ResultType>
			{
				Item = ResultType.Processed
			};
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            return Add(request);
        }

        [DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.AddDefendantCitationAsync;
            public DateTime? IssueDate { get; set; }
            public DateTime? ReturnDate { get; set; }
            public DateTime? FirstPublicationDate { get; set; }
            public DateTime? SecondPublicationDate { get; set; }
            public int NewspaperId { get; set; }
            public int DefendantId { get; set; }
            public string CaseNumber { get; set; }
            public string DocumentDescription { get; set; }
            public DateTime? CitationDate { get; set; }
            public string DefendantServiceParty { get; set; }
            public string DefendantServicePartyTypeKey { get; set; }
            public string DefendantServiceTypeKey { get; set; }
            public string DefendantSecretaryOfStateTypeKey { get; set; }
            public string DefendantServiceAddress { get; set; }

            public Request(DateTime? citationDate, DateTime? issueDate, DateTime? returnDate, DateTime? firstPublicationDate, DateTime? secondPublicationDate, int newspaperId, int defendantId, string caseNumber, string documentDescription, string defendantServiceParty, ServicePartyType defendantServicePartyType, ServiceType defendantServiceType, SecretaryOfStateType defendantSecretaryOfStateType, string defendantServiceAddress)
            {
                CitationDate = citationDate;
                IssueDate = issueDate;
                ReturnDate = returnDate;
                FirstPublicationDate = firstPublicationDate;
                SecondPublicationDate = secondPublicationDate;
                NewspaperId = newspaperId;
                DefendantId = defendantId;
                CaseNumber = caseNumber;
                DocumentDescription = documentDescription;
                DefendantServiceParty = defendantServiceParty;
                DefendantServicePartyTypeKey = defendantServicePartyType?.Key;
                DefendantServiceTypeKey = defendantServiceType?.Key;
                DefendantSecretaryOfStateTypeKey = defendantSecretaryOfStateType?.Key;
                DefendantServiceAddress = defendantServiceAddress;
            }
        }
    }
}