
import { ICommonBankruptcyTrustee } from "../../../../../pages/reference/CommonBankruptcyTrustees/interfaces";
import { CommonBankruptcyTrusteeListItemModel } from "../../../../../TypeScript/CommonBankruptcyTrusteeListItemModel";
import { APIToAddress } from "../../../../utilities/address/conversionUtils";
import { APIToPhone } from "../../../../utilities/phone/conversionUtils";

export function APIToBankruptcyTrustee(api: CommonBankruptcyTrusteeListItemModel | null): ICommonBankruptcyTrustee {
    return {
        address: APIToAddress(api?.Address),
        email: api?.Email ?? '',
        fax: APIToPhone(api?.Fax),
        name: api?.Name ?? '',
        phone: APIToPhone(api?.Phone),
        id: api?.Id ?? '',
    };
}

