// A function to determine if a string is a valid number
export function isNumber(value: string | number): boolean {
    // check to see if value is an empty string 
    if (value === '') {
        return false;
    }
    if (value === null || value === undefined) {
        return false;
    }
    if (typeof value === 'number') {
        return !isNaN(value) && isFinite(value);
    }
    if (typeof value === 'string') {
        const trimmed = value.trim();
        return !isNaN(Number(trimmed)) && isFinite(Number(trimmed)) && trimmed.length > 0;
    }
    return false;
}