import { IListOption } from "../../../../../../app/interfaces/IListOption";

export function getYearList() {
    const yearList: IListOption[] = [];
    const currentYear = new Date().getFullYear();
    for (let i = currentYear; i >= 2015; i--) {
        yearList.push({ label: i.toString(), value: i.toString() });
    }
    return yearList;
}
