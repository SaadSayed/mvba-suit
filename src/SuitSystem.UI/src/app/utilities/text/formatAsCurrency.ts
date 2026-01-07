
export function formatAsCurrency(value: number | string): string {
    if (typeof value === 'string') {
        value = parseFloat(value);
    }

    return new Intl.NumberFormat('en-US', {
        style: 'currency',
        currency: 'USD',
    }).format(value);
}