import { sendLastAction } from './sendLastAction';

export enum BankruptcyCaseAPI {
    Get = '/BankruptcyCaseReact/Get/', // append id
    Create = '/BankruptcyCaseReact/Create',
    Update = '/BankruptcyCaseReact/Update',
    Delete = '/BankruptcyCaseReact/Delete/', // append id
    GenerateDocument = '/BankruptcyDocumentGenerationReact/Generate',
    GenerateDocumentSetup = '/BankruptcyDocumentGenerationReact/GetSetup',
    GetClaimantTractsList = '/BankruptcyDocumentGenerationReact/ListClaimantTracts',
    SendLastAction = '/BankruptcyCaseReact/SendLastAction/', // append id
    PacerSummaryToCase = '/BankruptcyCaseReact/PopulateBankruptcyCaseModel',
    ShowTaxes = '/BankruptcyCaseReact/ShowTaxes/', // append id
    UpdateTaxes = '/BankruptcyCaseReact/UpdateTaxes'
}
