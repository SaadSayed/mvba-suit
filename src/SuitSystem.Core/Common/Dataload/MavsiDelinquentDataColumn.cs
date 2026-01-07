using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
    public static class MavsiDelinquentDataColumn
    {
        public static class FieldNames
        {
            public static readonly string RoleCode = MavsiCurrentDataColumn.FieldNames.RoleCode;
            public static readonly string DistributionCode = MavsiCurrentDataColumn.FieldNames.DistributionCode;
            public static readonly string AccountNumber = MavsiCurrentDataColumn.FieldNames.AccountNumber;
            public static readonly string Year = "Year";
            public static readonly string SubjurisdictionCode = MavsiCurrentDataColumn.FieldNames.SubjurisdictionCode;
            public static readonly string OwnerName = MavsiCurrentDataColumn.FieldNames.OwnerName;
            public static readonly string AddressLine1 = MavsiCurrentDataColumn.FieldNames.AddressLine1;
            public static readonly string AddressLine2 = MavsiCurrentDataColumn.FieldNames.AddressLine2;
            public static readonly string City = MavsiCurrentDataColumn.FieldNames.City;
            public static readonly string State = MavsiCurrentDataColumn.FieldNames.State;
            public static readonly string Zip = MavsiCurrentDataColumn.FieldNames.Zip;
            public static readonly string ZipPlus = MavsiCurrentDataColumn.FieldNames.ZipPlus;
            public static readonly string Addition = MavsiCurrentDataColumn.FieldNames.Addition;
            public static readonly string Block = MavsiCurrentDataColumn.FieldNames.Block;
            public static readonly string Lot = MavsiCurrentDataColumn.FieldNames.Lot;
            public static readonly string LegalDescriptionLine1 = MavsiCurrentDataColumn.FieldNames.LegalDescriptionLine1;
            public static readonly string LegalDescriptionLine2 = MavsiCurrentDataColumn.FieldNames.LegalDescriptionLine2;
            public static readonly string LegalDescriptionLine3 = MavsiCurrentDataColumn.FieldNames.LegalDescriptionLine3;
            public static readonly string LegalDescriptionLine4 = MavsiCurrentDataColumn.FieldNames.LegalDescriptionLine4;
            public static readonly string SuitNumber = "SuitNumber";
            public static readonly string TotalOriginalTaxDue = MavsiCurrentDataColumn.FieldNames.TotalOriginalTaxDue;
            public static readonly string TaxesDueAsOfLastPaymentDate = "TaxesDueAsOfLastPaymentDate";
            public static readonly string PAndIDueAsOfLastPaymentDate = "PAndIDueAsOfLastPaymentDate";
            public static readonly string AttorneyFeesDueAsOfLastPaymentDate = "AttorneyFeesDueAsOfLastPaymentDate";
            public static readonly string TaxesPaidAsOfLastPaymentDate = "TaxesPaidAsOfLastPaymentDate";
            public static readonly string PAndIPaidAsOfLastPaymentDate = "PAndIPaidAsOfLastPaymentDate";
            public static readonly string AttorneyFeesPaidAsOfLastPaymentDate = "AttorneyFeesPaidAsOfLastPaymentDate";
            public static readonly string LastPaymentDate = "LastPaymentDate";
            public static readonly string DocumentType = "DocumentType";
            public static readonly string PartialPayFlag = "PartialPayFlag";
            public static readonly string PaidFlag = MavsiCurrentDataColumn.FieldNames.PaidFlag;
            public static readonly string DateJudgmentWasPlaced = "DateJudgmentWasPlaced";
            public static readonly string PAndIDueAsOfJudgmentDate = "PAndIDueAsOfJudgmentDate";
            public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
        }

        static MavsiDelinquentDataColumn()
        {
            var columnDefinitions = new[]
            {
                new FileColumnDefinition(FieldNames.RoleCode, "LAW-RCODE", 1, DataColumnContentType.Int, 1, 0, true),
                new FileColumnDefinition(FieldNames.DistributionCode, "LAW-DCODE", 2, DataColumnContentType.Int, 2, 1, true),
                new FileColumnDefinition(FieldNames.AccountNumber, "LAW-ACCTNO", 18, DataColumnContentType.String, 4, 2, true),
                new FileColumnDefinition(FieldNames.Year, "LAW-YEAR", 4, DataColumnContentType.Year, 22, 3, true),
                new FileColumnDefinition(FieldNames.SubjurisdictionCode, "LAW-JURCD", 2, DataColumnContentType.String, 26, 4, true),
                new FileColumnDefinition(FieldNames.OwnerName, "LAW-NAME", 25, DataColumnContentType.String, 28, 5, true),
                new FileColumnDefinition(FieldNames.AddressLine1, "LAW-ADDR1", 25, DataColumnContentType.String, 53, 6, true),
                new FileColumnDefinition(FieldNames.AddressLine2, "LAW-ADDR2", 25, DataColumnContentType.String, 78, 7, true),
                new FileColumnDefinition(FieldNames.City, "LAW-CITY", 23, DataColumnContentType.String, 103, 8, true),
                new FileColumnDefinition(FieldNames.State, "LAW-STATE", 2, DataColumnContentType.String, 126, 9, true),
                new FileColumnDefinition(FieldNames.Zip, "LAW-ZIP", 6, DataColumnContentType.String, 128, 10, true),
                new FileColumnDefinition(FieldNames.ZipPlus, "LAW-ZIP PLUS", 4, DataColumnContentType.String, 134, 11, true),
                new FileColumnDefinition(FieldNames.Addition, "LAW-ADDTN", 10, DataColumnContentType.String, 138, 12),
                new FileColumnDefinition(FieldNames.Block, "LAW-BLOCK", 5, DataColumnContentType.String, 148, 13),
                new FileColumnDefinition(FieldNames.Lot, "LAW-LOT", 5, DataColumnContentType.String, 153, 14),
                new FileColumnDefinition(FieldNames.LegalDescriptionLine1, "LAW-LINE1", 20, DataColumnContentType.String, 158, 15, true),
                new FileColumnDefinition(FieldNames.LegalDescriptionLine2, "LAW-LINE2", 20, DataColumnContentType.String, 178, 16, true),
                new FileColumnDefinition(FieldNames.LegalDescriptionLine3, "LAW-LINE3", 20, DataColumnContentType.String, 198, 17, true),
                new FileColumnDefinition(FieldNames.LegalDescriptionLine4, "LAW-LINE4", 20, DataColumnContentType.String, 218, 18, true),
                new FileColumnDefinition(FieldNames.SuitNumber, "LAW-SUIT", 10, DataColumnContentType.String, 238, 19, true),
                new FileColumnDefinition(FieldNames.TotalOriginalTaxDue, "LAW-TAXDUE", 10, DataColumnContentType.Decimal, 248, 20, true),
                new FileColumnDefinition(FieldNames.TaxesDueAsOfLastPaymentDate, "LAW-JURTAX", 8, DataColumnContentType.Decimal, 258, 21),
                new FileColumnDefinition(FieldNames.PAndIDueAsOfLastPaymentDate, "LAW-DPIDUE", 8, DataColumnContentType.Decimal, 266, 22),
                new FileColumnDefinition(FieldNames.AttorneyFeesDueAsOfLastPaymentDate, "LAW-FEESDUE", 8, DataColumnContentType.Decimal, 274, 23),
                new FileColumnDefinition(FieldNames.TaxesPaidAsOfLastPaymentDate, "LAW-TAXPAID", 10, DataColumnContentType.Decimal, 282, 24),
                new FileColumnDefinition(FieldNames.PAndIPaidAsOfLastPaymentDate, "LAW-DPIPAID", 8, DataColumnContentType.Decimal, 292, 25),
                new FileColumnDefinition(FieldNames.AttorneyFeesPaidAsOfLastPaymentDate, "LAW-FEESPAID", 9, DataColumnContentType.DecimalWithLeadingSign, 300, 26),
                new FileColumnDefinition(FieldNames.LastPaymentDate, "LAW-LAST-PMT", 6, DataColumnContentType.Date_MMDDYY_OrZeroes, 309, 27),
                new FileColumnDefinition(FieldNames.DocumentType, "LAW-DOCTYPE", 2, DataColumnContentType.Int, 315, 28),
                new FileColumnDefinition(FieldNames.PartialPayFlag, "LAW-ESCROW-FLAG", 1, DataColumnContentType.Char, 317, 29, true),
                new FileColumnDefinition(FieldNames.PaidFlag, "LAW-PAIDFLAG", 1, DataColumnContentType.String, 318, 30, true),
                new FileColumnDefinition(FieldNames.DateJudgmentWasPlaced, "LAW-JUDGEDATE", 6, DataColumnContentType.Date_MMDDYY_OrZeroes, 319, 31),
                new FileColumnDefinition(FieldNames.PAndIDueAsOfJudgmentDate, "LAW-JUDGEPI", 10, DataColumnContentType.Decimal, 325, 32),

            };
            var dict = columnDefinitions.ToDictionary(x => x.Key);
            DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
            DataColumnTools.AddEndOfLine(columnDefinitions, dict);
            _fields = dict;
        }
		
        private static readonly Dictionary<string, FileColumnDefinition> _fields;

        public static bool IsEndOfLineIndex(int index)
        {
            return index == GetField(FieldNames.EndOfLine).ZeroBasedStartingColumn;
        }

        public static FileColumnDefinition GetField(string key)
        {
            return _fields[key];
        }

        [CanBeNull]
        public static FileColumnDefinition TryGetField(string key)
        {
            if (!_fields.TryGetValue(key, out var f))
            {
                return null;
            }
            return f;
        }

        public static Notification VerifyColumns(DataloadFileLine line)
        {
            if (!IsEndOfLineIndex(line.Length))
            {
                var notification = Notification.ErrorFor("Line " + line.LineNumber + " has " + line.Length + " characters but should have " + GetField(FieldNames.EndOfLine).ZeroBasedStartingColumn + " characters: " + line.OriginalString);
                foreach (var field in _fields.Values.OrderBy(x => x.ZeroBasedFieldNumber))
                {
                    var value = line.GetValue(field, true, false);
                    notification.Add(Notification.InfoFor("field "+field.TheirFieldName+" contains ("+value+")"));
                }
                return notification;
            }
            return line.VerifyColumns(_fields.Values);
        }
    }
}