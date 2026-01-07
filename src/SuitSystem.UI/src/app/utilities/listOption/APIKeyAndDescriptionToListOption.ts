import { KeyAndDescriptionReactModel } from "../../../TypeScript/KeyAndDescriptionReactModel";
import { IListOption, IListOptionWithId } from "../../interfaces/IListOption";


export function APIKeyAndDescriptionToListOption(keyAndDescription?: KeyAndDescriptionReactModel | null): IListOption {
    return {
        value: keyAndDescription?.Key ?? '',
        label: keyAndDescription?.Description ?? ''
    }
}

export function APIKeyAndDescriptionToListOptionWithId(keyAndDescription?: KeyAndDescriptionReactModel | null): IListOptionWithId {
    return {
        id: keyAndDescription?.Key ?? '',
        value: keyAndDescription?.Key ?? '',
        label: keyAndDescription?.Description ?? ''
    }
}