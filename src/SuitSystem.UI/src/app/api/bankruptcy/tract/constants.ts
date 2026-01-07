export enum BankruptcyTractAPI {
    List = '/BankruptcyTractsReact/List/', // append bankruptcy case id
    Get = '/BankruptcyTractsReact/Get/', // append tract id
    Create = '/BankruptcyTractsReact/Create',
    CreateFromPropertyAccounts = '/BankruptcyTractsReact/CreateTracts',
    Update = '/BankruptcyTractsReact/Update',
    Delete = '/BankruptcyTractsReact/Delete', 
    Deactivate = '/BankruptcyTractsReact/Deactivate/', 
    Reactivate = '/BankruptcyTractsReact/Reactivate/', 
    Split = '/BankruptcyTractsReact/Split/', 
    Merge = '/BankruptcyTractsReact/Merge/', 
    Poplulate = '/BankruptcyTractsReact/PopulateTractModel',
    SetSortOrder = '/BankruptcyTractsReact/NormalizeDisplayOrderNumbers',
    SetIsActive = '/BankruptcyTractsReact/SetIsActive' ,
    Order = '/BankruptcyTractsReact/Order',
    GetBatchAccountsNotOnBankruptcy = '/BankruptcyTractsReact/GetBatchAccountsNotOnBankruptcy/', // append bankruptcy id
}