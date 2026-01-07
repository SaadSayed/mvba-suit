
// https://github.com/mvbalaw/mvba-suit/issues/584
export enum BankruptcyPropertyAccountAPI {
    List = "BankruptcyPropertyAccountsReact/List/", // append bankruptcy case id
    Get = "BankruptcyPropertyAccountsReact/Get/", // append id
    Create = "BankruptcyPropertyAccountsReact/Create",
    Update = "BankruptcyPropertyAccountsReact/Update",
    Delete = "BankruptcyPropertyAccountsReact/Delete", // append id
    Deactivate = "BankruptcyPropertyAccountsReact/Deactivate/", // append id
    Reactivate = "BankruptcyPropertyAccountsReact/Reactivate/", // append id
    PopulatePropertyAccount = "BankruptcyPropertyAccountsReact/PopulatePropertyAccount", 
    CalculateTaxes = "BankruptcyPropertyAccountsReact/CalculateTaxes",
    CalculateTotalDue = "BankruptcyPropertyAccountsReact/CalculateTotalDue",
    DeleteTaxRecord = "BankruptcyPropertyAccountsReact/DeleteTaxRecord/",
    DeleteAllTaxRecords = "BankruptcyPropertyAccountsReact/DeleteAllTaxRecords/",
    DeleteTaxRecordsForTaxYear = "BankruptcyPropertyAccountsReact/DeleteTaxRecordsForTaxYear/",
    CreateEstimatedTaxRecords = "BankruptcyPropertyAccountsReact/CreateEstimatedTaxRecords",    
    CreateTaxRecords= "BankruptcyPropertyAccountsReact/CreateTaxRecords",
    UpdateTaxRecords= "BankruptcyPropertyAccountsReact/UpdateTaxRecords",
    SetIsActive = "BankruptcyPropertyAccountsReact/SetIsActive", 
    CreateFromPropertyAccounts= "BankruptcyPropertyAccountsReact/CreateMultiple"
}