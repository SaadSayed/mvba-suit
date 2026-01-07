import { IClerk } from "../../../app/interfaces/IClerk";
import { formatAddressAsString } from "../../../app/utilities/address/formatAddressAsString";

export function createClerkTitle(clerk: IClerk): string {
    const county = clerk.county?.label ?? null;
    const countyTitle = county ? `${county} County - ` : '';
    const clerkType = clerk.clerkType?.label;
    return `${countyTitle}${clerkType}`;
}

export function getClerkItemArr(clerk: IClerk): string[] {
    const fax = clerk.fax.formattedNumber ? `Fax ${clerk.fax.formattedNumber}` : '';
    const title = createClerkTitle(clerk);
    return  [
        title,
        clerk.name,
        formatAddressAsString(clerk.address) ?? '',
        clerk.phone.formattedNumber ?? '',
        fax,
    ];
}