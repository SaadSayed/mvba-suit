namespace SuitSystem.Core.Web
{
    public static class PlaintiffsAddedToLockedCaseWarningMessage
    {
        public static Alert Create(string text, int newPlaintiffCount)
        {
            if (newPlaintiffCount == 0)
            {
                return Alert.Success(text);
            }

            var wasWere = newPlaintiffCount > 1 ? "s were" : " was";
            var plaintiffsAddedText = " Also note that " + newPlaintiffCount + " Plaintiff" + wasWere + " just added to the case and it has already been filed so it should be amended.";
            return Alert.Success(text + plaintiffsAddedText);
        }
    }
}