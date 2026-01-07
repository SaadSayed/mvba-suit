/**
 * Capitalize First Letter of each word in a string..
 * @param str string
 * @returns capitalized first letter of each word.
 */
export function capitalizeTitle(str: string) {
    if (!str) return '';

    const firstCodeUnit = str[0];
    if (firstCodeUnit < '\uD800' || firstCodeUnit > '\uDFFF') {
        return str
            .split(' ')
            .map(word => word ? word[0].toUpperCase() + word.slice(1) : '')
            .join(' ');
    }
    return str;
}

