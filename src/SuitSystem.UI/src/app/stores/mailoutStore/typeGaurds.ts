import { IJurisdictionLetter } from "../../../pages/Mailouts/JurisdictionDefaults/LetterSettings/interfaces";
import { IWorkOrder } from "../../../pages/Mailouts/WorkOrders/WorkOrderTemplate/interface";

/**
 * 
 * @param arg Expected to be IWorkOrder or IWorkOrderListItem
 * @returns true if arg is IWorkOrder
 */
export function isWorkOrder(arg: any): arg is IWorkOrder {
    return arg?.hasOwnProperty('subjurisdictions')
}
/**
 * 
 * @param arg Expected to be IJurisdictionLetterDefault or IJurisdictionLetterListItem
 * @returns true if arg is IJurisdictionLetterDefault
 */
export function isJurisdictionLetter(arg: any): arg is IJurisdictionLetter {
    return arg.hasOwnProperty('returnAddressList')
}

