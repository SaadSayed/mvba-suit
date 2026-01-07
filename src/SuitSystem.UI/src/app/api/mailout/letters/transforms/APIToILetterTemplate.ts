import { Alert } from '../../../../../TypeScript/Alert';
import { LetterTemplateModel } from '../../../../../TypeScript/LetterTemplateModel';
import { MailoutLetterTemplateListItem } from '../../../../../TypeScript/MailoutLetterTemplateListItem';
import { IPropertyType } from '../../../../../pages/Mailouts/LetterTemplates/LetterTemplate/Forms/Filters/PropertyTypes/interface';
import { TaxYearType } from '../../../../../pages/Mailouts/LetterTemplates/LetterTemplate/Forms/Filters/TaxYear/interface';
import { ILetterTemplate } from '../../../../../pages/Mailouts/LetterTemplates/LetterTemplate/interfaces';
import { ILetterTemplateListItem } from '../../../../../pages/Mailouts/LetterTemplates/List/interfaces';
import { AlertType } from '../../../../interfaces/AlertType';
import { OptionIncludeExcludeOnly } from '../../../../interfaces/options';
import { APIKeyAndDescriptionToListOption } from '../../../../utilities/listOption/APIKeyAndDescriptionToListOption';
import { APIToOptionAccountsAndTaxRecords, APIToOptionIncludeExcludeOnly, APIToOptionMustMustNotMay } from '../../../../utilities/options';
import { alertToast } from '../../../configuration/alertToast';
import { validateAndAlert } from '../../workOrders/transforms/validateAndAlert';

export function APIToTaxYearFilterType(
    apiOption: string | null
): TaxYearType | null {
    switch (apiOption) {
        case 'between':
            return TaxYearType.Between;
        case 'forCurrentYear':
            return TaxYearType.For;
        case 'all':
            return TaxYearType.All;
        case 'priorToCurrentYear':
            return TaxYearType.Prior;
        case 'priorToAndIncludingCurrentYear':
            return TaxYearType.PriorAndIncluding;
        default:
            return null;
    }
}

export function APIToLetterTemplateListItem(
    api: MailoutLetterTemplateListItem
): ILetterTemplateListItem {
    validateAndAlert(api ?? {}, "Letter Template List Item");
    return {
        id: api.Id,
        name: api.Name,
        displayOrderNumber: api.DisplayOrderNumber,
        status: api.IsActive ? 'Active' : 'Inactive'
    };
}


export function APIToILetterTemplate(
    api: LetterTemplateModel | null
): ILetterTemplate {
   //  validateAndAlert(api ?? {}, "Letter Template", PropertiesOkayForNull);
    
    if (!api) {
        const alert = {
            Type: AlertType.Danger,
            Text: 'No letter template was found.'
        } as Alert;
        alertToast(alert);
        return {
            name: '',
            letterCode: '',
            maxAccounts: '',
            id: '',
            displayOrderNumber: 0,
            status: 'Inactive',
            description: '',
            taxYearFilterType: APIKeyAndDescriptionToListOption(), 
            taxYearBegin: '',
            taxYearEnd: '',
            specificYearSelection: false,
            taxCodeYear: '',
            taxCodeDate: null,
            deadlineDate: null,
            calculateDeadlineDate: false,
            priorYearRequirement: APIKeyAndDescriptionToListOption(), // Must | Must Not | May
            currentYearRequirement: APIKeyAndDescriptionToListOption(),
            cannotHaveTaxesBefore: '', 
            cannotHaveTaxesAfter: '', 
            mostRecentTaxesAfter: '',
            realTaxBefore: '',
            realTaxAfter: '',
            personalTaxBefore: '',
            personalTaxAfter: '',
            oilTaxBefore: '',
            oilTaxAfter: '',
            mobileHomeTaxBefore: '',
            mobileHomeTaxAfter: '',
            otherTaxBefore: '',
            otherTaxAfter: '',
            unknownTaxBefore: '',
            unknownTaxAfter: '',
            propertyTypes: [],
            includeBankruptcyAccounts: [],
            activeSuits: { label: "Include", value: OptionIncludeExcludeOnly.Include}, // Include exlcude ony
            judgments: { label: "Include" , value: OptionIncludeExcludeOnly.Include},
            halfPayInclude: { label: "Include" , value: OptionIncludeExcludeOnly.Include },
            halfPayType: APIKeyAndDescriptionToListOption(),
            quarterPayInclude: { label: "Include", value: OptionIncludeExcludeOnly.Include },
            quarterPayType: APIKeyAndDescriptionToListOption(),
            nonDeliquentTaxRecords: [],
            notSubjectToAttorneyFees: [],
            holds: [],
            includeSpanish: false,
        }
    }
    return {
        name: api.Name,
        letterCode: api.RenkimLetterCode,
        maxAccounts: api.MaxAccounts,
        id: api.Id,
        displayOrderNumber: api.DisplayOrderNumber,
        status: api.IsActive ? 'Active' : 'Inactive',
        description: api.Description,
        taxYearFilterType: APIKeyAndDescriptionToListOption(api.TaxYearFilterType),
        taxYearBegin: '', 
        taxYearEnd: '',
        specificYearSelection: api.SpecificYearSelection,
        taxCodeYear: api.TaxCodeYear ?? '',
        taxCodeDate: api.TaxCodeDate ? new Date(api.TaxCodeDate) : null,
        deadlineDate: api.DeadlineDate ? new Date(api.DeadlineDate) : null,
        calculateDeadlineDate: api.CalculateDeadlineDate ?? false,
        priorYearRequirement: APIKeyAndDescriptionToListOption(
            api.PriorYearRequirement
        ), // Must | Must Not | May
        currentYearRequirement: APIKeyAndDescriptionToListOption(
            api.CurrentYearRequirement
        ),

        cannotHaveTaxesBefore: api.CannotHaveTaxesBefore ?? '',
        cannotHaveTaxesAfter: api.CannotHaveTaxesAfter ?? '', 
        mostRecentTaxesAfter: api.MostRecentTaxesAfter ?? '',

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

        propertyTypes: api.PropertyTypes.map(APIKeyAndDescriptionToListOption),

        includeBankruptcyAccounts: api.IncludeBankruptcyAccounts
            ? ['includeBankruptcyAccounts']
            : [],
        activeSuits: APIKeyAndDescriptionToListOption(api.ActiveSuits), 
        judgments: APIKeyAndDescriptionToListOption(api.Judgments),

        halfPayInclude: api.HalfPayInclude.Key ? APIKeyAndDescriptionToListOption(api.HalfPayInclude) : { label: "Include", value: OptionIncludeExcludeOnly.Include },
        halfPayType: APIKeyAndDescriptionToListOption(api.HalfPayType),
        quarterPayInclude: APIKeyAndDescriptionToListOption(api.QuarterPayInclude),
        quarterPayType:  APIKeyAndDescriptionToListOption(api.QuarterPayType),
        nonDeliquentTaxRecords: api.NonDelinquentTaxRecords
            ? ['includeNonDeliquentTaxRecords']
            : [],
        notSubjectToAttorneyFees: api.NotSubjectToAttorneyFees
            ? ['includeNotSubjectToAttorneyFees']
            : [],

        holds: api.Holds,
        includeSpanish: api.IncludeSpanish ?? false,
    };
}
