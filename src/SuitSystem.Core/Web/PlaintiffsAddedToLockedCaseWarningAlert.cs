using JetBrains.Annotations;

namespace SuitSystem.Core.Web
{
    public class PlaintiffsAddedToLockedCaseWarningAlert : Alert
    {
        [System.Diagnostics.DebuggerStepThrough]
        public PlaintiffsAddedToLockedCaseWarningAlert([NotNull] Alert alert, int newPlaintiffCount)
            : base(alert.Type, CreateAlertText(alert.Text, newPlaintiffCount))
        {
        }

        private static string CreateAlertText(string text, int newPlaintiffCount)
        {
            if (newPlaintiffCount == 0)
            {
                return text;
            }

            var wasWere = newPlaintiffCount > 1 ? "s were" : " was";
            var plaintiffsAddedText = " Also note that " + newPlaintiffCount + " Plaintiff" + wasWere + " just added to the case and it has already been filed so it should be amended.";
            return text + plaintiffsAddedText;
        }
    }
}