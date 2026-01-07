import { Request } from '../../../../TypeScript/LetterTemplatesController.SetIsActive.request';
import { ILetterTemplate } from '../../../../pages/Mailouts/LetterTemplates/LetterTemplate/interfaces';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { LetterTemplatesAPI } from './constants';
import { ILetterTemplateListItem } from '../../../../pages/Mailouts/LetterTemplates/List/interfaces';

export const setIsActive = async ({
    id,
   isActive,
   letter
}: {
    id: string,
    isActive:boolean,
    letter: ILetterTemplateListItem | ILetterTemplate
}): Promise<ILetterTemplateListItem | ILetterTemplate> => { 

    const request: Request = {
        IsActive: isActive,
        Id: id
    }
    try {
        await putAPI(LetterTemplatesAPI.SetIsActive, request);
        return {
            ...letter,
            status: isActive ? 'Active' : 'Inactive',
        }

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
