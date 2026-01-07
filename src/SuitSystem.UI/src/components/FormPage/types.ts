import { DeleteAPI } from "../../app/stores/abstractStores/interfaces";
import { ICommentConfig, IPanelConfig } from "../layout/SideNav/PageWithPanelScroll";
import * as yup from "yup";

// configuration API
export interface ICommonPageConfig<T extends { id: string }, U extends {}> {
    itemName: string;
    data: {
        getItem: (id: string) => Promise<T | undefined>;
        create: (data: U) => Promise<T | undefined>;
        update: (data: U, id: string) => Promise<T | undefined>;
        delete?: (data: DeleteAPI) => Promise<void>;
        canDelete?: (item: T) => boolean;
        deleteTooltip?: (item: T) => string;
        downloadPrintLabels?: (ids: string[]) => Promise<void>;
    };
    form: {
        main: React.ReactNode | IPanelConfig[];
        secondary?: React.ReactNode;
        nonFormContent?: React.ReactNode;
        panelTitle?: string;
        comment?: ICommentConfig;
        loading?: boolean;
        defaults: (item: T | undefined) => U;
        validation?: yup.ObjectSchema<{}>;
    };
    view: {
        isView: () => boolean;
        toggleView: () => void;
        setView: (isView: boolean) => void;
        canEdit: boolean;
    };
    routing?: {
        onDeleteRoute?: string;
        onCreateRoute?: string;
        onUpdateRoute?: string;
        useSecondId?: boolean;
        useThirdId?: boolean;
        setListId?: (id: string) => void;
        broadcastChannel?: BroadcastChannel;
    };
    toolbar?: {
        actionToolbar?: React.ReactNode;
        isDownloadingLabels?: boolean;
    };
}