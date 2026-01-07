import FormSelector from '../CreateCase';
import { Meta, StoryObj } from '@storybook/react-vite';
import { SUIT_TYPES } from '../../../../../app/stores/systemStore/defaults';
import { convertListItemToListOption } from '../../../../Form/utils';
import Debug from 'debug';
const log = Debug(
    'stories:page:CreateNewSuiteSelector:CreateNewSuiteSelector.stories'
);

const meta: Meta<typeof FormSelector> = {
    title: 'Components/Menu/SuitMenu/CreateNewSuiteSelector',
    component: FormSelector
};
export default meta;
type Story = StoryObj<typeof FormSelector>;

export const Form: Story = {
    args: {
        handleCancel: () => log('handleCancel'),
        handleSubmit: (data: any) => log('handleSubmit', data),
        suitTypeList: convertListItemToListOption(SUIT_TYPES.Values)
    }
};
