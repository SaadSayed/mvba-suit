import { IUserGridView } from "../../interfaces";
import { storage } from "../../storage/storage";
import { ATTORNEY_GRID_VIEW_STORAGE_KEY, CLAIMANT_GRID_VIEW_STORAGE_KEY, PARTICIPANT_GRID_VIEW_STORAGE_KEY, TRACT_GRID_VIEW_STORAGE_KEY } from "./interfaces";

export const tractGridViewStorage = {
    get: () => {
        const gridView = storage.get(TRACT_GRID_VIEW_STORAGE_KEY) as unknown as
            | IUserGridView
            | undefined;
        if (!gridView) { 
            storage.set(TRACT_GRID_VIEW_STORAGE_KEY, 'cardView');
            return 'cardView';
        }
        return gridView;
    },
    set: (gridView: IUserGridView) => {
        storage.set(TRACT_GRID_VIEW_STORAGE_KEY, gridView);
    },
};

export const participantGridViewStorage = {
    get: () => {
        const gridView = storage.get(PARTICIPANT_GRID_VIEW_STORAGE_KEY) as unknown as
            | IUserGridView
            | undefined;
        if (!gridView) { 
            storage.set(PARTICIPANT_GRID_VIEW_STORAGE_KEY, 'cardView');
            return 'cardView';
        }
        return gridView;
    },
    set: (gridView: IUserGridView) => {
        storage.set(PARTICIPANT_GRID_VIEW_STORAGE_KEY, gridView);
    },
};

export const claimantGridViewStorage = {
    get: () => {
        const gridView = storage.get(CLAIMANT_GRID_VIEW_STORAGE_KEY) as unknown as
            | IUserGridView
            | undefined;
        if (!gridView) { 
            storage.set(CLAIMANT_GRID_VIEW_STORAGE_KEY, 'cardView');
            return 'cardView';
        }
        return gridView;
    },
    set: (gridView: IUserGridView) => {
        storage.set(CLAIMANT_GRID_VIEW_STORAGE_KEY, gridView);
    },
};

export const attorneyGridViewStorage = {
    get: () => {
        const gridView = storage.get(ATTORNEY_GRID_VIEW_STORAGE_KEY) as unknown as
            | IUserGridView
            | undefined;
        if (!gridView) { 
            storage.set(ATTORNEY_GRID_VIEW_STORAGE_KEY, 'cardView');
            return 'cardView';
        }
        return gridView;
    },
    set: (gridView: IUserGridView) => {
        storage.set(ATTORNEY_GRID_VIEW_STORAGE_KEY, gridView);
    },
};