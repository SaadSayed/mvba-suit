import { formatAddressAsString } from "../../../../../app/utilities/address/formatAddressAsString";
import { ICommonBankruptcyAttorney } from "../../interface";

export function getItemArr(attorney: ICommonBankruptcyAttorney): string[] {
    return [
        attorney.name,
        attorney.firmName,
        formatAddressAsString(attorney.address) ?? '',
        attorney.email ?? '',
        attorney.phone.formattedNumber ?? '',
        attorney.fax.formattedNumber ? `Fax ${attorney.fax.formattedNumber}` : '',
    ];
}