import { IBankruptcyCourt } from "../interfaces";
import { IBankruptcyCourtFormData } from "./interfaces";

export function createFormDefaults(court?: IBankruptcyCourt): IBankruptcyCourtFormData {
    return {
        State: court?.state?.value ?? '',
        District: court?.district ?? '',
        Division: court?.division ?? '',
        City: court?.city ?? ''
    };
}