export function stripDecimalForCurrency(number: number | string): string {
    // Convert the input to a number if it's a string
    if (typeof number === 'string') {
        number = parseFloat(number);
    }
    // Check if the conversion was successful
    if (isNaN(number)) {
        return '';
    }
    // Remove extra decimal places by truncating to two decimal places
    return `${number.toFixed(2)}`.replace(/\.00$/, '');
}
