import { IListOption } from "../../../app/interfaces/IListOption";

export const PROPERTY_TYPE_FORM_NAMES = {
    PropertyType: "PropertyType",
}

export interface IPropertyTypeFormData {
    PropertyType: IListOption | null;
}