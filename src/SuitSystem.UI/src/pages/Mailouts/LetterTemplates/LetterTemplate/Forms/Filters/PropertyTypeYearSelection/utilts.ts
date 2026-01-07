import { LetterTemplateModel } from "../../../../../../../TypeScript/LetterTemplateModel";
import { IPropertyTypeYearSelection } from "./interfaces";

export function APIToPropertyTypeYearSelection(api: LetterTemplateModel): IPropertyTypeYearSelection {
    return {
        realTaxBefore: api.RealTaxBefore ?? '',
        realTaxAfter: api.RealTaxAfter ?? '',
        personalTaxBefore: api.PersonalTaxBefore ?? '',
        personalTaxAfter: api.PersonalTaxAfter ?? '',
        oilTaxBefore: api.OilTaxBefore ?? '',
        oilTaxAfter: api.OilTaxAfter ?? '',
        mobileHomeTaxBefore: api.MobileHomeTaxBefore ?? '',
        mobileHomeTaxAfter: api.MobileHomeTaxAfter ?? '',
        otherTaxBefore: api.OtherTaxBefore ?? '',
        otherTaxAfter: api.OtherTaxAfter ?? '',
        unknownTaxBefore: api.UnknownTaxBefore ?? '',
        unknownTaxAfter: api.UnknownTaxAfter ?? '',
    }
}