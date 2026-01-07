import { format } from 'date-fns';
import { isValidDateString } from '../../../../app/utilities/date/isValidDateString';
import { IWorkOrderListItem } from './interfaces';

export function getItemArray(item: IWorkOrderListItem): string[] {
    const date =
        item.letterDate && isValidDateString(item.letterDate)
            ? format(item.letterDate, 'MM/dd/yyyy')
            : item.letterDate
              ? item.letterDate.toDateString()
              : '';
    return [
        item.jurisdictionName,
        item.letterTemplateName,
        date,
        item.letterCount,
        item.propertyCount,
        item.status
    ];
}
