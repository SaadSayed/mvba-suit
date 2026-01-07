import { IBankruptcyCourt } from "../../../../../pages/reference/BankruptcyCourt/interfaces";
import { BankruptcyCourtListItemModel } from "../../../../../TypeScript/BankruptcyCourtListItemModel";
import { BankruptcyCourtModel } from "../../../../../TypeScript/BankruptcyCourtModel";
import { STATE_LIST } from "../../../../constants/STATE_LIST";
import { IListOption } from "../../../../interfaces/IListOption";
import { APIKeyAndDescriptionToListOption } from "../../../../utilities/listOption/APIKeyAndDescriptionToListOption";
import { matchStringToListOption } from "../../../../utilities/listOption/matchStringToListOption";


export function APIToBankruptcyCourt(api: BankruptcyCourtModel): IBankruptcyCourt {
    return {
        id: api.Id,
        state: APIKeyAndDescriptionToListOption(api.State),
        city: api.City,
        district: api.District ?? '',
        division: api.Division ?? '',
    }
}

export function APIListToBankruptcyCourt(api: BankruptcyCourtListItemModel): IBankruptcyCourt {
    return {
        id: api.Id,
        state: matchStringToListOption(api.State, STATE_LIST) as IListOption,
        city: api.City,
        district: api.District ?? '',
        division: api.Division ?? '',
    }
}