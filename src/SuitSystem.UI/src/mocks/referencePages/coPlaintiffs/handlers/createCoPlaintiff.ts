import { http, HttpResponse } from 'msw';
import { Request } from '../../../../TypeScript/CoPlaintiffsController.Create.request';
import { ReactResponseModel } from '../../../../TypeScript/CoPlaintiffsController.Create.response';
import { CommonCoPlaintiffModel } from '../../../../TypeScript/CommonCoPlaintiffModel';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';
import { CoPlaintiffsAPI } from '../../../../app/api/referencePages/coPlaintiffs/constants';
import { COPLAINTIFF } from '../constants/COPLAINTIFF';
import { typeguardAddress } from '../../../utils/typeguardAddress';

type Params = {
    id: string;
};

export const createCoPlaintff = http.put<
    Params,
    Request,
    ReactResponseModel<CommonCoPlaintiffModel> // <--  Issue #504
>(CoPlaintiffsAPI.Create, async ({ params, request }) => {
    const { id } = params;
    const req: Request = await request.json();

    const Item = {
         ...COPLAINTIFF.Item,
        Id: `test-${Math.random() * 1000}`,
         Address: typeguardAddress(req.Address),
        CoPlaintiffTypeId:req.CoPlaintiffTypeId,
        ContactPersonName: req.ContactPersonName ?? '',
        ContactPersonTitle: req.ContactPersonName ?? '',
        CountyKeys: req.CountyKeys,
        IncludeInJudgment: req.IncludeInJudgment,
        IncludeInLetters: req.IncludeInLetters,
        IncludeInPetition: req.IncludeInPetition,
        JudgmentLanguage: req.JudgmentLanguage ?? '',
        Name: req.Name,
        PetitionLanguage: req.PetitionLanguage ?? '',
        ScheduleDisplayType: req.ScheduleDisplayType,
        CanDownloadLabel: true,
    };

    return HttpResponse.json({
        Item,
        Alert: {
            Text: 'Co-Plaintiff Updated',
            Type: AlertType.Success
        } as Alert,
        AsyncNotifications: []
    });
});
