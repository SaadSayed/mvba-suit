/**
 *
 * @param url pathname /bankruptcy/116100985/participants/116101986
 * @returns bankruptcy-participants
 */

import { isDigits } from './isDigits';

export function getLocationNameFromUrl(url: string): string {
    const urlParts = url.split('/');
    const locationName = urlParts[urlParts.length - 1];

    // remove segments that contain numbers. We will assume these are ids
    const filteredParts = urlParts.filter((part) => !isDigits(part));
    // if the last urlPart is an id, remove the (s) from the last filteredPart
    if (isDigits(urlParts[urlParts.length - 1])) {
        filteredParts[filteredParts.length - 1] = filteredParts[
            filteredParts.length - 1
        ].replace(/s$/, '');
    }
    if (filteredParts[0] === '') {
        filteredParts.shift();
    }
    return filteredParts.join('-');
}
