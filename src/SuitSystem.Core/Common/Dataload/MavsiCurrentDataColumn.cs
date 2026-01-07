using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
    public static class MavsiCurrentDataColumn
    {
        public static class FieldNames
        {
            public static readonly string RoleCode = "PropertyType";
            public static readonly string DistributionCode = "DistributionCode";
            public static readonly string AccountNumber = "AccountNumber";
            public static readonly string TotalOriginalTaxDue = "TotalOriginalTaxDue";
            public static readonly string Receipt = "Receipt";
            public static readonly string DpiPaid = "DpiPaid";
            public static readonly string DpiPaidSign = "DpiPaid+"; // always "+" ?
            public static readonly string HpDate = "HpDate";
            public static readonly string FpDate = "FpDate";
            public static readonly string DocType = "DocType";
            public static readonly string DocNumber = "DocNumber";
            public static readonly string PaidFlag = "PaidFlag";
            public static readonly string OwnerName = "OwnerName";
            public static readonly string AddressLine1 = "AddressLine1";
            public static readonly string AddressLine2 = "AddressLine2";
            public static readonly string City = "City";
            public static readonly string State = "State";
            public static readonly string Zip = "Zip";
            public static readonly string ZipPlus = "ZipPlus";
            public static readonly string Addition = "Addition";
            public static readonly string Block = "Block";
            public static readonly string Lot = "Lot";
            public static readonly string LegalDescriptionLine1 = "LegalDescriptionLine1";
            public static readonly string LegalDescriptionLine2 = "LegalDescriptionLine2";
            public static readonly string LegalDescriptionLine3 = "LegalDescriptionLine3";
            public static readonly string LegalDescriptionLine4 = "LegalDescriptionLine4";
            public static readonly string Number = "Number";
            public static readonly string Gov1 = "Gov1";
            public static readonly string CurVal1 = "CurVal1";
            public static readonly string Gov2 = "Gov2";
            public static readonly string CurVal2 = "CurVal2";
            public static readonly string Gov3 = "Gov3";
            public static readonly string CurVal3 = "CurVal3";
            public static readonly string Gov4 = "Gov4";
            public static readonly string CurVal4 = "CurVal4";
            public static readonly string SubjurisdictionCode = "SubjurisdictionCode";
            public static readonly string Excde1 = "Excde1";
            public static readonly string ExVal1 = "ExVal1";
            public static readonly string Excde2 = "Excde2";
            public static readonly string Exval2 = "Exval2";
            public static readonly string Excde3 = "Excde3";
            public static readonly string Exval3 = "Exval3";
            public static readonly string NetTax = "NetTax";
            public static readonly string RP = "RP";
            public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
        }

        static MavsiCurrentDataColumn()
        {
            var columnDefinitions = new[]
            {
                new FileColumnDefinition(FieldNames.RoleCode, "RCODE", 1, DataColumnContentType.Int, 1, 0),
                new FileColumnDefinition(FieldNames.DistributionCode, "DCODE", 2, DataColumnContentType.Int, 2, 1),
                new FileColumnDefinition(FieldNames.AccountNumber, "ACCTNO", 18, DataColumnContentType.String, 4, 2),
                new FileColumnDefinition(FieldNames.TotalOriginalTaxDue, "TAXDUE", 10, DataColumnContentType.Decimal, 22, 3),
                new FileColumnDefinition(FieldNames.Receipt, "RECEIPT", 8, DataColumnContentType.Int, 32, 4),
                new FileColumnDefinition(FieldNames.DpiPaid, "DPIPAID", 7, DataColumnContentType.Decimal, 40, 5),
                new FileColumnDefinition(FieldNames.DpiPaidSign, "DPIPAID-sign", 1, DataColumnContentType.Char, 47, 6),
                new FileColumnDefinition(FieldNames.HpDate, "HPDATE", 6, DataColumnContentType.Date_MMDDYY_OrZeroes, 48, 7),
                new FileColumnDefinition(FieldNames.FpDate, "FPDATE", 6, DataColumnContentType.Date_YYMMDD_OrZeroes, 54, 8),
                new FileColumnDefinition(FieldNames.DocType, "DOCTYPE", 2, DataColumnContentType.Int, 60, 9),
                new FileColumnDefinition(FieldNames.DocNumber, "DOCNO", 6, DataColumnContentType.Int, 62, 10),
                new FileColumnDefinition(FieldNames.PaidFlag, "PAIDFLAG", 1, DataColumnContentType.String, 68, 11),
                new FileColumnDefinition(FieldNames.OwnerName, "NAME", 25, DataColumnContentType.String, 69, 12),
                new FileColumnDefinition(FieldNames.AddressLine1, "ADDR1", 20, DataColumnContentType.String, 94, 13),
                new FileColumnDefinition(FieldNames.AddressLine2, "ADDR2", 20, DataColumnContentType.String, 114, 14),
                new FileColumnDefinition(FieldNames.City, "CITY", 18, DataColumnContentType.String, 134, 15),
                new FileColumnDefinition(FieldNames.State, "STATE", 2, DataColumnContentType.String, 152, 16),
                new FileColumnDefinition(FieldNames.Zip, "ZIP", 5, DataColumnContentType.String, 154, 17),
                new FileColumnDefinition(FieldNames.ZipPlus, "ZIP4", 4, DataColumnContentType.String, 159, 18),
                new FileColumnDefinition(FieldNames.Addition, "ADDTN", 10, DataColumnContentType.String, 163, 19),
                new FileColumnDefinition(FieldNames.Block, "BLOCK", 5, DataColumnContentType.String, 173, 20),
                new FileColumnDefinition(FieldNames.Lot, "LOT", 5, DataColumnContentType.String, 178, 21),
                new FileColumnDefinition(FieldNames.LegalDescriptionLine1, "LINE1", 20, DataColumnContentType.String, 183, 22),
                new FileColumnDefinition(FieldNames.LegalDescriptionLine2, "LINE2", 20, DataColumnContentType.String, 203, 23),
                new FileColumnDefinition(FieldNames.LegalDescriptionLine3, "LINE3", 20, DataColumnContentType.String, 223, 24),
                new FileColumnDefinition(FieldNames.LegalDescriptionLine4, "LINE4", 20, DataColumnContentType.String, 243, 25),
                new FileColumnDefinition(FieldNames.Number, "NUMBER", 9, DataColumnContentType.Decimal, 263, 26),
                new FileColumnDefinition(FieldNames.Gov1, "GOV1", 2, DataColumnContentType.String, 272, 27),
                new FileColumnDefinition(FieldNames.CurVal1, "CURVAL1", 9, DataColumnContentType.Int, 274, 28),
                new FileColumnDefinition(FieldNames.Gov2, "GOV2", 2, DataColumnContentType.String, 283, 29),
                new FileColumnDefinition(FieldNames.CurVal2, "CURVAL2", 9, DataColumnContentType.Int, 285, 30),
                new FileColumnDefinition(FieldNames.Gov3, "GOV3", 2, DataColumnContentType.String, 294, 31),
                new FileColumnDefinition(FieldNames.CurVal3, "CURVAL3", 9, DataColumnContentType.Int, 296, 32),
                new FileColumnDefinition(FieldNames.Gov4, "GOV4", 2, DataColumnContentType.String, 305, 33),
                new FileColumnDefinition(FieldNames.CurVal4, "CURVAL4", 9, DataColumnContentType.Int, 307, 34),
                new FileColumnDefinition(FieldNames.SubjurisdictionCode, "JURCD", 2, DataColumnContentType.String, 316, 35),
                new FileColumnDefinition(FieldNames.Excde1, "EXCDE1", 2, DataColumnContentType.Int, 318, 36),
                new FileColumnDefinition(FieldNames.ExVal1, "EXVAL1", 9, DataColumnContentType.Int, 320, 37),
                new FileColumnDefinition(FieldNames.Excde2, "EXCDE2", 2, DataColumnContentType.Int, 329, 38),
                new FileColumnDefinition(FieldNames.Exval2, "EXVAL2", 9, DataColumnContentType.Int, 331, 39),
                new FileColumnDefinition(FieldNames.Excde3, "EXCDE3", 2, DataColumnContentType.Int, 340, 40),
                new FileColumnDefinition(FieldNames.Exval3, "EXVAL3", 9, DataColumnContentType.Int, 342, 41),
                new FileColumnDefinition(FieldNames.NetTax, "NETTAX", 8, DataColumnContentType.Decimal, 351, 42),
                new FileColumnDefinition(FieldNames.RP, "RP", 14, DataColumnContentType.Decimal, 359, 43),
            };
            var dict = columnDefinitions.ToDictionary(x => x.Key);
            DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
            DataColumnTools.AddEndOfLine(columnDefinitions, dict);
            _fields = dict;
        }
		
        private static readonly Dictionary<string, FileColumnDefinition> _fields;

        public static bool IsEndOfLineIndex(int index)
        {
            var endOfLine = GetField(FieldNames.EndOfLine);
            if (endOfLine is null)
            {
                return false;
            }
            return index == endOfLine.ZeroBasedStartingColumn;
        }

        [CanBeNull]
        public static FileColumnDefinition GetField(string key)
        {
            if (_fields.TryGetValue(key, out var field))
            {
                return field;
            }
            return null;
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
                var endOfLineStartingColumn = GetField(FieldNames.EndOfLine)?.ZeroBasedStartingColumn ?? 0;
                var notification = Notification.ErrorFor("Line " + line.LineNumber + " has " + line.Length + " characters but should have " + endOfLineStartingColumn + " characters: " + line.OriginalString);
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