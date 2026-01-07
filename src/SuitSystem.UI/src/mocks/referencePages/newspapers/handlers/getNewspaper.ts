import { http, HttpResponse } from 'msw';
import { NEWSPAPER_LIST } from '../constants/NEWSPAPER_LIST';
import { ReactResponseModel } from '../../../../TypeScript/NewspapersController.Get.response';
import { NewspaperModel } from '../../../../TypeScript/NewspaperModel';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { NewspapersAPI } from '../../../../app/api/referencePages/newspapers/constants';
type AddCommentParams = {
    id: string;
};

type Request = {};
// The JSON Mocks do not reflect the interfaces
// https://github.com/mvbalaw/mvba-suit/issues/210
export const getNewspaper = http.get<
    AddCommentParams,
    Request,
   ReactResponseModel<NewspaperModel> 
>(`${NewspapersAPI.Get}:id`, async ({ params }) => {
    const { id } = params;
    const newspaper = NEWSPAPER_LIST.Items.find(
        (newspaper) => newspaper.Id === id
    );
    const Item = newspaper ?? NEWSPAPER_LIST.Items[0];
    return HttpResponse.json({
        Item,
        Alert: {
            Text: '',
            Type: AlertType.Success
        } as Alert,
        AsyncNotifications: []
    });
});
