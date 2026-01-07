
export function isLetters(str: string) {
    return str.trim().length > 0 && /^[A-Za-z\s]+$/.test(str);
}