import {
    ICoPlaintiff,
    ICoPlaintiffListItem
} from '../../../app/interfaces/ICoPlaintiff';
import { isCoPlaintiff } from '../../../app/stores/coPlaintiffStore/typegaurd';
import { printListOptions } from '../../../app/utilities/listOption/printListOptions';

function constructContactTitle(coPlaintiff: ICoPlaintiffListItem | ICoPlaintiff) {
    const contactTitle = coPlaintiff.contactPersonTitle
        ? `, ${coPlaintiff.contactPersonTitle}`
        : '';
    return contactTitle;
}

export function constructContactName(coPlaintiff: ICoPlaintiffListItem | ICoPlaintiff) {
    const contactName = coPlaintiff.contactPersonName
        ? `${coPlaintiff.contactPersonName}`
        : '';
    let title = '';
    if (contactName) {
        title = constructContactTitle(coPlaintiff);
        return `${contactName}${title}`;
    }
    return '';
}

export function getCoPlaintiffItemArr(
    coPlaintiff: ICoPlaintiffListItem
): string[] {
    const type = coPlaintiff.coPlaintiffType?.label ?? '';
    const contactName = constructContactName(coPlaintiff);
    const address = coPlaintiff.address.singleLineAddress;
    const countyList = coPlaintiff.counties.length > 0 ? printListOptions(coPlaintiff.counties) : '';
    return [coPlaintiff.name, type, contactName, address, countyList];
}
