import Debug from 'debug';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { MassActionAPI } from './constants';
import { Request } from '../../../../TypeScript/MassMailController.GenerateSample.request';
import { Alert } from '../../../../TypeScript/MassMailController.GenerateSample.response';
import { IGenerateMassmailFormData } from '../../../../pages/Mailouts/WorkOrders/GenerateMassmail/interfaces';
import { IGenerateSampleLettersFormData } from '../../../../pages/Mailouts/MassAction/GenerateSampleLetters/interfaces';

const log = Debug('api:mailouts:generateSampleLetters');

export const generateSampleLetters = async (
    data: IGenerateSampleLettersFormData,
    ids: string[]
): Promise<Alert> => {
    const request: Request = {
        CalculationMonth: data.CalculationMonth,
        CalculationYear: data.CalculationYear,
        NumberOfMonths: data.NumberOfMonths,
        LetterDate: data.LetterDate ? data.LetterDate.toISOString() : '',
        CutOffDate: data.CutoffDate ? data.CutoffDate.toISOString() : '',
        DeadlineDate: data.DeadlineDate ? data.DeadlineDate.toISOString() : '',
        TaxCodeDate: data.TaxCodeDate ? data.TaxCodeDate.toISOString() : '',
        TaxCodeYear: data.TaxCodeYear,
        JurisdictionLetterDefaultIds: ids
    };
    log('request: ', request);
    try {
        const response = await postAPI(
            MassActionAPI.GenerateSampleLetters,
            request
        );
        const dataResponse: Alert = response.data;
        return dataResponse;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
