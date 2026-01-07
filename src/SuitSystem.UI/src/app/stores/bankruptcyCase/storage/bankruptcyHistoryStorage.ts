import { arrayMove } from "../../../utilities/arrays/arrayMove";
import { storage } from "../../storage/storage";

/**
 * Storage for the bankruptcy history
 * History is a list of the last x searches
 * History is a IBankruptcyHistory[] of bankruptcy ids and titles
 */
const MAX_HISTORY_LENGTH = 40;
export type IBankruptcyHistory = {
    id: string;
    title: string;
    date: Date;
}
export const bankruptcyHistoryStorage = {
    get: () => {
        const history = storage.get('bankruptcyHistory') as unknown as
            | IBankruptcyHistory[]
            | undefined;
        if (!history) return [];
        return history.reverse(); // Return the most recent first
    },
    set: (id: string, title: string) => {
        let list = storage.get('bankruptcyHistory')
         let arr: IBankruptcyHistory[] = [];
        if (!list) {
            arr.push({ id, title, date: new Date() });
            storage.set('bankruptcyHistory', arr);
        } else  {
            if (Array.isArray(list)) {
                arr = list;
                // Only keep the last x searches
                if (arr.length >= MAX_HISTORY_LENGTH) {
                    arr.shift();
                }    
            }

            if (arr.find(history => history.id === id)) {
                // Find the item and update its date
                const index = arr.findIndex(history => history.id === id);
                if (index !== -1) {
                    arr[index].date = new Date();
                    arr[index].title = title;
                }
                const updateArr = arrayMove(arr, index, arr.length - 1);
                storage.set('bankruptcyHistory', updateArr);
                return;
            }
            arr.push({id, title, date: new Date()});
            storage.set('bankruptcyHistory', arr);
        }
    },
    delete: (id: string) => {
        let list = storage.get('bankruptcyHistory') as unknown as IBankruptcyHistory[];
        if (!list) return;
        const index = list.findIndex(history => history.id === id);
        if (index !== -1) {
            list.splice(index, 1);
            storage.set('bankruptcyHistory', list);
        }
    },
    getById: (id: string) => {
        const list = storage.get('bankruptcyHistory') as unknown as IBankruptcyHistory[];
        if (!list) return undefined;
        return list.find(history => history.id === id);
    },
    getByTitle: (title: string) => {
        const list = storage.get('bankruptcyHistory') as unknown as IBankruptcyHistory[];
        if (!list) return undefined;
        return list.find(history => history.title === title);
    },
    getByDate: (date: Date) => {
        const list = storage.get('bankruptcyHistory') as unknown as IBankruptcyHistory[];
        if (!list) return undefined;
        return list.find(history => history.date.toDateString() === date.toDateString());
    },
    remove: () => {
        storage.remove('bankruptcyHistory');
    }
};