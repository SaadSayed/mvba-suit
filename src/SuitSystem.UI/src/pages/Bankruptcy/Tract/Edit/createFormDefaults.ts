import { IBankruptcyTract, IBankruptcyTractFormData } from "../interfaces";

export function createTactFormDefaults(tract: IBankruptcyTract | undefined): IBankruptcyTractFormData {
    return {
        AccountNumber: tract?.accountNumber ?? '',
        AssessedName: tract?.assessedName ?? '',
        PropertyDescription: tract?.propertyDescription ?? '',
        TractNumber: tract?.displayOrderNumber ?? '',
        PropertyType: tract?.propertyType?.value ?? 'real',
        CareOf: tract?.situsAddress?.careOf ?? '',
        Street: tract?.situsAddress?.street ?? '',
        City: tract?.situsAddress?.city ?? '',
        State: tract?.situsAddress?.state?.value ?? '',
        ZipCode: tract?.situsAddress?.zipCode ?? '',
        ZipPlus: tract?.situsAddress?.zipPlus ?? '',
    };
}