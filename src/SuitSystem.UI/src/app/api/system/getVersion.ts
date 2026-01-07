import { FOOTER } from '../../../mocks/system/constants/FOOTER';
import { getAPI } from '../configuration/axiosMethodCalls';
import { ReactResponseModel } from "../../../TypeScript/MenuReactController.ShowFooter.response"
import Debug from 'debug';
import { FooterReactModel } from '../../../TypeScript/FooterReactModel';
const log = Debug('api:getVersion');

export const getVersion = async (): Promise<string> => {
    try {
        const response = await getAPI(`/MenuReact/ShowFooter`);
        log('response', response);
        const responseData: ReactResponseModel<FooterReactModel> = response.data;
        // We don't want the app to fail if the API call fails
        return responseData?.Item?.BuildInfo ?? FOOTER.BuildInfo;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
