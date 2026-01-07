import { IListOption } from "../../../app/interfaces/IListOption";
import { AddressComponentProps } from "../Address/interface";

// Component Props interface 
export interface InternationalAddressComponentProps<T> extends AddressComponentProps<T> {
    CountryId?: string;
    CountryName?: string;
    PostalCodeName?: string;
}

export interface IInternationalSubFormProps<T> extends InternationalAddressComponentProps<T> {
    countryCode?: string;
    handleReset: () => void;
}

// Form Names Interface 
export interface IInternationalAddressFormNames {
    CareOf: string;
    Street: string;
    City: string;
    State: string;
    PostalCode: string;
    ZipCode: string;
    ZipPlus: string;
    Country: string;
}

// Form Data object interface 
export interface IInternationalAddressFormData {
    CareOf: string;
    Street: string;
    City: string;
    State: IListOption | null;
    PostalCode: string;
    ZipCode: string;
    ZipPlus: string;
    Country: IListOption | null;
}