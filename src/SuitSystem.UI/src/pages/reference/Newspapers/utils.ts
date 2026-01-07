import { INewspaper } from './INewspaper';

/**
 * String arrays for Newspaper List
 * This is needed for: 
 * - create the viaual list of newspapers.
 * - create list of search terms to look for in the newspaper list.
 * @param newspape
 * @returns 
 */
export function getNewspaperItemArr(newspaper: INewspaper): string[] {
    const fax = newspaper.fax.formattedNumber
        ? `Fax ${newspaper.fax.formattedNumber}`
        : '';

    const publicationDay = newspaper.publicationDay ? `Publication Day(s): ${newspaper.publicationDay}` : '';
    const comments = newspaper.comment ? `Comments: ${newspaper.comment}` : '';    

    return [
        `${newspaper.county?.label} - ${newspaper.name}`,
        publicationDay,
        newspaper.contactName ?? '',
        newspaper.address.singleLineAddress ?? '',
        newspaper.phone.formattedNumber ?? '',
        fax,
        newspaper.email ?? '',
        comments,
    ];
}


