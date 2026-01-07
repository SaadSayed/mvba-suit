import { CommonCoPlaintiffListItemModel } from "../../../../TypeScript/CommonCoPlaintiffListItemModel";
import { COUNTY_LIST } from "../../../constants/COUNTY_LIST";
import { ICoPlaintiffListItem } from "../../../interfaces/ICoPlaintiff";
import { matchStringToListOption } from "../../../utilities/listOption/matchStringToListOption";
import { APIToAddress } from "../../../utilities/address/conversionUtils";
import { validateAndAlert } from "../../mailout/workOrders/transforms/validateAndAlert";
import { getSelectedCountyList } from "../../../utilities/coPlaintiff/transformCoPlaintiffModelToCoPlaintiff";
import { APIListItemToIListOption } from "../../../utilities/listOption/convertListITemToIListOption";

function removeWordAndFromString(str: string) {
    return str.replace(/(\s+|^)and(\s+|$)/i, ', ');
  }

export function transformCoPlaintiffListModelToCoPlaintiffListItem(coPlaintiff: CommonCoPlaintiffListItemModel): ICoPlaintiffListItem {
    validateAndAlert(coPlaintiff ?? {}, "coPlaintiff");
    
    const contactName = coPlaintiff.ContactPersonName ? coPlaintiff.ContactPersonName.split(',') : '';

    return {
        address: APIToAddress(coPlaintiff.Address),
        name: coPlaintiff.Name,
        contactPersonName: contactName[0] ?? '',
        contactPersonTitle: contactName[1] ?? '',
        coPlaintiffType:  APIListItemToIListOption(coPlaintiff.CoPlaintiffType),
        counties: getSelectedCountyList(coPlaintiff.CountyIds),
        id: coPlaintiff.Id,
        isListCoPlaintiff: true // Flag a co-plaintiff as a list co-plaintiff so that edit form can fetch a full co-plaintiff model
    };
}

export function transformCoPlaintiffModelArraytoCoPlaintiffArray(list: CommonCoPlaintiffListItemModel[]): ICoPlaintiffListItem[] {
    const coPlaintiffList: ICoPlaintiffListItem[] = [];
    list.forEach((coPlaintiff: CommonCoPlaintiffListItemModel) => {
        coPlaintiffList.push(transformCoPlaintiffListModelToCoPlaintiffListItem(coPlaintiff));
    });
    return coPlaintiffList;
}

