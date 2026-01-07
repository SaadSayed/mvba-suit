import { phoneValidation } from "../../../../components/Form/PhoneWithExtension/validation";
import {
    validateCheckbox,
    validateCheckGroup,
    validateDate,
    validateInput,
    validateMultiSelect,
    validateRadio,
    validateSelect,
    validateYear,
    validateZipCode,
    validateZipPlus,
} from "../../../../components/Form/validateSchema";
import * as yup from 'yup';
import { IWorkOrder } from "./interface";
import { createWorkOrderTemplateDefaults } from "./defaults";
import { specificYearValidation, taxRecordValidation } from "../../LetterTemplates/LetterTemplate/Forms/Filters/TaxYear/validation";
import { contraintsValidation } from "../../LetterTemplates/LetterTemplate/Forms/Filters/PropertyTypeYearSelection/validation";
import { propertyTypesValidation } from "../../LetterTemplates/LetterTemplate/Forms/Filters/PropertyTypes/validation";
import { statusValidation } from "../../LetterTemplates/LetterTemplate/Forms/Filters/Status/validation";
import { accountsAndTaxRecordsValidation } from "../../LetterTemplates/LetterTemplate/Forms/Filters/AccountsAndTaxRecords/validation";
import { holdsValidation } from "../../LetterTemplates/LetterTemplate/Forms/Filters/Holds/validation";
import { staticInfoFieldsValidation } from "./Forms/validation";
import { spanishPaymentValidation } from "../../JurisdictionDefaults/DefaultSettings/Forms/Payment/validation";

export const workOrderTemplateValidation = yup.object({
    // Work Order Validation Differs from Letter Template Validation
    ...taxRecordValidation,
    ...specificYearValidation,
    CannotHaveTaxesBefore: validateYear(),
    CannotHaveTaxesAfter: validateYear(),
    MostRecentTaxesAfter: validateYear(),
    TaxCodeYear: validateYear(),
    TaxCodeDate: yup.date().nullable(),
    DeadlineDate: validateDate('Deadline Date is required'),

    ...contraintsValidation,
    ...propertyTypesValidation,
    ...statusValidation,
    ...accountsAndTaxRecordsValidation,
    ...holdsValidation,

    // Static Non-Editable Fields
    ...staticInfoFieldsValidation,
    
    // Work Order Specific Validation
    PhoneNumber: validateInput("Phone Number is required"),
    MailoutJurisdiction: validateInput(),
    CorrectionNotice: validateCheckGroup,
    
    LetterName: validateInput(),
    PayName:   validateInput("Pay Name is required"),
    PaymentInformation: validateInput(),
    ElectronicPayment: validateInput(),
    PayInPerson: validateInput(),
    SpecialParagraph1: validateInput(),
    SpecialParagraph2: validateInput(),

    // Spanish Payment Information
    ...spanishPaymentValidation,

    LetterheadCareOf: validateInput(),
    LetterheadStreet: validateInput("Letterhead Street is required"),
    LetterheadCity: validateInput("Letterhead City is required"),
    LetterheadState: yup.string().nullable().typeError('Letterhead State is required').required("Letterhead State is required"),
    LetterheadZipCode: validateZipCode.required("Letterhead Zip Code is required"),
    LetterheadZipPlus: validateZipPlus,

    ReturnAddressCareOf: validateInput(),
    ReturnAddressStreet: validateInput("Return Address Street is required"),
    ReturnAddressCity: validateInput("Return Address City is required"),
    ReturnAddressState: validateSelect("Return Address State is required"),
    ReturnAddressZipCode: validateZipCode.required("Return Address Zip Code is required"),
    ReturnAddressZipPlus: validateZipPlus,
    
    CalculationMonth: validateInput("Calculation Month is required"),
    CalculationYear: validateYear("Calculation Year is required"),
    NumberOfMonths: yup.string().required("Number of Months is required"),

    LetterDate: validateDate("Letter Date is required"),
    CutoffDate: validateDate("Cutoff Date is required"),

    DateMailed: yup.date().nullable(),

    Subjurisdictions: validateMultiSelect('A minimum of one subjurisdiction is requried.'),
    Returns: validateRadio("Returns is required"),
    InvalidNames: yup.array().of(yup.string()),
    FilterBySubjurisdiction: validateRadio("Filter By Subjurisdiction is required"),
    RequireExcludeAccountsSubjurisdictions: validateMultiSelect()
})

/**
 * This is a validation check function for the IWorkOrderTemplate object.
 * @param workOrderTemplate The IWorkOrderTemplate object to validate.
 * This function needs to be kept in sync with the workOrderTemplateValidation schema.
 */
export function validateWorkOrderTemplate(workOrderTemplate?: IWorkOrder): boolean {
    if (!workOrderTemplate) {
        return false;
    }
    const formValues = createWorkOrderTemplateDefaults(workOrderTemplate);
    return workOrderTemplateValidation.isValidSync(formValues);
}