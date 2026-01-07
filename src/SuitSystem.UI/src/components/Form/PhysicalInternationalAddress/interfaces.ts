import { IListOption } from "../../../app/interfaces/IListOption";
import { InternationalAddressComponentProps } from "../InternationalAddress/interfaces";

export interface IInternationalPhysicalAddressFormNames {
    PhysicalCountry: string;
    PhysicalCareOf: string;
    PhysicalStreet: string;
    PhysicalCity: string;
    PhysicalState: string;
    PhysicalPostalCode: string;
    // International Forms Might be US forms. Inlcude US zip code and zip plus
    PhysicalZipCode: string;
    PhysicalZipPlus: string;
    PhysicalCounty: string;
}

export interface IInternationalPhysicalAddressComponentProps<T> extends InternationalAddressComponentProps<T> {
    hasPhysicalAddress?: boolean;
    addCounty?: boolean;
}

export interface IInternationalPhysicalAddressFormData {
    PhysicalCountry: IListOption | null;
    PhysicalCareOf: string;
    PhysicalStreet: string;
    PhysicalCity: string;
    PhysicalState: IListOption | null;
    PhysicalPostalCode: string;
    // International Forms Might be US forms. Inlcude US zip code and zip plus
    PhysicalZipCode: string;
    PhysicalZipPlus: string;
    PhysicalCounty: string;
}