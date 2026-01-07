import { LetterTemplateModel } from "../../../../../../../TypeScript/LetterTemplateModel";
import { APIKeyAndDescriptionToListOption } from "../../../../../../../app/utilities/listOption/APIKeyAndDescriptionToListOption";
import { IAccountsAndTaxRecords } from "./interfaces";

export function APIToAccountsAndTaxRecords(api: LetterTemplateModel): IAccountsAndTaxRecords {
    return {
        halfPayType: APIKeyAndDescriptionToListOption(api.HalfPayType),
        halfPayInclude: APIKeyAndDescriptionToListOption(api.HalfPayInclude),
        quarterPayType: APIKeyAndDescriptionToListOption(api.QuarterPayType),
        quarterPayInclude: APIKeyAndDescriptionToListOption(api.QuarterPayInclude),
        nonDeliquentTaxRecords: api.NonDelinquentTaxRecords ? ["includeNonDeliquentTaxRecords"] : [],
        notSubjectToAttorneyFees: api.NotSubjectToAttorneyFees ? ["includeNotSubjectToAttorneyFees"] : [],
    }
}