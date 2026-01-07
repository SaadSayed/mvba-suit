import { CoPlaintiffFormData } from "./interfaces";
import * as yup from 'yup';
import Form from '../../../../components/Form';
import { validateInput, validateListOption, validateListOptionArray, validateMultiSelect } from "../../../../components/Form/validateSchema";


export const NEW_FORM_DEFAULTS: CoPlaintiffFormData = {
    Name: '',
    CoPlaintiffType: '', // IListOption
    ContactPersonName: '',
    ContactPersonTitle: '',
    Include: [], // CheckMarks
    ScheduleDisplay: 'total', // RadioButtons
    Counties: [], // Multi-Select
    PetitionLanguage: '',
    JudgmentLanguage: '',

    // AddressFormData
    CareOf: '',
    Street: '',
    City: '',
    State: '',
    ZipCode: '',
    ZipPlus: '',
}

export const validation = yup.object().shape({
    Name: validateInput('Name is required.'),
    CoPlaintiffType: validateInput('Type is required.'),
    ContactPersonName: validateInput(),
    ContactPersonTitle: validateInput(),
    Include: yup.array().of(yup.string()),
    ScheduleDisplay: validateInput('Schedule Display is required.'),
    Counties: validateListOptionArray,
    PetitionLanguage:validateInput(),
    JudgmentLanguage:validateInput('Judgment Language is required.'),
    ...Form.addressValidation,
}).required();