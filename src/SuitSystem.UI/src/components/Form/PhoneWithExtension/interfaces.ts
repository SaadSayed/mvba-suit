import { IRHFConfigProps } from "../interfaces";

export interface IPhoneProps<T> extends IRHFConfigProps {
    name?: T;
    label?: string;
    required?: boolean;
    extensionName?: T;
    extensionLabel?: string;
}

export interface IPhoneWithExtensionFormNames {
    PhoneNumber: string;
    PhoneExtension: string;
}
export interface IFaxWithExtensionFormNames {
    FaxNumber: string;
    FaxExtension: string;
}

export interface IPhoneWithExtensionFormData extends IPhoneWithExtensionFormNames {}
export interface IFaxWithExtensionFormData extends IFaxWithExtensionFormNames {}
