import { IListOptionWithId } from '../../../../app/interfaces/IListOption';

export function getItemArr(suit: IListOptionWithId): string[] {
    return [suit.value, suit.label];
}
