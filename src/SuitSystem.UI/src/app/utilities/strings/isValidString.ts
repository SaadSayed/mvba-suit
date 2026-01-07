
export function isValidString(value?: string): boolean {
    return value !== undefined && value !== null && value.trim().length > 0;
}