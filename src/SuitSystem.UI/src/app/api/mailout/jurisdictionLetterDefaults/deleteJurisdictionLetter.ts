import { deleteAPI } from '../../configuration/axiosMethodCalls';
import { JurisdictionLetterAPI } from './constants';
import { Alert } from '../../../../TypeScript/JurisdictionLetterDefaultsController.Delete.response';

export const deleteJurisdictionLetter = async (
    jurisdictionLetterId: string
): Promise<void> => {
    try {
        const response = await deleteAPI(
            `${JurisdictionLetterAPI.Delete}/${jurisdictionLetterId}`
        );
        const dataResponse: Alert = response.data;
        return;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
