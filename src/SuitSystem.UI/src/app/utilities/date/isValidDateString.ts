// eslint-disable-next-line @typescript-eslint/no-explicit-any
export function isValidDateString(dateString: any): boolean {
    if (dateString === "") return false;
    else if (dateString === null) return false;
    else if (dateString === undefined) return false;
    else {
        const date = Date.parse(dateString);
        return !isNaN(date);
    }
}