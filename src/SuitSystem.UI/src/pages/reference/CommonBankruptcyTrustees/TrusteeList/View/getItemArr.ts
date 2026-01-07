import { formatAddressAsString } from "../../../../../app/utilities/address/formatAddressAsString";
import { ICommonBankruptcyTrustee } from "../../interfaces";

export function getItemArr(trustee: ICommonBankruptcyTrustee): string[] {
    return [
        trustee.name,
        formatAddressAsString(trustee.address) ?? '',
        trustee.email ?? '',
        trustee.phone.formattedNumber ?? '',
        trustee.fax.formattedNumber ? `Fax ${trustee.fax.formattedNumber}` : '',
    ];
}