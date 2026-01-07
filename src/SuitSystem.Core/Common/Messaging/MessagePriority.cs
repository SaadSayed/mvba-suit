namespace SuitSystem.Core.Common.Messaging
{
    /// <summary>
    ///     warning: renaming or renumbering these can break code in Enterprise and/or Suit
    ///    and affects the ability to read historical messages
    /// </summary>
    public enum MessagePriority
    {
        Empty = 0,

        GenerateDocumentThatGoesBackToUserForDownload = 50,

        GetEFileTexasCaseAsync = 100,

        UpdateCaseEventRecordAsync = 410,
        UpdateBankruptcyLastActionAsync = 412,
        UpdateSuitLastActionAsync = 415,
        SuitStatisticRecord = 430,
        SuitCoPlaintiffStatisticRecord = 440,

        GenerateDocumentInBackground = 500,
        GenerateMassMailReportAsync = 510,
        GenerateMassMailSampleAsync = 511,

        SubmitEFileTexasCaseFilingAsync = 600,
        EFileTexasHandleCaseFilingResponse = 610, // used by endpoint
        AddAttorneyToFirmServiceContactListAsync = 620,
        LinkSigningAttorneyToOurClientsInEFileTexasAsync = 640,
        UpdateEFilingStatusAsync = 650,
        UpdateServiceContactInfoAsync = 660,

        UpdateRavenDbTaxesAsync = 800,
        RecalculateTaxesForJurisdictionOrSubjurisdictionAsync = 801,
        GenerateSummaryReportAsync = 900,

        DeleteFileAsync = 1010,
        CopyFileAsync = 1020,

        SaveStatistic = 1150,

        UpdateBankruptcyPropertyAccountEnterprisePropertyAccountId = 1200,

        AddDefendantCitationAsync = 1350,
        ProcessAccountsFromFileAsync = 1550,
        UpdateCauseListCaseAsync = 1600,
        UpdateJudgmentEventRecordAsync = 1700,

        AddCommentToMultipleAccountsAsync = 1800,
        DeleteHoldFromOneOffPropertyAccountAsync = 1850,
        DeleteHoldFromEnterprisePropertyAccountAsync = 1900,
        AddHoldToOneOffPropertyAccountAsync = 1950,
        AddHoldToEnterprisePropertyAccountAsync = 2000,

        StartDataloadLoadAsync = 1200,
        PutDataloadOnlineAsync = 2100,
        PopulateDataloadSummaryAsync = 2110,
        PopulateRavenDbBTotalsReportAsync = 2120,

        SendEmailAsync = 2500,

        /// <summary>
        /// less than 10 seconds
        /// </summary>
        MediatRFast = 3000,
        /// <summary>
        /// 10 seconds to 1 minute
        /// </summary>
        MediatRRegular = 3100,
        /// <summary>
        /// more than 1 minute
        /// </summary>
        MediatRSlow = 3200,

        DeleteAccountsFromOldDataLoadsInJurisdiction = 5010,

        VerifyThatEndpointServerShareIsReachableAsync = 9800,

        Lowest = 10000
    }
}