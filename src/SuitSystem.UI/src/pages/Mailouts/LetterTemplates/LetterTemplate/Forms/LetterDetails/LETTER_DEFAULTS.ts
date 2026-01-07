import { ILetterDetailsFormData } from "./interfaces";

export const LETTER_DEFAULTS: ILetterDetailsFormData = {
    Name: '',
    Description:'',
    LetterCode: '',
    MaxAccounts: '',
    TaxCodeYear: '',
    TaxCodeDate: null,
    DeadlineDate: null,
    CalculateDeadlineDate: false,
    IncludeSpanish: false,
}