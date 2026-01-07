import * as yup from 'yup';
import { IHoldEditForm } from './interfaces';
import { IHold } from '../../../../../app/interfaces/IHold';
import { validateInput } from '../../../../../components/Form/validateSchema';

export const validation = yup.object().shape({
    Name: validateInput('Name is required.'),
    Description: validateInput(),
    HoldCode:validateInput(),
    Priority: yup.number().nullable().typeError('Priority must be a number.'),
    ReportingOnly: yup.boolean().required(),
    IsDataload: yup.boolean().required(),
}).required();

export const defaultValues: IHoldEditForm = {
    Name: '',
    Description: '',
    HoldCode: '',
    Priority: null,
    ReportingOnly: false,
    IsDataload: false,
}

export function getDefaults(hold: IHold): IHoldEditForm {
    return {
        Name: hold.name,
        Description: hold.description,
        HoldCode: hold.holdCode,
        Priority: hold.priority ?? '',
        ReportingOnly: hold.reportingOnly ?? false,
        IsDataload: hold.isDataload ?? false,
    }
}