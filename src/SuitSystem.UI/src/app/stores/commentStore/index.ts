import makeAutoObservable from 'mobx-store-inheritance';
import commentAPI from '../../api/comments';
import { IComment } from '../../api/comments/interfaces';
import { toJS } from 'mobx';
import { ICreateRequest, IUpdateRequest } from './interfaces';
import { Request as CreateRequest } from '../../../TypeScript/CommentsReactController.Create.request';
import { Request as UpdateRequest } from '../../../TypeScript/CommentsReactController.Update.request';
import { clientContextToKeyDescriptionAPI } from '../../api/comments/transforms';
import Debug from 'debug';
import { deleteComment } from '../../api/comments/deleteComment';
import { string } from 'yup';
const log = Debug('app:commentStore');

export default class CommentStore {
    registry = new Map<string, IComment>();
    loadedIdList: string[] = [];
    version = '1.0.0';
    isLoading = false;
    constructor() {
        makeAutoObservable(this, {}, { autoBind: true });
    }

    get activeComments() {
        return Array.from(this.registry.values()).filter(
            (c) => c.status === 'active'
        );
    }

    getCommentListByPath(path: string) {
        return this.activeComments.filter(
            (c) => this.constructPath(c) === path && c.type === 'comment'
        );
    }

    getAlertListByPath(path: string) {
        return this.activeComments.filter(
            (c) => this.constructPath(c) === path && c.type === 'alert'
        );
    }

    constructPath = (comment: IComment): string => {
        const path = comment.clientContext
            .map((item) => `${item.entityName}/${item.entityId}`)
            .join('/');
        return `/${path}`;
    };

    /**
     * Converts a URL pattern into an array of entity objects
     * @param urlPattern - The URL pattern to parse (e.g., '/bankruptcy/123/tracts/456')
     * @returns Array of objects containing entityName and entityId
     */
    constructEntityFromPath(
        urlPattern: string
    ): Array<{ entityName: string; entityId: string }> {
        // Remove leading/trailing slashes and split by slash
        const parts = urlPattern.replace(/^\/+|\/+$/g, '').split('/');

        // Validate we have pairs of entities and IDs
        if (parts.length % 2 !== 0) {
            throw new Error(
                'Invalid URL pattern: must contain matching entity names and IDs'
            );
        }

        // Create array of objects using pairs of values
        return parts.reduce(
            (
                acc: Array<{ entityName: string; entityId: string }>,
                _,
                index,
                arr
            ) => {
                if (index % 2 === 0 && index < arr.length - 1) {
                    acc.push({
                        entityName: arr[index],
                        entityId: arr[index + 1]
                    });
                }
                return acc;
            },
            []
        );
    }

    createComment = async (
        data: ICreateRequest
    ): Promise<IComment | undefined> => {
        const entityContext = this.constructEntityFromPath(data.path);
        const request: CreateRequest = {
            DomainId: data.domainId,
            ClientContext: entityContext.map(clientContextToKeyDescriptionAPI),
            Text: data.text,
            Type: data.type,
            Version: this.version
        };
        try {
            this.isLoading = true;
            const response = await commentAPI.create(request);
            if (response) {
                this.registry.set(response.id, response);
                return response;
            } else {
                console.error('Failed to create comment, no response received');
            }
        } catch (error) {
            console.error('Error creating comment: ', error);
        } finally {
            this.isLoading = false;
        }
    };

    updateComment = async (
        data: IUpdateRequest
    ): Promise<IComment | undefined> => {
        const comment = this.registry.get(data.id);
        if (!comment) {
            console.error('Comment not found for update: ', data.id);
            return;
        }
        this.isLoading = true;

        const request: UpdateRequest = {
            Id: data.id,
            Text: data.text,
            Type: data.type,
            Version: this.version
        };
        try {
            const response = await commentAPI.update(request);
            this.registry.delete(data.id);
            if (response) {
                this.registry.set(response.id, response);

                return response;
            }
            console.error('Failed to update comment, no response received');
        } catch (error) {
            console.error('Error updating comment: ', error);
        } finally {
            this.isLoading = false;
        }
    };

    deleteComment = async (id: string): Promise<void> => {
        log('Deleting comment with ID: ', id);
        try {
            const response = await deleteComment(id);
            if (response) {
                log('Comment deleted successfully: ', response);
                this.registry.delete(id);
            } else {
                console.error('Failed to delete comment, no response received');
            }
        } catch (error) {
            console.error('Error deleting comment: ', error);
        }
    };

    loadComments = async (id: string): Promise<void> => {
        // check registry first
        if (this.loadedIdList.includes(id)) {
            return; // Already loaded
        }
        this.loadedIdList.push(id);
        const list = await commentAPI.list(id);
        if (!list || list.length === 0) {
            this.registry.clear();
            return;
        }
        for (const comment of list) {
            this.registry.set(comment.id, comment);
        }
    };

    getCommentHistoryByPath = (path: string): IComment[] => {
        return Array.from(this.registry.values()).filter((comment) => {
            const commentPath = this.constructPath(comment);
            return commentPath === path; //<-- Get all comments for the path
        });
    };

    getCommentsAndAlertsByPath = (path: string): IComment[] => {
        return Array.from(this.registry.values()).filter((comment) => {
            const commentPath = this.constructPath(comment);
            return commentPath === path && comment.status === 'active'; // <-- Get only active comments for the path
        });
    };
}
