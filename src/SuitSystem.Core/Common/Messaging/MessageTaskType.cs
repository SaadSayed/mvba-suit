namespace SuitSystem.Core.Common.Messaging
{
    /// <summary>
    ///     warning: renaming or renumbering these can break code in Enterprise and/or Suit
    ///    and affects the ability to read historical messages
    /// </summary>
    public enum MessageTaskType
    {
        GenerateXpertdocDocument = 10,
        TransferDataFromEnterpriseToSuitSystem = 20,
        TransferDataFromSuitSystemToEnterprise = 30,
        TransferDataFromImpactToEFileTexas = 40,
        TransferDataFromEFileTexasToImpact = 41, // used by endpoint
        ImportData = 50,
        UpdateData = 60,
        OtherProcess = 70,
        MediatR = 80
    }
}