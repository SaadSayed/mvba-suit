export enum BankruptcyParticipantAPI {
    List = '/BankruptcyParticipantsReact/List/', // append id
    Get = '/BankruptcyParticipantsReact/Get/', // append id
    Create = '/BankruptcyParticipantsReact/Create',
    Update = '/BankruptcyParticipantsReact/Update',

    // Create specific participant types
    CreateUSTrustee = '/BankruptcyUSTrusteesReact/Create',
    CreateTrustee = '/BankruptcyTrusteesReact/Create',
    CreateDebtor = '/BankruptcyDebtorsReact/Create',
    CreateClaimsAgent = '/BankruptcyClaimsAgentsReact/Create',
    CreateCustom = '/BankruptcyCustomParticipantsReact/Create',

    // Update specific participant types
    UpdateUSTrustee = '/BankruptcyUSTrusteesReact/Update',
    UpdateTrustee = '/BankruptcyTrusteesReact/Update',
    UpdateDebtor = '/BankruptcyDebtorsReact/Update',
    UpdateClaimsAgent = '/BankruptcyClaimsAgentsReact/Update',
    UpdateCustom = '/BankruptcyCustomParticipantsReact/Update',

    // Delete specific participant types
    DeleteUSTrustee = '/BankruptcyUSTrusteesReact/Delete',
    DeleteTrustee = '/BankruptcyTrusteesReact/Delete',
    DeleteDebtor = '/BankruptcyDebtorsReact/Delete',
    DeleteClaimsAgent = '/BankruptcyClaimsAgentsReact/Delete',
    DeleteCustom = '/BankruptcyCustomParticipantsReact/Delete',

    Delete = '/BankruptcyParticipantsReact/Delete/' // append id
}
