import { ICommonBankruptcyAttorney } from "../../../../../pages/reference/CommonBankruptcyAttorneys/interface";
import { CommonBankruptcyAttorneyListItemModel } from "../../../../../TypeScript/CommonBankruptcyAttorneyListItemModel";
import { APIToAddress } from "../../../../utilities/address/conversionUtils";
import { APIToPhone } from "../../../../utilities/phone/conversionUtils";

export function APIToBankruptcyAttorney(api: CommonBankruptcyAttorneyListItemModel | null): ICommonBankruptcyAttorney {
    return {
        address: APIToAddress(api?.Address),
        email: api?.Email ?? '',
        fax: APIToPhone(api?.Fax),
        firmName: api?.FirmName ?? '',
        name: api?.Name ?? '',
        phone: APIToPhone(api?.Phone),
        id: api?.Id ?? '',
    };
}

