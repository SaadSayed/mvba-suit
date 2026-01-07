import { IPacer } from "../interfaces";
import { IPacerFormData } from "./interfaces";

export function createFormDefaults(pacer?: IPacer): IPacerFormData {
    return {
        PacerName: pacer?.pacerName ?? '',
        CorrectedName: pacer?.correctedName ?? ''
    }
}