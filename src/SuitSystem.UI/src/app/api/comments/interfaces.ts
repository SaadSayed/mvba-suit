import { BankruptcyEntityType } from "../../../pages/Bankruptcy/routes";


export type CommentType = 'comment' | 'alert'

export interface IComment {
    id: string;
    domainId: string;
    /**
     * Client Context 
     *  [
     *   { entityId: '212438230'; entityName: 'bankruptcy' },  
     *   { entityId: ''; entityName: 'tracts } // <-- Blank id means the comment is associated with the domain itself, not a specific entity
     *  ]
     */
    clientContext: { entityId: string; entityName: BankruptcyEntityType }[];
    text: string;
    createdBy: { id: string; name: string };
    createdDate: Date | string;
    deletedBy: { id: string; name: string };
    deletedDate: Date | string;
    status: string;
    type: CommentType;
    version: string;
    updatedBy: { id: string; name: string };
    updatedDate: Date | string;
    updateId: string;
}