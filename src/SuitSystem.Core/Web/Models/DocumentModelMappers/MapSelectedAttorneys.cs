using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapSelectedAttorneys : NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapSelectedAttorneys(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public void Map(dynamic source, TemplateAggregateListContainer templateAggregateListContainer)
        {
            List<string> selectedAttorneys = source.SelectedAttorneys;
            if (selectedAttorneys.Any())
            {
                var caseAttorneys = selectedAttorneys.Select((x, index) =>
                {
                    var caseAttorneyKey = new CaseAttorney.CaseAttorneyKey(x);
                    var barNumber = caseAttorneyKey.BarNumber;
                    var name = caseAttorneyKey.AttorneyName;
                    var caseId = caseAttorneyKey.CaseId;
                    var @case = _mediator.TryGetSuitCase(caseId) ?? new Case();
                    var caseAttorney = new CaseAttorney
                    {
                        Case = @case,
                        Attorney = @case.Answers
                            .Select(answer => answer.Attorney)
                            .FirstOrDefault(attorney => (attorney?.BarNumber ?? "") == barNumber && (attorney?.Name ?? "") == name)
                            ?? new NonMvbaAttorney(),
                        Defendants = @case.Defendants
                            .Where(y => y.Answers.Any())
                            .Select(y => y.Answers.OrderByDescending(answer => answer.AnswerDate ?? answer.AdLitemAppointmentDate).First())
                            .Where(y => (y.Attorney?.BarNumber ?? "") == barNumber && (y.Attorney?.Name ?? "") == name)
                            .SelectMany(y => y.Defendants)
                            .GroupBy(y => y.Id) // make sure get only one instance of each defendant, by id
                            .Select(y => y.First())
                            .ToList()
                    };
                    return caseAttorney;
                });
                templateAggregateListContainer.SelectedCaseAttorneys = caseAttorneys.ToList();
            }
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedSelectedAttorneys>();
        }

        protected override void Handle(MapTemplateDataAndTemplateAggregateListRequest notification)
        {
            if (!IsMatch(notification.TemplateData))
            {
                return;
            }

            Map(notification.Source, notification.TemplateAggregateListContainer);
        }
    }
}