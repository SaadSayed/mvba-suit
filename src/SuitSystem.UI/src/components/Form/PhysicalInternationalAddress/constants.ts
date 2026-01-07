import { IInternationalPhysicalAddressFormNames } from "./interfaces";

export const PHYSICAL_INTERNATIONAL_ADDRESS_FORM_NAMES: IInternationalPhysicalAddressFormNames = {
    PhysicalCountry: "PhysicalCountry",
    PhysicalCareOf: "PhysicalCareOf",
    PhysicalStreet: "PhysicalStreet",
    PhysicalCounty: "PhysicalCounty",
    PhysicalCity: "PhysicalCity",
    PhysicalState: "PhysicalState",
    PhysicalPostalCode: 'PhysicalPostalCode',
    // International Forms Might be US forms. Inlcude US zip code and zip plus
    PhysicalZipCode: "PhysicalZipCode",
    PhysicalZipPlus: "PhysicalZipPlus",
}