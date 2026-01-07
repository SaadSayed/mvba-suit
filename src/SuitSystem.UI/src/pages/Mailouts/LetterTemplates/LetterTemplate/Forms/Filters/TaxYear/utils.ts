import { LetterTemplateModel } from "../../../../../../../TypeScript/LetterTemplateModel";
import { APIKeyAndDescriptionToListOption } from "../../../../../../../app/utilities/listOption/APIKeyAndDescriptionToListOption";
import { ITaxYearSelection } from "./interface";


export function APIToTaxYearSelection(api: LetterTemplateModel): ITaxYearSelection {
    return {
        taxYearFilterType: APIKeyAndDescriptionToListOption(api.TaxYearFilterType),
        taxYearBegin: api.TaxYearBegin ?? '',
        taxYearEnd: api.TaxYearEnd ?? '',
        specificYearSelection: api.SpecificYearSelection ?? '',
        currentYearRequirement:  APIKeyAndDescriptionToListOption(api.CurrentYearRequirement),
        priorYearRequirement: APIKeyAndDescriptionToListOption(api.PriorYearRequirement),
        cannotHaveTaxesBefore: api.CannotHaveTaxesBefore ?? '',
        cannotHaveTaxesAfter: api.CannotHaveTaxesAfter ?? '',
        mostRecentTaxesAfter: api.MostRecentTaxesAfter ?? '',
    }
}