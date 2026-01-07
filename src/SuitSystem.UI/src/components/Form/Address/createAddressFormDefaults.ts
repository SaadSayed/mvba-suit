import { IAddress } from "../../../app/interfaces/IAddress";
import { IAddressFormData } from "./interface";

export function createAddressFormDefaults(address: IAddress | undefined): IAddressFormData {
        return {
            CareOf: address?.careOf ?? '',
            Street: address?.street ?? '',
            City: address?.city ?? '',
            State: address?.state?.value ?? '',
            ZipCode: address?.zipCode ?? '',
            ZipPlus: address?.zipPlus ?? '',
        };


}