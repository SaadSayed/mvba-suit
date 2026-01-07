import { listOption, validateDate, validateInput, validateListOption, validateSelect } from '../../../components/Form/validateSchema';
import * as yup from 'yup';
import { IWorkingSetData, IWorkingSetsNames } from './interfaces';
import { ListModel } from '../../../TypeScript/ListsController.GetWorkOrderStatuses.response';
import { IListOption } from '../../../app/interfaces/IListOption';

export const NAME: IWorkingSetsNames = 'Name';
export const WORKING_SET_TYPE: IWorkingSetsNames = 'SelectedWorkingSetType';
export const SETTING_TYPE: IWorkingSetsNames = 'SelectedSettingType';
export const SALE_DATE: IWorkingSetsNames = 'SaleDate';
export const SETTING_DATE: IWorkingSetsNames = 'SettingDate';
export const SETTING_TIME: IWorkingSetsNames = 'SettingTime';
export const COUNTY: IWorkingSetsNames = 'SelectedCounty';
export const COURT_TYPE: IWorkingSetsNames = 'SelectedCourtType';
export const COURT_NUMBER: IWorkingSetsNames = 'SelectedCourtNumber'; // API call based on County and Courty Type
export const SETTING_LOCATION: IWorkingSetsNames = 'SelectedSettingLocation';
export const OTHER_LOCATION: IWorkingSetsNames = 'OtherLocation';

/**
 * Fix Validation 
 * issue 480 
 * https://github.com/mvbalaw/mvba-suit/issues/480
 */
export const validation = yup.object({
    Name: validateInput('Name is required'),
    SelectedWorkingSetType: validateSelect('Working Set Type is required'),
    SelectedSettingType: yup.object(listOption).nullable(),
    SaleDate: validateDate().when('SelectedSettingType', {
        is: (val: IListOption) => val?.value === 'sale',
        then: (schema) => schema.required('Sale Date is required'),
        otherwise: (schema) => schema
    }),
    SettingDate: validateDate(),
    SettingTime: validateInput(),
    SelectedCounty: validateListOption,
    SelectedCourtType: validateListOption,
    SelectedCourtNumber: validateListOption,
    SelectedSettingLocation: validateListOption,
    OtherLocation: validateInput(),
}).required();

export const defaultValues: IWorkingSetData = {
    Name: '',
    SelectedWorkingSetType:  "normal",
    SelectedSettingType: null,
    SaleDate: null,
    SettingDate: null,
    SettingTime: '',
    SelectedCounty: null,
    SelectedCourtType: null,
    SelectedCourtNumber: null,
    SelectedSettingLocation: null,
    OtherLocation: '',
};