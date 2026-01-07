
import { formatDate } from "../../../../app/utilities/date/formatDate";
import { IBankruptcyCaseHistory } from "../interface";

export function getHistoryArr(history: IBankruptcyCaseHistory): string[] {
    return [
        history.eventCategory.label,
        history.eventDescription,
        formatDate(history.eventDate, "MM/dd/yyyy"),
        formatDate(history.createDate, "MM/dd/yyyy"),
        history.user.label
    ];
}