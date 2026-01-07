using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0067_Initialize_Jurisdiction_Letter_Defaults : IRavenDataUpdater
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0067_Initialize_Jurisdiction_Letter_Defaults(
            IRepository repository,
            IUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool CanBeReRun => false;

        public void Update()
        {
            // https://github.com/mvbalaw/mvba-suit/issues/455
            Console.WriteLine(GetType().Name + " starts...");

            var jurisdictions = _mediator.GetAllJurisdictions();
            var jurisdictionsByKey = jurisdictions.ToDictionary(x => x.Key);

            var letterTemplates = _mediator.GetAllLetterTemplates();
            var letterTemplatesByName = letterTemplates.ToDictionary(x => x.Name);

            var numCreated = 0;
            var numPopulated = 0;
            var numErrors = 0;
            {
                foreach (var row in Data.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Skip(1)) // skip header
                {
                    var parts = row.Split('\t');
                    if (!jurisdictionsByKey.TryGetValue(parts[0], out var jurisdiction))
                    {
                        Console.Error.Write("Could not find jurisdiction '" + parts[0] + "'");
                        numErrors++;
                        continue;
                    }

                    if (!letterTemplatesByName.TryGetValue(parts[2], out var letterTemplate))
                    {
                        Console.Error.WriteLine("Could not find Letter Templates with name '"+parts[2]+"'");
                        numErrors++;
                        continue;
                    }

                    var createRequest = new CreateJurisdictionLetterDefault.Request
                    {
                        JurisdictionDefaultId = jurisdiction.Key,
                        LetterTemplateId = letterTemplate.ControlNumber
                    };
                    var createResult = _mediator.Send(createRequest).Result;
                    if (!createResult.Alert.IsSuccess())
                    {
                        Console.Error.WriteLine("Failed to create Jurisdiction Letter Default for Jurisdiction "+ parts[0] + " and Letter Template '"+parts[2]+"' -- "+createResult.Alert.Text);
                        numErrors++;
                        continue;
                    }
                    numCreated++;

                    var returnAddressType = LetterAddressType.GetFor(parts[3]);
                    if (returnAddressType is null)
                    {
                        Console.Error.WriteLine("Failed up update Jurisdiction Letter Default for Jurisdiction " + parts[0] + " and Letter Template '" + parts[2] + "' - invalid ReturnAddress '" + parts[3] + "'");
                        numErrors++;
                        continue;
                    }
                    var letterheadAddressType = LetterAddressType.GetFor(parts[4]);
                    if (letterheadAddressType is null)
                    {
                        Console.Error.WriteLine("Failed up update Jurisdiction Letter Default for Jurisdiction " + parts[0] + " and Letter Template '" + parts[2] + "' - invalid LetterheadAddress '" + parts[4] + "'");
                        numErrors++;
                        continue;
                    }
                    var phoneType = LetterPhoneNumberType.GetFor(parts[5]);
                    if (phoneType is null)
                    {
                        Console.Error.WriteLine("Failed up update Jurisdiction Letter Default for Jurisdiction " + parts[0] + " and Letter Template '" + parts[2] + "' - invalid LetterPhoneNumber '" + parts[5] + "'");
                        numErrors++;
                        continue;
                    }

                    var model = createResult.Item;
                    var updateRequest = new UpdateJurisdictionLetterDefault.Request
                    {
                        // ReSharper disable once PossibleNullReferenceException
                        Id = model.Id,
                        // ReSharper disable once PossibleNullReferenceException
                        SelectedReturnAddress = returnAddressType.Key,
                        SelectedLetterheadAddress = letterheadAddressType.Key,
                        SelectedLetterPhoneNumber = phoneType.Key,
                        UsePaymentInformation = parts[6] == "YES",
                        UseElectronicPayment = parts[7] == "YES",
                        UsePayInPerson = parts[8] == "YES",
                        UseSpecialParagraph1 = parts[9] == "YES",
                        UseSpecialParagraph2 = parts[10] == "YES",
                        NumberOfMonths = parts[11],
                        MinimumTaxAmount = parts[12]
                    };
                    var updateResult = _mediator.Send(updateRequest).Result;
                    if (!updateResult.Alert.IsSuccess())
                    {
                        Console.Error.WriteLine("Failed to update Jurisdiction Letter Default for Jurisdiction " + parts[0] + " and Letter Template '" + parts[2] + "' -- " + updateResult.Alert.Text);
                        continue;
                    }
                    numPopulated++;
                }
            }

            Console.WriteLine("Created " + numCreated + ".");
            Console.WriteLine("Populated " + numPopulated + ".");
            Console.WriteLine("Errors " + numErrors + ".");

            Console.WriteLine(GetType().Name + " ends...");
        }

        private const string Data = @"JurCode	JurName	Template	ReturnAddress	LetterheadAddress	LetterPhoneNumber	SelectPaymentInfo	SelectElectronicPayment	SelectInPersonPayment	SelectSpecialParagraph1	SelectSpecialParagraph2	NumberOfMonths	MinimumAmount
L001	Anderson County	33.07 Client I	Jurisdiction	Field Office	Jurisdiction		YES				2	5.00
L001	Anderson County	Tax Lien	Jurisdiction	Field Office	Alternate					YES	2	25.00
L001	Anderson County	Foreclosure	Jurisdiction	Field Office	Alternate					YES	2	100.00
L001	Anderson County	Final	Jurisdiction	Field Office	Alternate					YES	2	100.00
L011	Bastrop County	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L011	Bastrop County	Tax Lien	Jurisdiction	Branch Office	Alternate		YES	YES			2	25.00
L011	Bastrop County	Foreclosure	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L011	Bastrop County	Final	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L011	Bastrop County	Default Payout	Jurisdiction	Branch Office	Alternate		YES	YES			2	5.00
L011	Bastrop County	Statement	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L014	Bell Co Tax Appr Dist	33.11	Jurisdiction	Branch Office	Jurisdiction	YES	YES	YES			2	5.00
L014	Bell Co Tax Appr Dist	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction	YES	YES	YES			2	5.00
L014	Bell Co Tax Appr Dist	Tax Lien	Jurisdiction	Branch Office	Alternate	YES	YES	YES			2	25.00
L014	Bell Co Tax Appr Dist	Foreclosure	Jurisdiction	Branch Office	Alternate	YES	YES	YES			2	100.00
L014	Bell Co Tax Appr Dist	Final	Jurisdiction	Branch Office	Alternate	YES	YES	YES			2	100.00
L014	Bell Co Tax Appr Dist	Statement	Jurisdiction	Branch Office	Jurisdiction	YES	YES	YES			2	5.00
L018	Bosque County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction						2	25.00
L018	Bosque County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L018	Bosque County	Final	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L019C2	Bowie Central Appr. Dist.	33.11	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L019C2	Bowie Central Appr. Dist.	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L019C2	Bowie Central Appr. Dist.	Tax Lien	Jurisdiction	Branch Office	Alternate		YES				2	25.00
L019C2	Bowie Central Appr. Dist.	Foreclosure	Jurisdiction	Branch Office	Alternate		YES				2	100.00
L019C2	Bowie Central Appr. Dist.	Final	Jurisdiction	Branch Office	Alternate		YES				2	100.00
L019C2	Bowie Central Appr. Dist.	Half_Pay_I	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L019C2	Bowie Central Appr. Dist.	Half_Pay_II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L019C2	Bowie Central Appr. Dist.	Suit	Jurisdiction	Branch Office	Alternate		YES				2	50.00
L019C2	Bowie Central Appr. Dist.	Deferral	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L021	Brazos County	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L021	Brazos County	Tax Lien	Jurisdiction	Branch Office	Alternate		YES				2	25.00
L021	Brazos County	Foreclosure	Jurisdiction	Branch Office	Alternate		YES				2	100.00
L021	Brazos County	Final	Jurisdiction	Branch Office	Alternate		YES				2	100.00
L021	Brazos County	Half Pay II Letter with no Tax Amounts	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L021	Brazos County	Half_Pay_I	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L025AD	Brown CAD	33.11	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L025AD	Brown CAD	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L025AD	Brown CAD	Tax Lien	Jurisdiction	Branch Office	Alternate		YES	YES			2	25.00
L025AD	Brown CAD	Foreclosure	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L025AD	Brown CAD	Final	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L026C2	Somerville, City of	33.11	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L026C2	Somerville, City of	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L026C2	Somerville, City of	Tax Lien	Jurisdiction	Branch Office	Alternate						2	25.00
L026C2	Somerville, City of	Foreclosure	Jurisdiction	Branch Office	Alternate						2	100.00
L026C2	Somerville, City of	Final	Jurisdiction	Branch Office	Alternate						2	100.00
L027AD	Burnet Central Appr Dist	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L027AD	Burnet Central Appr Dist	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L027AD	Burnet Central Appr Dist	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L027AD	Burnet Central Appr Dist	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L027AD	Burnet Central Appr Dist	Default Payout	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L029AD	Calhoun County Appr Dist	33.11	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L029AD	Calhoun County Appr Dist	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L029AD	Calhoun County Appr Dist	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L029AD	Calhoun County Appr Dist	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L029AD	Calhoun County Appr Dist	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L030	Callahan County	33.11	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L030	Callahan County	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L030	Callahan County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	25.00
L030	Callahan County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	100.00
L030	Callahan County	Final	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	100.00
L037	Cherokee County	33.11	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L037	Cherokee County	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L037	Cherokee County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction	YES	YES				2	25.00
L037	Cherokee County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction	YES	YES				2	100.00
L037	Cherokee County	Final	Jurisdiction	Branch Office	Jurisdiction	YES	YES				2	100.00
L037	Cherokee County	Suit	Jurisdiction	Branch Office	Jurisdiction	YES	YES				2	50.00
L037AD	Cherokee CAD	33.11	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L037AD	Cherokee CAD	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L037AD	Cherokee CAD	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L037AD	Cherokee CAD	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L037AD	Cherokee CAD	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L037AD	Cherokee CAD	Suit	Jurisdiction	Branch Office	Jurisdiction		YES				2	50.00
L043C3	Saint Paul, Town of	Tax Lien	Jurisdiction	Branch Office	Alternate		YES		YES		2	5.00
L043C3	Saint Paul, Town of	Foreclosure	Jurisdiction	Branch Office	Alternate		YES		YES		2	5.00
L043C3	Saint Paul, Town of	Final	Jurisdiction	Branch Office	Alternate		YES		YES		2	5.00
L043S3	Celina I. S. D.	Tax Lien	Jurisdiction	Branch Office	Alternate		YES		YES		2	25.00
L043S3	Celina I. S. D.	Foreclosure	Jurisdiction	Branch Office	Alternate		YES		YES		2	100.00
L043S3	Celina I. S. D.	Final	Jurisdiction	Branch Office	Alternate		YES		YES		2	100.00
L046	Comal County	Tax Lien	Jurisdiction	Branch Office	Alternate		YES	YES			2	25.00
L046	Comal County	Foreclosure	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L046	Comal County	Final	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L047	Comanche County	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L047	Comanche County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction						2	25.00
L047	Comanche County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L047	Comanche County	Final	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L050	Coryell County	Tax Lien	Jurisdiction	Branch Office	Alternate		YES				2	25.00
L050	Coryell County	Foreclosure	Jurisdiction	Branch Office	Alternate		YES				2	100.00
L050	Coryell County	Final	Jurisdiction	Branch Office	Alternate		YES				2	100.00
L056	Dallam County	33.11	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L056	Dallam County	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L056	Dallam County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction						2	25.00
L056	Dallam County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L056	Dallam County	Final	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L056AD	Dallam CAD	33.11	Jurisdiction	Branch Office	Jurisdiction			YES			2	5.00
L056AD	Dallam CAD	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction			YES			2	5.00
L056AD	Dallam CAD	Tax Lien	Jurisdiction	Branch Office	Alternate			YES			2	25.00
L056AD	Dallam CAD	Foreclosure	Jurisdiction	Branch Office	Alternate			YES			2	100.00
L056AD	Dallam CAD	Final	Jurisdiction	Branch Office	Alternate			YES			2	100.00
L061	Denton County	Tax Lien	Jurisdiction	Branch Office	Alternate		YES			YES	2	25.00
L061	Denton County	Foreclosure	Jurisdiction	Branch Office	Alternate		YES			YES	2	100.00
L061	Denton County	Final	Jurisdiction	Branch Office	Alternate		YES			YES	2	100.00
L067AD	Eastland CAD	33.11	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L067AD	Eastland CAD	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L067AD	Eastland CAD	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L067AD	Eastland CAD	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L067AD	Eastland CAD	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L067S3	Gorman I. S. D.	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L067S3	Gorman I. S. D.	Tax Lien	Jurisdiction	Branch Office	Alternate						2	25.00
L067S3	Gorman I. S. D.	Foreclosure	Jurisdiction	Branch Office	Alternate						2	100.00
L067S3	Gorman I. S. D.	Final	Jurisdiction	Branch Office	Alternate						2	100.00
L072	Erath County	33.11	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L072	Erath County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction					YES	2	25.00
L072	Erath County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction					YES	2	100.00
L072	Erath County	Final	Jurisdiction	Branch Office	Jurisdiction					YES	2	100.00
L077AD	Floyd CAD	33.11	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L077AD	Floyd CAD	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L077AD	Floyd CAD	Tax Lien	Jurisdiction	Branch Office	Alternate		YES				2	25.00
L077AD	Floyd CAD	Foreclosure	Jurisdiction	Branch Office	Alternate		YES				2	100.00
L077AD	Floyd CAD	Final	Jurisdiction	Branch Office	Alternate		YES				2	100.00
L081	Freestone County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction					YES	2	25.00
L081	Freestone County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction					YES	2	100.00
L081	Freestone County	Final	Jurisdiction	Branch Office	Jurisdiction					YES	2	100.00
L092C2	Gladewater, City (Gregg)	Tax Lien	Alternate	Branch Office	Jurisdiction			YES			2	25.00
L092C2	Gladewater, City (Gregg)	Foreclosure	Alternate	Branch Office	Jurisdiction			YES			2	100.00
L092C2	Gladewater, City (Gregg)	Final	Alternate	Branch Office	Jurisdiction			YES			2	100.00
L092C2	Gladewater, City (Gregg)	Suit	Alternate	Branch Office	Jurisdiction			YES			2	50.00
L092S1	Gladewater I.S.D.	33.11	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L092S1	Gladewater I.S.D.	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L092S1	Gladewater I.S.D.	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L092S1	Gladewater I.S.D.	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L092S1	Gladewater I.S.D.	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L092S1	Gladewater I.S.D.	Suit	Jurisdiction	Branch Office	Jurisdiction		YES				2	50.00
L092S1	Gladewater I.S.D.	Statement	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L092S2	Pine Tree I. S. D.	33.11	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L092S2	Pine Tree I. S. D.	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L092S2	Pine Tree I. S. D.	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L092S2	Pine Tree I. S. D.	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L092S2	Pine Tree I. S. D.	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L092S2	Pine Tree I. S. D.	Suit	Jurisdiction	Branch Office	Jurisdiction		YES				2	50.00
L093AD	Grimes CAD	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES		YES		2	5.00
L093AD	Grimes CAD	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES		YES		2	25.00
L093AD	Grimes CAD	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES		YES		2	100.00
L093AD	Grimes CAD	Final	Jurisdiction	Branch Office	Jurisdiction		YES		YES		2	100.00
L094	Guadalupe County	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L094	Guadalupe County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L094	Guadalupe County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L094	Guadalupe County	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L094	Guadalupe County	Default Payout	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L100	Hardin County	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L100	Hardin County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction						2	25.00
L100	Hardin County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L100	Hardin County	Final	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L100	Hardin County	Default Payout	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L102	Harrison County	33.11	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L102	Harrison County	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L102	Harrison County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L102	Harrison County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L102	Harrison County	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L102	Harrison County	Suit	Jurisdiction	Branch Office	Jurisdiction		YES				2	50.00
L102AD	Harrison Cent Appr Dist	33.11	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L102AD	Harrison Cent Appr Dist	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L102AD	Harrison Cent Appr Dist	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	25.00
L102AD	Harrison Cent Appr Dist	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	100.00
L102AD	Harrison Cent Appr Dist	Final	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	100.00
L102AD	Harrison Cent Appr Dist	Suit	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	50.00
L103AD	Hartley CAD	33.11	Jurisdiction	Branch Office	Jurisdiction			YES			2	5.00
L103AD	Hartley CAD	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction			YES			2	5.00
L103AD	Hartley CAD	Tax Lien	Jurisdiction	Branch Office	Jurisdiction			YES			2	25.00
L103AD	Hartley CAD	Foreclosure	Jurisdiction	Branch Office	Jurisdiction			YES			2	100.00
L103AD	Hartley CAD	Final	Jurisdiction	Branch Office	Jurisdiction			YES			2	100.00
L105	Hays County	33.07 Client I	Alternate	Alternate	Jurisdiction		YES	YES			2	5.00
L105	Hays County	Tax Lien	Alternate	Alternate	Alternate			YES	YES		2	25.00
L105	Hays County	Foreclosure	Alternate	Alternate	Alternate			YES	YES		2	100.00
L105	Hays County	Final	Alternate	Alternate	Alternate			YES	YES		2	100.00
L107	Henderson County	33.11	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L107	Henderson County	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L107	Henderson County	Tax Lien	Jurisdiction	Branch Office	Alternate			YES			2	25.00
L107	Henderson County	Foreclosure	Jurisdiction	Branch Office	Alternate			YES			2	100.00
L107	Henderson County	Final	Jurisdiction	Branch Office	Alternate			YES			2	100.00
L107	Henderson County	Suit	Jurisdiction	Branch Office	Alternate			YES			2	50.00
L109	Hill County	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L109	Hill County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction						2	25.00
L109	Hill County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L109	Hill County	Final	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L109AD	Hill County Appraisal District	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L109AD	Hill County Appraisal District	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	25.00
L109AD	Hill County Appraisal District	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	100.00
L109AD	Hill County Appraisal District	Final	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	100.00
L118	Irion County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction			YES			2	25.00
L118	Irion County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction			YES			2	100.00
L118	Irion County	Final	Jurisdiction	Branch Office	Jurisdiction			YES			2	100.00
L121	Jasper County Tax Units	Tax Lien	Alternate	Branch Office	Alternate				YES		2	25.00
L121	Jasper County Tax Units	Foreclosure	Alternate	Branch Office	Alternate				YES		2	100.00
L121	Jasper County Tax Units	Final	Alternate	Branch Office	Alternate				YES		2	100.00
L141AD	Lampasas CAD	33.11	Jurisdiction	Field Office	Jurisdiction		YES	YES			2	5.00
L141AD	Lampasas CAD	33.07 Client II	Jurisdiction	Field Office	Jurisdiction		YES	YES			2	5.00
L141AD	Lampasas CAD	Tax Lien	Jurisdiction	Field Office	Alternate		YES	YES			2	25.00
L141AD	Lampasas CAD	Foreclosure	Jurisdiction	Field Office	Alternate		YES	YES			2	100.00
L141AD	Lampasas CAD	Final	Jurisdiction	Field Office	Alternate		YES	YES			2	100.00
L145	Leon County	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES		YES		2	5.00
L145	Leon County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction					YES	2	25.00
L145	Leon County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction					YES	2	100.00
L145	Leon County	Final	Jurisdiction	Branch Office	Jurisdiction					YES	2	100.00
L147	Limestone County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction					YES	2	25.00
L147	Limestone County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction					YES	2	100.00
L147	Limestone County	Final	Jurisdiction	Branch Office	Jurisdiction					YES	2	100.00
L153AD	Lynn County Appr Dist	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L153AD	Lynn County Appr Dist	Tax Lien	Jurisdiction	Branch Office	Jurisdiction						2	25.00
L153AD	Lynn County Appr Dist	Foreclosure	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L153AD	Lynn County Appr Dist	Final	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L157AD	Mason CAD	33.11	Jurisdiction	Branch Office	Jurisdiction			YES			2	5.00
L157AD	Mason CAD	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction			YES			2	5.00
L157AD	Mason CAD	Tax Lien	Jurisdiction	Branch Office	Alternate			YES			2	25.00
L157AD	Mason CAD	Foreclosure	Jurisdiction	Branch Office	Alternate			YES			2	100.00
L157AD	Mason CAD	Final	Jurisdiction	Branch Office	Alternate			YES			2	100.00
L160AD	McCulloch CAD	33.11	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L160AD	McCulloch CAD	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L160AD	McCulloch CAD	Tax Lien	Jurisdiction	Branch Office	Alternate		YES	YES			2	25.00
L160AD	McCulloch CAD	Foreclosure	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L160AD	McCulloch CAD	Final	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L161C2	Waco, City et al	Tax Lien	Jurisdiction	Branch Office	Alternate			YES			2	25.00
L161C2	Waco, City et al	Foreclosure	Jurisdiction	Branch Office	Alternate			YES			2	100.00
L161C2	Waco, City et al	Final	Jurisdiction	Branch Office	Alternate			YES			2	100.00
L163	Medina County	33.11	Jurisdiction	Branch Office	Jurisdiction		YES			YES	2	5.00
L163	Medina County	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES			YES	2	5.00
L163	Medina County	Tax Lien	Jurisdiction	Branch Office	Alternate		YES			YES	2	25.00
L163	Medina County	Foreclosure	Jurisdiction	Branch Office	Alternate		YES			YES	2	100.00
L163	Medina County	Final	Jurisdiction	Branch Office	Alternate		YES			YES	2	100.00
L165AD	Midland Central Appr Dist	33.11	Alternate	Branch Office	Jurisdiction		YES	YES			2	5.00
L165AD	Midland Central Appr Dist	33.07 Client II	Alternate	Branch Office	Jurisdiction		YES	YES			2	5.00
L165AD	Midland Central Appr Dist	Tax Lien	Alternate Return	Branch Office	Alternate			YES	YES		2	25.00
L165AD	Midland Central Appr Dist	Foreclosure	Alternate Return	Branch Office	Alternate			YES	YES		2	100.00
L165AD	Midland Central Appr Dist	Final	Alternate Return	Branch Office	Alternate			YES	YES		2	100.00
L165AD	Midland Central Appr Dist	Half Pay II Letter with no Tax Amounts	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L165AD	Midland Central Appr Dist	Statement	Alternate	Branch Office	Jurisdiction		YES	YES			2	5.00
L166	Milam County	33.11	Jurisdiction	Branch Office	Jurisdiction					YES	2	5.00
L166	Milam County	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction					YES	2	5.00
L166	Milam County	Tax Lien	Jurisdiction	Branch Office	Alternate					YES	2	25.00
L166	Milam County	Foreclosure	Jurisdiction	Branch Office	Alternate					YES	2	100.00
L166	Milam County	Final	Jurisdiction	Branch Office	Alternate					YES	2	100.00
L166	Milam County	Half Pay II Letter with no Tax Amounts	Jurisdiction	Branch Office	Jurisdiction					YES	2	5.00
L166	Milam County	Statement	Jurisdiction	Branch Office	Jurisdiction					YES	2	5.00
L176	Newton County	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L176	Newton County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L176	Newton County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L176	Newton County	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L176	Newton County	Default Payout	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L176S1	Newton I. S. D./City	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L176S1	Newton I. S. D./City	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L176S1	Newton I. S. D./City	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L176S1	Newton I. S. D./City	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L176S1	Newton I. S. D./City	Default Payout	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L183S3	Panola County Tax Units	33.11	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L183S3	Panola County Tax Units	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L183S3	Panola County Tax Units	Tax Lien	Jurisdiction	Branch Office	Alternate						2	15.00
L183S3	Panola County Tax Units	Foreclosure	Jurisdiction	Branch Office	Alternate						2	15.00
L183S3	Panola County Tax Units	Final	Jurisdiction	Branch Office	Alternate						2	15.00
L183S3	Panola County Tax Units	Suit	Jurisdiction	Branch Office	Alternate						2	15.00
L193	Real County	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L193	Real County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L193	Real County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L193	Real County	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L193S2	Nueces Canyon CISD	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction						2	5.00
L193S2	Nueces Canyon CISD	Tax Lien	Jurisdiction	Branch Office	Jurisdiction						2	25.00
L193S2	Nueces Canyon CISD	Foreclosure	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L193S2	Nueces Canyon CISD	Final	Jurisdiction	Branch Office	Jurisdiction						2	100.00
L195AD	Reeves County Tax Districts	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES	YES	YES		2	5.00
L195AD	Reeves County Tax Districts	Tax Lien	Jurisdiction	Branch Office	Jurisdiction			YES		YES	2	25.00
L195AD	Reeves County Tax Districts	Foreclosure	Jurisdiction	Branch Office	Jurisdiction			YES		YES	2	100.00
L195AD	Reeves County Tax Districts	Final	Jurisdiction	Branch Office	Jurisdiction			YES		YES	2	100.00
L200	Runnels County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L200	Runnels County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L200	Runnels County	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L200	Runnels County	Default Payout	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L201S1	Tatum I.S.D.	33.11	Alternate	Branch Office	Alternate						2	5.00
L201S1	Tatum I.S.D.	Tax Lien	Alternate	Branch Office	Alternate						2	15.00
L201S1	Tatum I.S.D.	Foreclosure	Alternate	Branch Office	Alternate						2	15.00
L201S1	Tatum I.S.D.	Final	Alternate	Branch Office	Alternate						2	15.00
L201S1	Tatum I.S.D.	Suit	Alternate	Branch Office	Alternate						2	15.00
L209AD	Shackelford Co Appr Dist	33.11	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L209AD	Shackelford Co Appr Dist	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L209AD	Shackelford Co Appr Dist	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	25.00
L209AD	Shackelford Co Appr Dist	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	100.00
L209AD	Shackelford Co Appr Dist	Final	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	100.00
L215	Stephens County	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L215	Stephens County	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L215	Stephens County	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L215	Stephens County	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L215	Stephens County	Default Payout	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L220C2	Westworth Village, City	Tax Lien	Jurisdiction	Branch Office	Alternate		YES	YES			2	25.00
L220C2	Westworth Village, City	Foreclosure	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L220C2	Westworth Village, City	Final	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L221AD	Taylor Co Cent.Appr.Dist.	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L221AD	Taylor Co Cent.Appr.Dist.	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L221AD	Taylor Co Cent.Appr.Dist.	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L221AD	Taylor Co Cent.Appr.Dist.	Default Payout	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L223AD	Terry County Appr Dist	33.11	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L223AD	Terry County Appr Dist	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES				2	5.00
L223AD	Terry County Appr Dist	Tax Lien	Jurisdiction	Branch Office	Jurisdiction		YES				2	25.00
L223AD	Terry County Appr Dist	Foreclosure	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L223AD	Terry County Appr Dist	Final	Jurisdiction	Branch Office	Jurisdiction		YES				2	100.00
L230C2	Gladewater, City (Upshur	33.11	Alternate	Branch Office	Jurisdiction			YES			2	5.00
L230C2	Gladewater, City (Upshur)	33.07 Client II	Alternate	Branch Office	Jurisdiction			YES			2	5.00
L230C2	Gladewater, City (Upshur)	Tax Lien	Alternate	Branch Office	Jurisdiction			YES			2	25.00
L230C2	Gladewater, City (Upshur)	Foreclosure	Alternate	Branch Office	Jurisdiction			YES			2	100.00
L230C2	Gladewater, City (Upshur)	Final	Alternate	Branch Office	Jurisdiction			YES			2	100.00
L230C2	Gladewater, City (Upshur)	Suit	Alternate	Branch Office	Jurisdiction			YES			2	50.00
L233S1	Comstock I. S. D.	33.07 Client I	Jurisdiction	Branch Office	Jurisdiction				YES		2	5.00
L233S1	Comstock I. S. D.	Tax Lien	Jurisdiction	Branch Office	Jurisdiction				YES		2	25.00
L233S1	Comstock I. S. D.	Foreclosure	Jurisdiction	Branch Office	Jurisdiction				YES		2	100.00
L233S1	Comstock I. S. D.	Final	Jurisdiction	Branch Office	Jurisdiction				YES		2	100.00
L241	Wharton County	33.11	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L241	Wharton County	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction		YES	YES			2	5.00
L241	Wharton County	Tax Lien	Jurisdiction	Branch Office	Alternate		YES	YES			2	25.00
L241	Wharton County	Foreclosure	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L241	Wharton County	Final	Jurisdiction	Branch Office	Alternate		YES	YES			2	100.00
L246	Williamson County	33.11	Jurisdiction	Branch Office	Jurisdiction	YES	YES				2	5.00
L246	Williamson County	33.07 Client II	Jurisdiction	Branch Office	Jurisdiction	YES	YES				2	5.00
L246	Williamson County	Tax Lien	Jurisdiction	Branch Office	Alternate	YES	YES				2	25.00
L246	Williamson County	Foreclosure	Jurisdiction	Branch Office	Alternate	YES	YES				2	100.00
L246	Williamson County	Final	Jurisdiction	Branch Office	Alternate	YES	YES				2	100.00
L246	Williamson County	Statement	Jurisdiction	Branch Office	Jurisdiction	YES	YES				2	5.00";
    }
}