/**
 * Capitalize First Letter of a String.
 * @param str string
 * @returns capitalized first letter.
 */
export function capitalizeFirstLetter(str: string) {
    if (!str) return '';

    const firstCodeUnit = str[0];

    if (firstCodeUnit < '\uD800' || firstCodeUnit > '\uDFFF') {
        return str[0].toUpperCase() + str.slice(1);
    }

    return str.slice(0, 2).toUpperCase() + str.slice(2);
}

