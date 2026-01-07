import { IPacer } from "../../../../../pages/reference/PacerNames/interfaces";
import { BankruptcyPacerNameCorrectionListItemModel } from "../../../../../TypeScript/BankruptcyPacerNameCorrectionListItemModel";

export function APIToPacer(api: BankruptcyPacerNameCorrectionListItemModel | null): IPacer {
    if (!api) {
        return {
            id: '',
            correctedName: '',
            pacerName: ''
        }
    }
    return {
        id: api.Id,
        correctedName: api.CorrectedName,
        pacerName: api.PacerName
    }
}