import { IListOption } from "../../../../app/interfaces/IListOption";

export enum IncludeTypes {
    Petition = 'Petition',
    Judgment = 'Judgment',
    Letters = 'Letters',
}

export const INCLUDES_LIST: IListOption[] = [
    { label: 'Petition', value: IncludeTypes.Petition },
    { label: 'Judgment', value: IncludeTypes.Judgment },
    { label: 'Letters', value: IncludeTypes.Letters },
]
