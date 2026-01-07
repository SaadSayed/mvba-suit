import { formatAddressAsString } from "../../../../../app/utilities/address/formatAddressAsString";
import { IBankruptcyCourt } from "../../interfaces";

export function getItemArr(court: IBankruptcyCourt): string[] {
    return [
        court.state.label || '',
        court.district || '',
        court.division || '',
        court.city || '',
    ];
}