
using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToPartyModelForTemplates : RequestHandler<ConvertToPartyModelForTemplates.Request, PartyModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToPartyModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<PartyModelForTemplates>
		{
			public Party Source { get; }

			public Request([NotNull] Party source)
			{
				Source = source;
			}
		}

		public PartyModelForTemplates Convert(Party source)
		{
			var party = source.MapTo<PartyModelForTemplates>();
			party.CollectingFor = _mediator.Send(new BuildCollectingForDescriptionForDocument.Request(source)).Result;
			var collectingForListBySelfCollectingStatus = _mediator.Send(new GetCollectingForList.Request(source)).Result;
			party.CollectingForNameList = (collectingForListBySelfCollectingStatus.SelfCollecting.Any() ? new[] { collectingForListBySelfCollectingStatus.Name } : Array.Empty<string>()).Concat(collectingForListBySelfCollectingStatus.NonSelfCollecting.OrderBy(x => x.DisplayOrderNumber).Select(x => x.Name)).ToList();
			party.IsIntervenor = source.PartyType == SuitCaseEntityType.Intervenor;
			party.IsPlaintiff = source.PartyType == SuitCaseEntityType.Plaintiff;
			party.IsClient = source.ClientType == ClientType.MvbaClient;
			party.DisplayOrder = source.DisplayOrderNumber;
			party.IsActualIntervenor = source.PartyType == SuitCaseEntityType.Intervenor && source.InterventionWasFiled;
			return party;
		}

		protected override PartyModelForTemplates Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}