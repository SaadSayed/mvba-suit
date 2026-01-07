import { isValidDateString } from "./isValidDateString";

export function transformDateStringToDate(dateString: string): Date | null {
    if (isValidDateString(dateString)) {
        return new Date(dateString);
    }
    return null;
}