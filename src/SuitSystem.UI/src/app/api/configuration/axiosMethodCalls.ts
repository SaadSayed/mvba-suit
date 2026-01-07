import { update, upload, load, download } from "./api";
/**
 *  Update Header with Post call. 
 */
// eslint-disable-next-line
export const postAPI = (url: string, data: any) => {
    return update.post(url, data); 
}

export const putAPI = (url: string, data: any) => {
    return update.put(url, data); 
}

// eslint-disable-next-line
export const loadPostAPICall = (url: string, data: any) => {
    return load.post(url, data);
}

export const getAPI = (url: string, params?: {}) => {
    return load.get(url, { params });
}

export const uploadAPI = (url: string, data: string | FormData) => {
    return upload.post(url, data);
}

// eslint-disable-next-line
export const downloadAPI = (url: string, data: any) => {
    return download.post(url, data);
}

export const deleteAPI = (url: string, data?:any) => {
    return upload.delete(url, data);
}
