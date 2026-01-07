using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToParticipantModelForTemplates : RequestHandler<ConvertToParticipantModelForTemplates.Request, ParticipantModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToParticipantModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<ParticipantModelForTemplates>
		{
			public Participant Source { get; }

			public Request([NotNull] Participant source)
			{
				Source = source;
			}
		}

		private ParticipantModelForTemplates Convert(Participant source)
		{
			var participant = new ParticipantModelForTemplates
				                  {
					                  Name = source.Name,
					                  Address = _mediator.ToContactDetails(source.Address),
					                  FormattedAddress = _mediator.ToContactDetails(source.Address).FormatUsingSeparator(", ")
				                  };
			return participant;
		}

		protected override ParticipantModelForTemplates Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}