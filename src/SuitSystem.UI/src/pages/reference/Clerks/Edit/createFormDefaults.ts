
import { IClerk } from "../../../../app/interfaces/IClerk";
import { formatDate } from "../../../../app/utilities/date/formatDate";
import { IClerkFormData } from "./interfaces";

export function createFormDefaults(clerk: IClerk): IClerkFormData  {
        const date = clerk?.dateLastUpdated
            ? formatDate(clerk.dateLastUpdated)
            : '';
    return {
        ClerkCounty: clerk?.county?.value ?? '', 
        ClerkType: clerk?.clerkType?.value ?? '', 
        CourtesyTitle: clerk?.courtesyTitle?.value ?? '',
        Name: clerk?.name ?? '',
        CareOf: clerk?.address?.careOf ?? '',
        Street: clerk?.address?.street ?? '',
        City: clerk?.address?.city ?? '',
        State: clerk?.address?.state?.value ?? '',
        ZipCode: clerk?.address?.zipCode ?? '',
        ZipPlus: clerk?.address?.zipPlus ?? '',
        PhoneNumber: clerk?.phone?.number ?? '',
        PhoneExtension: clerk?.phone?.extension ?? '',
        FaxNumber: clerk?.fax?.number ?? '',
        FaxExtension: clerk?.fax?.extension ?? '',
        LastUpdated: `${clerk?.lastUpdatedBy.label} on ${date}`
    }
}