/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { RequestUsAddressModel } from "./RequestUsAddressModel";

export interface Request {
    Address: RequestUsAddressModel;
    CoPlaintiffTypeId: string;
    ContactPersonName: string | null;
    ContactPersonTitle: string | null;
    CountyKeys: string[];
    Id: string;
    IncludeInJudgment: boolean;
    IncludeInLetters: boolean;
    IncludeInPetition: boolean;
    JudgmentLanguage: string;
    Name: string;
    PetitionLanguage: string;
    ScheduleDisplayType: string;
}
