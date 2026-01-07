import { http, HttpResponse } from 'msw';

import { LIST } from '../constants/LIST';
import { CoPlaintiffTypesAPI } from '../../../../app/api/referencePages/coPlaintiffTypes/constants';

export const getCoPlaintiffTypeList = http.get(CoPlaintiffTypesAPI.List, async ({ params }) => { 
    return HttpResponse.json(LIST);
});
