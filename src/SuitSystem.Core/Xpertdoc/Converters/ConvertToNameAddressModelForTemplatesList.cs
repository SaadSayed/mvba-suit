using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Case = SuitSystem.Core.Domain.Case;
using Defendant = SuitSystem.Core.Domain.Defendant;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToNameAddressModelForTemplatesList : RequestHandler<ConvertToNameAddressModelForTemplatesList.Request, IList<NameAddressModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToNameAddressModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<NameAddressModelForTemplates>>
		{
			public IEnumerable<Defendant> Source { get; }
			public Case Case { get; }
			public SelectedData SelectedData { get; }
			public TaxRecordSource TaxRecordSource { get; }
			public DocumentType DocumentType { get; }
			public IReadOnlyList<Tract> SelectedTracts { get; }

			public Request([NotNull] IEnumerable<Defendant> source, [NotNull] Case @case, SelectedData selectedData, [NotNull] TaxRecordSource taxRecordSource, [CanBeNull] DocumentType documentType, IReadOnlyList<Tract> selectedTracts)
			{
				Source = source;
				Case = @case;
				SelectedData = selectedData;
				TaxRecordSource = taxRecordSource;
				DocumentType = documentType;
				SelectedTracts = selectedTracts;
			}
		}

		private List<NameAddressModelForTemplates> Convert(IEnumerable<Defendant> source, Case @case, SelectedData selectedData, TaxRecordSource taxRecordSource, DocumentType documentType, IReadOnlyList<Tract> selectedTracts)
		{
			var defendants = source
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => _mediator.Send(new ConvertToDefendantModelForTemplates.Request(x, @case, selectedData, null, taxRecordSource, documentType, selectedTracts)).Result)
				.ToList();
			var nameAddresses = new List<NameAddressModelForTemplates>();
			foreach (var defendant in defendants)
			{
				var newDefendant = new NameAddressModelForTemplates
					                   {
						                   MailingAddress = defendant.MailingAddressAsString,
						                   Name = defendant.Description
					                   };
				nameAddresses.Add(newDefendant);
				if (defendant.HasAttorney)
				{
					var newAttorney = new NameAddressModelForTemplates
						                  {
							                  MailingAddress = defendant.Attorney.Address.FormatUsingNewlineSeparator(),
							                  Name = defendant.Attorney.Name + ", Attorney at Law"
						                  };
					if (!nameAddresses.Contains(newAttorney))
					{
						nameAddresses.Add(newAttorney);
					}
				}
			}

			return nameAddresses;
		}

		protected override IList<NameAddressModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source, request.Case, request.SelectedData, request.TaxRecordSource, request.DocumentType, request.SelectedTracts);
		}
	}
}