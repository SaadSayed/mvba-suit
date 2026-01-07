using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class AngularPhoneModel
    {
        [TsNull, CanBeNull]
        public string Extension { get; set; }
        public string Number { get; set; }
        public string FormattedNumber { get; set; }
    }

    [ExportTsInterface]
    public class ReactPhoneModel
    {
        public ReactPhoneModel()
        {
            Number = "";
            Extension = "";
        }

        public ReactPhoneModel([NotNull] string number, [NotNull] string extension)
        {
            Number = number;
            Extension = extension;
        }

        [TsNotNull, NotNull]
        public string Extension { get; set; }
        [TsNotNull, NotNull]
        public string Number { get; set; }

        public override string ToString()
        {
            var result = Number;
            if (!string.IsNullOrEmpty(Extension))
            {
                result += " " + Extension;
            }

            return result;
        }
    }

    [ExportTsInterface]
    public class RequestPhoneModel
    {
        [TsNull, CanBeNull]
        public string Extension { get; set; }
        [TsNull, CanBeNull]
        public string Number { get; set; }
    }
}