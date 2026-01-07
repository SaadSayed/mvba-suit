/**
 * This is a TypeGen auto-generated file.
 * Any changes made to this file can be lost when this file is regenerated.
 */

import { Alert } from "./Alert";
import { Message } from "./Message";

export interface RouteInfo {
    ViewName: string | null;
    IsRedirect: boolean;
    IsRedirectToAction: boolean;
    Redirect: Object;
    HasMessage: boolean;
    HasView: boolean;
    ViewModel: Object | null;
    File: Object;
    HasFile: boolean;
    RedirectToActionName: string;
    RedirectToActionParameters: Object;
    Alert: Alert;
    Message: Message;
}
