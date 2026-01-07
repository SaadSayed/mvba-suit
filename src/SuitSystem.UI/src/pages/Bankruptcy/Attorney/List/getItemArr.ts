import { IBankruptcyAttorney } from "../interfaces";

export function getItemArr(att: IBankruptcyAttorney) {
    return [
        att.name,
        att.firmName,
        att.address.singleLineAddress,
        att.phone.formattedNumber,
        att.fax.formattedNumber,
        att.email,
    ];
}