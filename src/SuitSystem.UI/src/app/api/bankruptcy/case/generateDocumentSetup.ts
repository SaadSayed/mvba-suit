

import Debug from 'debug';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { Alert } from '../../../../TypeScript/MassMailController.GenerateSample.response';
import {ReactResponseModel } from '../../../../TypeScript/BankruptcyDocumentGenerationReactController.GetSetup.response';
import { BankruptcyCaseAPI } from './constants';
import { BankruptcyDocumentGenerationSetupReactModel } from '../../../../TypeScript/BankruptcyDocumentGenerationSetupReactModel';
import { IListOption } from '../../../interfaces/IListOption';
import { APIKeyAndDescriptionToListOption } from '../../../utilities/listOption/APIKeyAndDescriptionToListOption';
import { APIToDocumentType } from './transforms/transforms';

const log = Debug('api:mailouts:generateSampleLetters');

export interface IDocumentType {
    id: string; // Key;
    name: string; // Name
    categoryId: string; // CategoryKey
    displayOrder: number; // DisplayOrder
}

export interface IGenerateDocumentLists {
    documentTypes: IDocumentType[];
    documentCategories: IListOption[];
}

export const generateDocumentSetup = async (
): Promise<IGenerateDocumentLists> => {
    try {
        const response = await getAPI(
            BankruptcyCaseAPI.GenerateDocumentSetup,
        );
        const dataResponse: ReactResponseModel<BankruptcyDocumentGenerationSetupReactModel>  = response.data;
        if (!dataResponse.Item) {
            return {
                documentTypes: [],
                documentCategories: [],
            }
        }
        return {
            documentTypes: dataResponse.Item.DocumentTypes.map(APIToDocumentType),
            documentCategories: dataResponse.Item.DocumentCategories.map(APIKeyAndDescriptionToListOption),
        };

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
