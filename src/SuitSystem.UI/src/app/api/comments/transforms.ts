import { BankruptcyEntityType } from '../../../pages/Bankruptcy/routes';
import { DomainEntityCommentReactModel } from '../../../TypeScript/DomainEntityCommentReactModel';
import { KeyAndDescriptionReactModel } from '../../../TypeScript/KeyAndDescriptionReactModel';
import { IComment, CommentType } from './interfaces';

export function APIToPerson(api?: KeyAndDescriptionReactModel | null): {
    id: string;
    name: string;
} {
    if (!api) {
        return { id: '', name: '' };
    }
    return {
        id: api.Key,
        name: api.Description
    };
}

export function APIToCommentType(
    str: string
): CommentType {
    switch (str) {
        case 'comment':
            return 'comment';
        case 'alert':
            return 'alert';
        default: {
            // If the string does not match any known status type, return 'comment' as a default
            // This allows for future extensions or custom types without breaking existing functionality
            console.warn(`Unknown StatusType: ${str}`);
            return 'comment';
        }
    }
}

export function clientContextToKeyDescriptionAPI({ entityId, entityName }: {
    entityId: string;
    entityName: BankruptcyEntityType;
}): KeyAndDescriptionReactModel {
    return {
        Key: entityId,
        Description: entityName
    };
}
/**
 * 
 * This a type guard for entity types
 * Currently only BankruptcyEntityType is supported
 * @returns 
 */
export function APIToEntityType(str: string): BankruptcyEntityType {
    switch (str) {
        case 'bankruptcy':
            return 'bankruptcy';
        case 'tracts':
            return 'tracts';
        case 'claimants':
            return 'claimants';
        case 'participants':
            return 'participants';
        case 'property-accounts':
            return 'property-accounts';
        case 'history':
            return 'history';
        case 'case-details':
            return 'case-details';
        case 'attorneys':
            return 'attorneys';
        case 'files':
            return 'files';
        case 'linked-suits':
            return 'linked-suits';

        default: {
            // If the string does not match any known entity type, return it as is
            // This allows for future extensions or custom types without breaking existing functionality
            console.warn(`Unknown BankruptcyEntityType: ${str}`);
            return str as BankruptcyEntityType;
        }
    }
}

export function APIToClientContext(
    api: KeyAndDescriptionReactModel[]
): { entityId: string; entityName: BankruptcyEntityType }[] {
    return api.map((item) => ({
        entityId: item.Key,
        entityName: APIToEntityType(item.Description)
    }));
}

export function APIToComment(
    api?: DomainEntityCommentReactModel | null
): IComment {
    if (!api) {
        return {
            id: '',
            domainId: '',
            clientContext: [],
            text: '',
            createdBy: { id: '', name: '' },
            createdDate: '',
            deletedBy: { id: '', name: '' },
            deletedDate: '',
            status: '',
            type: 'comment',
            version: '',
            updatedBy: { id: '', name: '' },
            updatedDate: '',
            updateId: ''
        };
    }
    return {
        id: api.Id,
        domainId: api.DomainId,
        clientContext: APIToClientContext(api.ClientContext),
        text: api.Text,
        createdBy: APIToPerson(api.CreatedBy),
        createdDate: new Date(api.CreatedDate),
        deletedBy: api.DeletedBy
            ? APIToPerson(api.DeletedBy)
            : { id: '', name: '' },
        deletedDate: api.DeletedDate ? new Date(api.DeletedDate) : '',
        status: api.Status,
        type: APIToCommentType(api.Type),
        version: api.Version,
        updatedBy: APIToPerson(api.UpdatedBy),
        updatedDate: api.UpdatedDate ? new Date(api.UpdatedDate) : '',
        updateId: api.UpdateId ?? ''
    };
}
