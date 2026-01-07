import { deleteAPI, getAPI } from "./axiosMethodCalls";


export const getBatchPromises = async (ids: string[], apiUrl: string) => {
    const promises = [];
    for (let i = 0; i < ids.length; i++) {
        promises.push(getAPI(`${apiUrl}${ids[i]}`));
    }
    return await Promise.all(promises);
}

export const deleteBatchPromises = async (ids: string[], apiUrl: string) => {
    const promises = [];
    for (let i = 0; i < ids.length; i++) {
        promises.push(deleteAPI(`${apiUrl}${ids[i]}`));
    }
    return await Promise.all(promises);
}