import { OptionAccountsOrTaxRecords, OptionIncludeExcludeOnly } from "../../../../../../../app/interfaces/options";
import { ACCOUNT_OR_RECORD, INCLUDE_EXCLUDE_ONLY } from "../../../../../WorkOrders/constants";
import {IAccountsAndTaxRecordsFormData } from "./interfaces";

export const ACCOUNT_TAX_RECORDS_DEFAULTS: IAccountsAndTaxRecordsFormData= {
    HalfPayType: ACCOUNT_OR_RECORD[0].value as OptionAccountsOrTaxRecords,
    HalfPayInclude: INCLUDE_EXCLUDE_ONLY[1].value as OptionIncludeExcludeOnly,
    QuarterPayType: ACCOUNT_OR_RECORD[0].value as OptionAccountsOrTaxRecords,
    QuarterPayInclude: INCLUDE_EXCLUDE_ONLY[1].value as OptionIncludeExcludeOnly,
    NonDeliquentTaxRecords: [],
    NotSubjectToAttorneyFees: [],
}