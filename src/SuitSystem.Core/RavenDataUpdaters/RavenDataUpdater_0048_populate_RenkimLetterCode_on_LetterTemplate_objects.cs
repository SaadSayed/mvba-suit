using System;
using System.Collections.Specialized;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0048_populate_RenkimLetterCode_on_LetterTemplate_objects : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0048_populate_RenkimLetterCode_on_LetterTemplate_objects(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        public bool CanBeReRun => false;

        public void Update()
        {
            // bugz 163578
            Console.WriteLine(GetType().Name + " starts...");

            var letterTemplates = _mediator.GetAllLetterTemplates().ToList();
            if (letterTemplates.Any())
            {
                var codeLookup = GetCodeLookup();
                var changeCount = 0;
                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));
                    foreach (var letterTemplate in letterTemplates)
                    {
                        if (codeLookup.ContainsKey(letterTemplate.Name))
                        {
                            letterTemplate.RenkimLetterCode = codeLookup[letterTemplate.Name];
                            session.Store(letterTemplate);
                            changeCount += 1;
                        }
                    }

                    if (changeCount > 0)
                    {
                        Console.WriteLine("-- updating " + changeCount + " letter templates");
                        session.SaveChanges(GetType().Name);
                    }
                }
            }

            Console.WriteLine(GetType().Name + " ends...");
        }

        private static StringDictionary GetCodeLookup()
        {
            var lookup = new StringDictionary
            {
                ["33.07 Client I"] = "3307A",
                ["33.07 Client II"] = "3307B",
                ["33.07 S"] = "3307C",
                ["33.11"] = "3311A",
                ["Audit"] = "Audit",
                ["Default Payout"] = "DefaultPO",
                ["Deferral"] = "Deferral",
                ["Final"] = "Final",
                ["Foreclosure"] = "Foreclosure",
                ["Half_Pay_I"] = "HalfPayIA",
                ["HALF_PAY_I_SPECIAL"] = "HalfPayIB",
                ["Half_Pay_II"] = "HalfPayIIA",
                ["Half Pay II Letter with no Tax Amounts"] = "HalfPayIIB",
                ["Mild Detail"] = "Mild",
                ["Statement"] = "Statement",
                ["Suit"] = "Suit",
                ["Tax Lien"] = "TaxLien"
            };

            return lookup;
        }
    }
}