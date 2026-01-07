/**
 * Returns true if the year, month and day form a valid date
 * @param year 
 * @param month 
 * @param day 
 * @returns boolean
 */
export function isValidDate(year: number, month: number, day: number): boolean {
    // Months are 0 based
    const date = new Date(year, month - 1, day);
    return date.getMonth() + 1 === month;
}