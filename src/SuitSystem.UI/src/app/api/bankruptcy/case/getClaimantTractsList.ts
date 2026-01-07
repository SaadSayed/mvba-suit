import Debug from 'debug';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { Request } from '../../../../TypeScript/BankruptcyDocumentGenerationReactController.ListClaimantTracts.request';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyDocumentGenerationReactController.ListClaimantTracts.response';

import { BankruptcyCaseAPI } from './constants';
import { IBankrtuptcyDocumentClaimantsFormData, IClaimantTract } from '../../../../pages/Bankruptcy/DocumentGeneration/SelectClaimants/interfaces';
import { ClaimantTractReactModel } from '../../../../TypeScript/ClaimantTractReactModel';
import { APIToClaimantTract } from './transforms/transforms';

const log = Debug('api:mailouts:generateSampleLetters');

export const getClaimantTractsList = async (
    data: IBankrtuptcyDocumentClaimantsFormData
): Promise<IClaimantTract[]> => {
    // https://github.com/mvbalaw/mvba-suit/issues/630#issuecomment-2877216028
    const request: Request = {
        ClaimantIds: data.Claimants,
        ClaimTypes: [] // <-- Do we need this?
    };
    log('request: ', request);
    try {
        const response = await postAPI(
            BankruptcyCaseAPI.GetClaimantTractsList,
            request
        );
        const dataResponse:  ReactResponseListModel<ClaimantTractReactModel> = response.data;
        return dataResponse.Items.map(APIToClaimantTract)

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
