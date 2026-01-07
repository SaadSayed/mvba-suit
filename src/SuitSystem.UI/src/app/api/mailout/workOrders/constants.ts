export enum WorkOrderAPI {
    Get = `/WorkOrders/Get`, // append id
    Update = `/WorkOrders/Update`,
    Create = `/WorkOrders/Create`,
    Delete = `/WorkOrders/Delete`, // append id
    Search = `/WorkOrders/Search`,
    Setup = `/WorkOrders/Setup`,

    GetFile = 'WorkOrderFilesReact/Get', // POST
    ListFiles = `/WorkOrderFilesReact/List`,  // append id
    UploadFile = `/WorkOrderFilesReact/UploadFile`,
    UpdateFile = `/WorkOrderFilesReact/Update`,
    DeleteFiles = `/WorkOrderFilesReact/Delete`, // POST

    GenerateMassmail = '/massMail/Generate',

    // NOTE: This only returns a single event
    GetEvent = '/WorkOrderEvents/Get', // append id
    DeleteEvent = '/WorkOrderEvents/Delete', // append id
    GenerateWorkOrderEvent = '/WorkOrderEvents/Generate',
    GetTaxYearFilterTypes = 'Lists/GetTaxYearFilterTypes'
}