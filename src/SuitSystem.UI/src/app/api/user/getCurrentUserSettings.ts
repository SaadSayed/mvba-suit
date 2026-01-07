import { ReactResponseModel } from '../../../TypeScript/ListsController.GetCurrentUserSettings.response';
import { UserSettings } from '../../../TypeScript/UserSettings';
import { IUserSettings } from '../../stores/userStore/interfaces';
import { APIKeyAndDescriptionToListOption } from '../../utilities/listOption/APIKeyAndDescriptionToListOption';
import { getAPI } from '../configuration/axiosMethodCalls';

export const getCurrentUserSettings = async (): Promise<IUserSettings> => {
    try {
        const response = await getAPI(`Lists/GetCurrentUserSettings`);
        const responseData: ReactResponseModel<UserSettings> =  response.data;
        const settings = responseData?.Item;
        return {
            loginName: settings?.LoginName ?? '',
            userId: settings?.UserId ?? '',
            userDisplayName: settings?.UserDisplayName ?? '',
            defaultBatch: APIKeyAndDescriptionToListOption(settings?.DefaultBatch),
            defaultWorkingSet: APIKeyAndDescriptionToListOption(settings?.DefaultWorkingSet),
            lastUpdated: new Date()
        }

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
