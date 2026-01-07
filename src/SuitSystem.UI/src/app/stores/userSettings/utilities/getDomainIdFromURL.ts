
/**
 * Converts a URL string to extract the domain ID.
 * IE: bankruptcy/1234/tracts/4532 => bankruptcy-tracts
 * @param url IE: bankruptcy/1234/tracts/4532
 */
export function getDomainIdFromURL(url: string): string {
    const segments = url.split('/').filter(segment => isNaN(Number(segment)) && segment.trim() !== '');
    return segments.join('-');
}