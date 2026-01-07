
export function createSpaceBeforeCapitalLetter(str: string): string {
    // Add space before capital letters, and after special characters (only if followed by a capital letter)
    return str
        // Add space before capital letters, but not between consecutive capitals unless "I" or "A"
        .replace(/([a-z0-9])([A-Z])/g, '$1 $2')
        .replace(/([A-Z])([A-Z]{2,})/g, (match, p1, p2) => {
            // Only add space if the first letter is "I" or "A"
            if (p1 === 'I' || p1 === 'A') {
                return ` ${p1}${p2}`;
            }
            return match;
        })
        // Add space after special characters only if followed by a capital letter
        .replace(/([^a-zA-Z0-9\s])([A-Z])/g, '$1 $2')
        .replace(/\b([A|I])\b/g, ' $1 ');
}
