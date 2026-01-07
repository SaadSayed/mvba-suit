import { MenuItem } from '@fluentui/react-components';
import Debug from 'debug';
import { observer } from 'mobx-react-lite';
import * as yup from 'yup';
import Dialog from '../../../../Dialog';
import Form from '../../../../Form';
import FormSelector from './FormSelector';
import { NewIcon } from '../../../../icons/NewIcon';
import NavItemLink from '../../../SideNav/Menu/NavItemLink';
import NavItem from '../../../SideNav/Menu/NavItem';
const log = Debug('app:layout:Menu:SuitMenu:CreateCase');
export const SUIT_TYPE = 'SelectedSuitType';

const validationSchema = yup.object().shape({
    [SUIT_TYPE]: yup.string().nullable().required('A suit type is required')
}).required();
interface IFormData extends yup.InferType<typeof validationSchema> {}

const CreateCase = () => {
    const defaultValues = {
        [SUIT_TYPE]: ''
    };

    const handleSubmit = (data: IFormData) => {
        const url = `/#/case/${data.SelectedSuitType}/new`;
        log('redirect to: ', url);
        window.location.href = url;
    };

    return (
        <>
         <Form.Context<IFormData>
            defaultValues={defaultValues}
            validation={validationSchema}
            isModal   
        >
            <Dialog
                title={'Create Case For'}
                button={<NavItem
                >
                    Create Case
                </NavItem>}
                content={<FormSelector/> } 
                actions={<Form.ButtonContainer>
                    <Form.SaveButton
                        onSubmit={handleSubmit}
                        text="Create"
                        icon={<NewIcon />}
                    />
                </Form.ButtonContainer>}
              />
            </Form.Context>

        </>
    );
};
export default observer(CreateCase);
