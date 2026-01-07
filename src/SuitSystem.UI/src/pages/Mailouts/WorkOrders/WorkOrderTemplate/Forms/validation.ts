import * as yup from 'yup';
import { validateInput } from '../../../../../components/Form/validateSchema';
import { Letter } from '../../../LetterTemplates/LetterTemplate/Forms/LetterDetails/Letter';
import LetterTemplate from '../../../LetterTemplates/LetterTemplate';

export const staticInfoFieldsValidation = { 
    // Static Non-Editable Fields
    LetterTemplate: validateInput(),
    Jurisdiction: validateInput(),
    BranchOffice: validateInput(),
    County: validateInput(),
    FieldOffice: validateInput(),
    Attorney: validateInput(),
    Collector: validateInput(),
    LegalAssistant: validateInput(),

    ContactName: validateInput(),
    ContactType: validateInput(),
    ContactPhone: validateInput(),
    ContactFax: validateInput(),
    ContactEmail: validateInput(),

    // This the Special Instructions field
    Instructions: validateInput(),
}

export const staticSpanInstructionsAndInformationValidation = yup.object(staticInfoFieldsValidation)

export type StaticSpanInstructionsAndInformation = yup.InferType<typeof staticSpanInstructionsAndInformationValidation>;
export type StaticSpanInstructionsAndInformationKeys = keyof StaticSpanInstructionsAndInformation;
