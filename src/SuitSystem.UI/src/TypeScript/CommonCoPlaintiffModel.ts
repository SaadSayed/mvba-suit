/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { CommonCoPlaintiffListItemModel } from "./CommonCoPlaintiffListItemModel";
import { CoPlaintiffAmountTypeModel } from "./CoPlaintiffAmountTypeModel";
import { KeyAndDescriptionReactModel } from "./KeyAndDescriptionReactModel";

export interface CommonCoPlaintiffModel extends CommonCoPlaintiffListItemModel {
    AmountTypes: CoPlaintiffAmountTypeModel[];
    ContactPersonTitle: string;
    IncludeInJudgment: boolean;
    IncludeInLetters: boolean;
    IncludeInPetition: boolean;
    JudgmentLanguage: string;
    PetitionLanguage: string;
    ScheduleDisplay: KeyAndDescriptionReactModel;
    CanDownloadLabel: boolean;
}
