using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GenerateMassMailDefaultsCsvFile : RequestHandler<GenerateMassMailDefaultsCsvFile.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMassMailDefaultsCsvFile(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private Alert Generate()
        {
            var jurisdictionLookup = _mediator.GetAllJurisdictions().ToDictionary(x => x.Key, x => x);
            var massMailDefaults = jurisdictionLookup.Keys
                .Select(x => _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(x.ToFullyQualifiedRavenDbId<RavenJurisdictionMassMailDefault>()))
                .Where(x => !(x is null))
                .ToList();
            var converters = new Dictionary<string, Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>>
            {
                // ------------------- Tuple's int is the output column order
                { "Jurisdiction Code", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(0, x => jurisdictionLookup[x.JurisdictionKey].JurisdictionCode) },
                { "Jurisdiction Name", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(10, x => jurisdictionLookup[x.JurisdictionKey].ContractSortName) },
                { "Active", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(20, x => (!jurisdictionLookup[x.JurisdictionKey].Inactive).ToString()) },
                { "Default Letterhead Address Type", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(30, x => x.DefaultLetterheadAddressType?.Description ?? "") },
                { "Default Letterhead Address", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(40, x => x.DefaultLetterheadAddressType?.GetAddressIfValid(jurisdictionLookup[x.JurisdictionKey])?.FormatUsingSeparator(",") ?? "") },
                { "Default Return Address Type", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(50, x => x.DefaultReturnAddressType?.Description ?? "") },
                { "Default Return Address", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(60, x => x.DefaultReturnAddressType?.GetAddressIfValid(jurisdictionLookup[x.JurisdictionKey])?.FormatUsingSeparator(",") ?? "") },
                { "Default Letter Phone Number Type", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(70, x => x.DefaultLetterPhoneNumberType?.Description ?? "") },
                { "Default Letter Phone Number", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(80, x => x.DefaultLetterPhoneNumberType?.GetPhoneNumberIfValid(jurisdictionLookup[x.JurisdictionKey]) ?? "") },

                { "Mass Mail Contact Name", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(100, x => x.MassMailContactName ?? "") },
                { "Mass Mail Contact Type", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(110, x => x.MassMailContactType ?? "") },
                { "Mass Mail Phone Info", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(120, x => x.MassMailPhoneInfo ?? "") },
                { "Mass Mail Fax Info", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(140, x => x.MassMailFaxInfo ?? "") },
                { "Mass Mail Email", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(160, x => x.MassMailEmail ?? "") },

                { "Minimum Tax Amount", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(210, x => x.MinimumTaxAmount?.ToString()) },
                { "Letters Per Envelope", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(220, x => x.NumberOfLettersPerEnvelope.ToString()) },
                { "Number Of Months", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(230, x => x.NumberOfMonths.ToString()) },
                { "Letter Name", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(240, x => x.LetterName ?? "") },
                { "Pay Name", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(250, x => x.PayName ?? "") },
                { "Credit Card Statement", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(260, x => x.CreditCardStatement.Replace("\r"," ").Replace("\n"," ")) },
                { "Pay In Person Statement", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(270, x => x.PayInPersonStatement.Replace("\r"," ").Replace("\n"," ")) },
                { "Special Statement 1", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(280, x => x.SpecialStatement1.Replace("\r"," ").Replace("\n"," ")) },
                { "Special Statement 2", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(285, x => x.SpecialStatement2.Replace("\r"," ").Replace("\n"," ")) },
                { "Mass Mail Instructions", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(290, x => x.MassMailInstructions.Replace("\r"," ").Replace("\n"," ")) },

                { "Mailing Address", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(300, x => jurisdictionLookup[x.JurisdictionKey].MailingAddress?.FormatUsingSeparator(",") ?? "") },
                { "Mailing Care Of", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(310, x => jurisdictionLookup[x.JurisdictionKey].MailingAddress?.CareOf ?? "") },
                { "Mailing Street", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(320, x => jurisdictionLookup[x.JurisdictionKey].MailingAddress?.Street ?? "") },
                { "Mailing City", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(330, x => jurisdictionLookup[x.JurisdictionKey].MailingAddress?.City ?? "") },
                { "Mailing State", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(340, x => jurisdictionLookup[x.JurisdictionKey].MailingAddress?.State?.Key ?? "") },
                { "Mailing Zip Code", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(350, x => jurisdictionLookup[x.JurisdictionKey].MailingAddress?.ZipCode ?? "") },
                { "Mailing Zip Plus", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(360, x => jurisdictionLookup[x.JurisdictionKey].MailingAddress?.ZipPlus ?? "") },

                { "Branch Office Address", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(400, x => jurisdictionLookup[x.JurisdictionKey].BranchOffice?.MailingAddress.FormatUsingSeparator(",") ?? "") },
                { "Branch Office Address Care Of", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(410, x => jurisdictionLookup[x.JurisdictionKey].BranchOffice?.MailingAddress.CareOf ?? "") },
                { "Branch Office Street", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(420, x => jurisdictionLookup[x.JurisdictionKey].BranchOffice?.MailingAddress.Street ?? "") },
                { "Branch Office City", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(430, x => jurisdictionLookup[x.JurisdictionKey].BranchOffice?.MailingAddress.City ?? "") },
                { "Branch Office State", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(440, x => jurisdictionLookup[x.JurisdictionKey].BranchOffice?.MailingAddress.State?.Key ?? "") },
                { "Branch Office Zip Code", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(450, x => jurisdictionLookup[x.JurisdictionKey].BranchOffice?.MailingAddress.ZipCode ?? "") },
                { "Branch Office Zip Plus", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(460, x => jurisdictionLookup[x.JurisdictionKey].BranchOffice?.MailingAddress.ZipPlus ?? "") },

                { "Field Office Address", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(500, x => jurisdictionLookup[x.JurisdictionKey].FieldOffice?.MailingAddress.FormatUsingSeparator(",")) },
                { "Field Office Address Care Of", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(510, x => jurisdictionLookup[x.JurisdictionKey].FieldOffice?.MailingAddress.CareOf ?? "") },
                { "Field Office Street", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(520, x => jurisdictionLookup[x.JurisdictionKey].FieldOffice?.MailingAddress.Street ?? "") },
                { "Field Office City", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(530, x => jurisdictionLookup[x.JurisdictionKey].FieldOffice?.MailingAddress.City ?? "") },
                { "Field Office State", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(540, x => jurisdictionLookup[x.JurisdictionKey].FieldOffice?.MailingAddress.State?.Key ?? "") },
                { "Field Office Zip Code", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(550, x => jurisdictionLookup[x.JurisdictionKey].FieldOffice?.MailingAddress.ZipCode ?? "") },
                { "Field Office Zip Plus", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(560, x => jurisdictionLookup[x.JurisdictionKey].FieldOffice?.MailingAddress.ZipPlus ?? "") },

                { "Alternate Address", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(600, x => jurisdictionLookup[x.JurisdictionKey].AlternateAddress?.FormatUsingSeparator(",") ?? "") },
                { "Alternate Care Of", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(610, x => jurisdictionLookup[x.JurisdictionKey].AlternateAddress?.CareOf ?? "") },
                { "Alternate Street", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(620, x => jurisdictionLookup[x.JurisdictionKey].AlternateAddress?.Street ?? "") },
                { "Alternate City", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(630, x => jurisdictionLookup[x.JurisdictionKey].AlternateAddress?.City ?? "") },
                { "Alternate State", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(640, x => jurisdictionLookup[x.JurisdictionKey].AlternateAddress?.State?.Key ?? "") },
                { "Alternate Zip Code", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(650, x => jurisdictionLookup[x.JurisdictionKey].AlternateAddress?.ZipCode ?? "") },
                { "Alternate Zip Plus", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(660, x => jurisdictionLookup[x.JurisdictionKey].AlternateAddress?.ZipPlus ?? "") },

                { "Alternate Return Care Of", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(700, x => jurisdictionLookup[x.JurisdictionKey].AlternateReturnAddress?.CareOf ?? "") },
                { "Alternate Return Street", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(710, x => jurisdictionLookup[x.JurisdictionKey].AlternateReturnAddress?.Street ?? "") },
                { "Alternate Return City", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(720, x => jurisdictionLookup[x.JurisdictionKey].AlternateReturnAddress?.City ?? "") },
                { "Alternate Return State", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(730, x => jurisdictionLookup[x.JurisdictionKey].AlternateReturnAddress?.State?.Key ?? "") },
                { "Alternate Return Zip Code", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(740, x => jurisdictionLookup[x.JurisdictionKey].AlternateReturnAddress?.ZipCode ?? "") },
                { "Alternate Return Zip Plus", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(750, x => jurisdictionLookup[x.JurisdictionKey].AlternateReturnAddress?.ZipPlus ?? "") },

                { "Jurisdiction Phone Number", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(800, x => jurisdictionLookup[x.JurisdictionKey].Phone?.Number ?? "") },
                { "Jurisdiction Phone Extension", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(810, x => jurisdictionLookup[x.JurisdictionKey].Phone?.Extension ?? "") },
                { "Jurisdiction Alternate Phone Number", new Tuple<int, Func<RavenJurisdictionMassMailDefault, string>>(810, x => jurisdictionLookup[x.JurisdictionKey].AlternatePhoneNumber ?? "") },
            };

            var columnsInOutputOrder = converters.OrderBy(x => x.Value.Item1).ToList();
            var convertersInOrder = columnsInOutputOrder.Select(x => x.Value.Item2).ToArray();
            var columnsHeadingsInOrder = columnsInOutputOrder.Select(x => x.Key).ToArray();
            var headingsDict = Enumerable.Range(0, columnsHeadingsInOrder.Length)
                .ToDictionary(headingIndex => columnsHeadingsInOrder[headingIndex], fieldIndex => fieldIndex);

            var records = massMailDefaults
                .Select(x => new Record(convertersInOrder.Select(f => f(x)), headingsDict))
                .ToList();
            var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;
            // ReSharper disable once StringLiteralTypo
            var fileDownloadInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Csv.MimeType, "Mass Mail Defaults " + _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".csv");
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadMassMailDefaultsCsvFile.SessionKey, fileDownloadInfo, "Export")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Generate();
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}