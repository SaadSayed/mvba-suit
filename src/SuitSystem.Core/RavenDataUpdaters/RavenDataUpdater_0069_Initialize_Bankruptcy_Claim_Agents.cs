using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0069_Initialize_Bankruptcy_Claim_Agents : IRavenDataUpdater
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0069_Initialize_Bankruptcy_Claim_Agents(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool CanBeReRun => false;

        public void Update()
        {
            // https://github.com/mvbalaw/mvba-suit/issues/540
            Console.WriteLine(GetType().Name + " starts...");

            var numCreated = 0;
            var numErrors = 0;
            {
                foreach (var row in Data.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Skip(1)) // skip header
                {
                    var parts = row.Split('\t');
                    var updateRequest = new CreateCommonClaimsAgentReact.Request
                    {
                        AgentName = parts[0],
                        ShippingAddress = new RequestUsAddressModel
                        {
                            Street = (parts[1].Trim() + " " + parts[2].Trim()).Trim(),
                            City = parts[3],
                            StateKey = parts[4],
                            ZipCode = parts[5]
                        },
                        MailingAddress = new RequestUsAddressModel
                        {
                            Street = parts[6],
                            City = parts[7],
                            StateKey = parts[8],
                            ZipCode = parts[9],
                            ZipPlus = parts[10]
                        },
                        Phone = new RequestPhoneModel{Number = parts[11]},
                        Website = parts[12]
                    };
                    var updateResult = _mediator.Send(updateRequest).Result;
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

        private const string Data = @"AgentName	PhysicalStreet	PhysicalStreet2	PhysicalCity	PhysicalState	PhysicalZip	POBox	POCity	POState	POZip	POZip4	Phone	Website
Donlin Recano	48 Wall Street, 	22nd Floor	New York	NY	10005	P.O. Box 2053	New York	NY	10272	2042	212-481-1411	https://www.donlinrecano.com/Home/ActiveCases
Omni Agent Solutions	5955 De Soto Ave., 	Suite 100	Woodland Hills	CA	91367						818-906-8300	https://omniagentsolutions.com/cases
Epiq Corporate Restucturing	10300 SW Allen Blvd.		Beaverton	OR	97005	PO Box 4421	Beaverton	OR	97076	4421	212-225-9200	https://dm.epiq11.com/
Verita Global (formerly KCC)	222 N Pacific Coast Highway	Suite 300	El Segundo	CA	90245						866-381-9100	https://veritaglobal.net/
Stretto	410 Exchange	Suite 100	Irvine	CA	92602						800-634-7734	https://cases.stretto.com/
Kroll	850 3rd Avenue	Suite 412	Brooklyn	NY	11232						212-593-1000	https://www.kroll.com/en/restructuring-administration-cases";
    }
}