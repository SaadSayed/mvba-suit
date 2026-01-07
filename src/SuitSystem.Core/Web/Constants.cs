namespace SuitSystem.Core.Web
{
    public static class Constants
    {
        public const decimal EstimatedTaxPercentage = 1.05m;

        public static class Dataload
        {
            public static readonly string EmptyCodeMarker = "(Empty)";
        }

        public static class Messages
        {
            public const string DocumentsBeingGeneratedFormat = @"Document(s) will be created in Files\LegalDocuments\{0} momentarily.";
            public const string RavenDbTimeout = "We are currently loading new data. Please try again in a few moments.";
        }
    }
}