import { KeyboardKey } from "../../../app/utilities/keyPress/keyboardKey";

export interface AddressProps {
    name?: string;
    id?: string;
    isFetching: boolean;
    onBlur?: () => void;
    tabIndex?: number;
    onKeyPress: (name: string) => void;
    keyboardKey: KeyboardKey;
}

export interface AddressComponentProps<T> {
    addressViewLabel?: string;
    formEscapeField?: T
    name?: string;
    isMailAddress?: boolean;
    isPropertyAddress?: boolean;
    isPhysicalAddress?: boolean;
    CareOfName?: string;
    StreetName?: string;
    SecondaryAddressName?: string;
    CityName?: string;
    StateName?: string;
    ZipCodeName?: string;
    ZipPlusName?: string;
    CountyName?: string;
    addCounty?: boolean;
    hasSecondaryAddressLine?: boolean;
}

// eslint-disable-next-line @typescript-eslint/no-empty-interface
export interface PhysicalAddressFormProps<T> extends AddressComponentProps<T> {}

export interface IAddressFormNames {
    CareOf: string;
    Street: string;
    City: string;
    State: string;
    ZipCode: string;
    ZipPlus: string;
}

export interface IAddressFormData {
    CareOf: string;
    Street: string;
    City: string;
    State: string;
    ZipCode: string;
    ZipPlus: string;
}

export interface IPysicalAddressFormNames {
    PhysicalCareOf: string;
    PhysicalStreet: string;
    PhysicalCity: string;
    PhysicalState: string;
    PhysicalZipCode: string;
    PhysicalZipPlus: string;
}

export interface IPhysicalAddressWithCountyFormNames extends IPysicalAddressFormNames {
    PhysicalCounty: string;
}

export interface IPysicalAddressFormData {
    PHysicalCareOf: string;
    PhysicalStreet: string;
    PhysicalCity: string;
    PhysicalState: string | null;
    PhysicalZipCode: string;
    PhysicalZipPlus: string;
}

export interface IPhysicalAddressWithCountyFormData extends IPysicalAddressFormData {
    PhysicalCounty: string; // Why string here and not IListOption?
}

export const ADDRESS_FORM_NAMES: IAddressFormNames = {
    CareOf: "CareOf",
    Street: "Street",
    City: "City",
    State: "State",
    ZipCode: "ZipCode",
    ZipPlus: "ZipPlus"
}

export const PHYSICAL_ADDRESS_FORM_NAMES: IPysicalAddressFormNames = {
    PhysicalCareOf: "PhysicalCareOf",
    PhysicalStreet: "PhysicalStreet",
    PhysicalCity: "PhysicalCity",
    PhysicalState: "PhysicalState",
    PhysicalZipCode: "PhysicalZipCode",
    PhysicalZipPlus: "PhysicalZipPlus"
}

export const PHYSICAL_ADDRESS_WITH_COUNTY_FORM_NAMES: IPhysicalAddressWithCountyFormNames = {
    ...PHYSICAL_ADDRESS_FORM_NAMES,
    PhysicalCounty: "PhysicalCounty"
}