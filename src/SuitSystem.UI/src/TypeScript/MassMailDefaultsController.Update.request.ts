/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { SelectedValueWithKeyAndSelected } from "./SelectedValueWithKeyAndSelected";
import { DropDownListRequestModelHavingSelectedValueWithId } from "./DropDownListRequestModelHavingSelectedValueWithId";
import { MultiSelectRequestModelHavingSelectedValuesWithKey } from "./MultiSelectRequestModelHavingSelectedValuesWithKey";

export interface Request {
    ContactName: string | null;
    ContactType: string | null;
    Phone: string | null;
    Fax: string | null;
    Email: string | null;
    MinimumTaxAmount: number | null;
    LetterAddresses: SelectedValueWithKeyAndSelected[];
    ReturnAddresses: SelectedValueWithKeyAndSelected[];
    LetterPhoneNumbers: SelectedValueWithKeyAndSelected[];
    NumberOfLettersPerEnvelope: DropDownListRequestModelHavingSelectedValueWithId;
    NumberOfMonths: DropDownListRequestModelHavingSelectedValueWithId;
    LetterName: string | null;
    PayName: string | null;
    PaymentInfo: string | null;
    CreditCardStatement: string | null;
    PayInPersonStatement: string | null;
    SpecialParagraph1: string | null;
    SpecialParagraph2: string | null;
    Comments: string | null;
    Holds: MultiSelectRequestModelHavingSelectedValuesWithKey;
    JurisdictionKey: string;
}
