import { capitalizeFirstLetter } from '../text/capitalizeFirstLetter';
import { isDigits } from './isDigits';

/**
 * @param url This function assumes pathname without a domain
 *  IE: /bankruptcy/116100985/participants
 * @returns 
 */
export function getCurrentPageFromUrl(url: string) {
    const urlParts = url.split('/');

    for (let i = urlParts.length - 1; i >= 0; i--) {
        if (!isDigits(urlParts[i])) {
            const newString = urlParts[i].replace(/-/g, ' ');
            return capitalizeFirstLetter(newString);
        }
    }
}
