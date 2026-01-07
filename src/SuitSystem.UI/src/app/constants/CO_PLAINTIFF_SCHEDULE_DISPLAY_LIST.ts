import { IListOption } from '../interfaces/IListOption';

export enum coPlaintiffDispalyType {
    total = 'total',
    tract = 'tract'    
}

export const CO_PLAINTIFF_SCHEDULE_DISPLAY_LIST: IListOption[] = [
    {
        value: coPlaintiffDispalyType.total,
        label: 'Show in Total only'
    },
    {
        value: coPlaintiffDispalyType.tract,
        label: 'Show on Tract and Total'
    }
];
