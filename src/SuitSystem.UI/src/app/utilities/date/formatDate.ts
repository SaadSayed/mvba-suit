import { format } from "date-fns";
import { isValidDateString } from "./isValidDateString";

export function formatDate(date?: string | Date | undefined, formatString?: string): string {
    if (!date) return '';
    else if (isValidDateString(date)) {
        return format(date, formatString || 'M/d/yyyy');
    }
    else {
        return ''
    }
}