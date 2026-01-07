using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapAdLitemAttorney : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapAdLitemAttorney(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveAdLitemAttorney t, SelectedData selectedData)
		{
			var answer = selectedData.Case.Answers
				.Where(x => x.AnswerType == AnswerType.AdLitem)
				.Where(x => x.Defendants.Any(defendant => defendant.ServiceType == ServiceType.CitationByPosting || defendant.ServiceType == ServiceType.CitationByPublication))
				.OrderByDescending(x => x.AnswerDate)
				.FirstOrDefault();

			var attorneyModelForTemplates = new AttorneyModelForTemplates();
			t.AdLitemAttorney = attorneyModelForTemplates;
			if (!(answer is null))
			{
				t.HasAdLitemAttorney = answer.Attorney?.IsValid() == true;
				var serviceType = (answer.Defendants.FirstOrDefault()?.ServiceType).OrDefault();
				t.CitationType = serviceType.GetCitationType();
				t.HasAdLitemAppointmentDate = answer.AdLitemAppointmentDate.HasValue;
				t.AdLitemAppointmentDate = answer.AdLitemAppointmentDate;
				t.AdLitemAttorney = selectedData.CaseAttorneyLookup.Get(answer.Attorney) ?? new AttorneyModelForTemplates();
				var sum = _mediator.Send(new SumCaseFees.Request(selectedData.Case.CaseFees, SuitCaseFeeType.AdLitem)).Result;
				t.AdLitemAttorneyFee = sum == 0 ? null : sum.FormatAsDollarValue();
			}
			else
			{
				string citationType = t.CitationType;
				if (citationType is null)
				{
					t.CitationType = "";
				}
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveAdLitemAttorney;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.SelectedData);
		}
	}
}