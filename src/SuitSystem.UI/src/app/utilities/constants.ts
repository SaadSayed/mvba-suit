
import {isUndefinedOrNullOrEmpty} from "./utils";
import {endsWith} from "lodash";

const isDev = import.meta.env.DEV;
const mode = import.meta.env.MODE;
console.log("mode: ", mode);    
export const BASEURL = () => {
    // REACT_APP_BASE_URL does not have the /UI/ in the string. 
    // IE: http://localhost:8060
    // eslint-disable-next-line no-undef
    const baseUrl = import.meta.env.REACT_APP_BASE_URL;
    if (isUndefinedOrNullOrEmpty(baseUrl)) {
        if (isDev && mode === 'development') {
            return '/';
        }
        return '/';
    }
    return endsWith('/') ? baseUrl : `${baseUrl}/`
};

export const DEV_URL = () => {
    return "http://localhost:5173/"
}


export const createFaviconLink = (faviconName: string) => {
    let link: HTMLLinkElement | null = document.querySelector("link[rel~='icon']");
    if (!link) {
        link = document.createElement('link');
        link.rel = 'icon';
        document.getElementsByTagName('head')[0].appendChild(link);
    }
    link.href = mode === "development" ? `/src/images/${faviconName}` : `../../static/images/${faviconName}`;
}

export const BATCHCOUNT = 10;
export const WORKINGSETCOUNT = 10;
export const SEARCHTYPES = {
    SUIT: 'case',
    BANKRUPTCY: 'bankruptcy',
    SALE: 'sale',
    SETTING: 'setting',
};
export const ANYCHECKED = 'ANY_CHECKED';