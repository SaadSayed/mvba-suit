using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0079_Update_Common_Claims_Agents : IRavenDataUpdater
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0079_Update_Common_Claims_Agents(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService
        )
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        public bool CanBeReRun => false;

        public void Update()
        {
            // https://github.com/mvbalaw/mvba-suit/issues/869
            Console.WriteLine(GetType().Name + " starts...");

            // delete the existing ones
            var existing = _mediator.GetAllCommonClaimsAgents();
            foreach (var claimsAgent in existing)
            {
                _ravenDbSaveService.Delete<RavenCommonClaimsAgent>(claimsAgent.Id);
            }

            var numCreated = 0;
            var numErrors = 0;
            {
                foreach (var row in Data.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Skip(1)) // skip header
                {
                    var parts = row.Split('\t');
                    var createRequest = new CreateCommonClaimsAgentReact.Request
                    {
                        AgentName = parts[0],
                        ShippingAddress = new RequestUsAddressModel
                        {
                            Street = (parts[1].Trim() + " " + parts[2].Trim()).Trim(),
                            City = parts[3],
                            StateKey = parts[4],
                            ZipCode = parts[5]
                        },
                        Phone = new RequestPhoneModel{Number = parts[6]},
                        Website = parts[7],
                        MailingAddress = new RequestUsAddressModel
                        {
                            Street = parts[8],
                            City = parts[9],
                            StateKey = parts[10],
                            ZipCode = parts[11],
                            ZipPlus = parts[12]
                        }
                    };
                    var updateResult = _mediator.Send(createRequest).Result;
                    if (!updateResult.Alert.IsSuccess())
                    {
                        numErrors++;
                        Console.Error.WriteLine("Failed to create Common Claims Agent " + parts[0] + "' -- " + updateResult.Alert.Text);
                        continue;
                    }
                    numCreated++;
                }
            }

            Console.WriteLine("Created " + numCreated + ".");
            Console.WriteLine("Errors " + numErrors + ".");

            Console.WriteLine(GetType().Name + " ends...");
        }

        private const string Data = @"AgentName	Mailing Address	Mailing Address 2	City	State	Zip	Phone	Website	POBox	POCity	POState	POZip	POZip4
Angeion Group (Donlin Recano)	200 Vesey Street	24th Floor	New York	NY	10281	212-481-1411	https://www.donlinrecano.com/Home/ActiveCases	P.O. Box 2053	New York	NY	10272	2042
Omni Agent Solutions	5955 De Soto Ave., 	Suite 100	Woodland Hills	CA	91367	818-906-8300	https://omniagentsolutions.com/cases						
Epiq Corporate Restucturing	10300 SW Allen Blvd.		Beaverton	OR	97005	212-225-9200	https://dm.epiq11.com/	PO Box 4421	Beaverton	OR	97076	4421
Verita Global (formerly KCC)	222 N Pacific Coast Highway	Suite 300	El Segundo	CA	90245	866-381-9100	https://veritaglobal.net/						
Stretto	410 Exchange	Suite 100	Irvine	CA	92602	800-634-7734	https://cases.stretto.com/						
Kroll	850 3rd Avenue	Suite 412	Brooklyn	NY	11232	212-593-1000	https://www.kroll.com/en/restructuring-administration-cases						";
    }
}