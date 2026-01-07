
export enum BankruptcyClaimantAPI {
    List = '/BankruptcyClaimantsReact/List/', // append banktruptcyCaseId
    Get = '/BankruptcyClaimantsReact/Get/', // append id
    Create = '/BankruptcyClaimantsReact/Create',
    CreateMultiple = '/BankruptcyClaimantsReact/CreateMultiple',
    Update = '/BankruptcyClaimantsReact/Update',
    Delete = '/BankruptcyClaimantsReact/Delete', 
    Deactivate = '/BankruptcyClaimantsReact/Deactivate/', // append id
    Reactivate = '/BankruptcyClaimantsReact/Reactivate/', // append id
    GetClaimantJurisdictionsForCounties = '/BankruptcyClaimantsReact/GetClaimantJurisdictionsForCounties',
    GetPotentialClaimantJurisdictionsForBankruptcy = '/BankruptcyClaimantsReact/GetPotentialClaimantJurisdictionsForBankruptcy/', // append bankruptcyCaseId
}