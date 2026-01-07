
import { IAddressForm, IPhysicalAddressForm } from "../../../components/Form/interfaces";
import { IAddress } from "../../interfaces/IAddress";
import { formatAddressAsString } from "./formatAddressAsString";

export function transformFormAddressToIAddress(form: IAddressForm): IAddress {
    return {
        careOf: form.CareOf,
        street: form.Street,
        city: form.City,
        state: form.State ??  undefined,
        zipCode: form.ZipCode ?? '',
        zipPlus: form.ZipPlus ?? '',
        postalCode: form.PostalCode ?? '',
        country: form.Country ?? undefined,
        county: form.County ?? '',
        singleLineAddress: formatAddressAsString({
            street: form.Street,
            city: form.City,
            state: form.State ?? undefined,
            zipCode: form.ZipCode ?? form.PostalCode,
            zipPlus: form.ZipPlus,
        })
    }
}

export function transformPhysicalFormAddressToIAddress(form: IPhysicalAddressForm): IAddress {
    return {
        careOf: form.PhysicalCareOf,
        street: form.PhysicalStreet,
        city: form.PhysicalCity,
        state: form.PhysicalState ??  undefined,
        zipCode: form.PhysicalZipCode ?? '',
        zipPlus: form.PhysicalZipPlus ?? '',
        postalCode: form.PhysicalPostalCode ?? '',
        country: form.PhysicalCountry ?? undefined,
        county: form.PhysicalCounty ?? '',
        singleLineAddress: formatAddressAsString({
            street: form.PhysicalStreet,
            city: form.PhysicalCity,
            state: form.PhysicalState ?? undefined,
            zipCode: form.PhysicalZipCode ?? form.PhysicalPostalCode,
            zipPlus: form.PhysicalZipPlus,
        })
    }
}