import Debug from 'debug';
import { observer } from 'mobx-react-lite';
import { COUNTY_LIST } from '../../../../app/constants/COUNTY_LIST';
import { CO_PLAINTIFF_SCHEDULE_DISPLAY_LIST } from '../../../../app/constants/CO_PLAINTIFF_SCHEDULE_DISPLAY_LIST';
import Form from '../../../../components/Form';
import { FormWidth } from '../../../../components/Form/interfaces';
import { INCLUDES_LIST } from './constants';
import { CoPlaintiffFormNames } from './interfaces';
import { useSuitReferenceStore } from '../../../../app/stores/suitReferenceStore/store';

const log = Debug('pages;CoPlaintiff:Edit:Form');

export const CoPlaintiffForm = ({}: {}) => {
    const { coPlaintiffStore } = useSuitReferenceStore();
    const { coPlaintiffTypeList } = coPlaintiffStore;
    log('co-plaintiff type list: ', coPlaintiffTypeList);

    return (
        <>
            <Form.TextBox name="Name" label="Name" />
            <Form.Select<CoPlaintiffFormNames>
                name="CoPlaintiffType"
                label="Type"
                list={coPlaintiffTypeList}
            />
            <Form.Spacer />
            <Form.TextBox<CoPlaintiffFormNames>
                name="ContactPersonName"
                label="Contact Person Name"
            />
            <Form.TextBox<CoPlaintiffFormNames>
                name="ContactPersonTitle"
                label="Contact Person Title"
            />
            <Form.Spacer />
            <Form.Address<CoPlaintiffFormNames> addressViewLabel={'Address'} />
            <Form.Spacer />
            <Form.CheckGroup<CoPlaintiffFormNames>
                name="Include"
                label="Include in"
                checkList={INCLUDES_LIST}
            />
            <Form.Spacer />
            <Form.RadioGroup<CoPlaintiffFormNames>
                name="ScheduleDisplay"
                label="Schedule Display"
                list={CO_PLAINTIFF_SCHEDULE_DISPLAY_LIST}
                formWidth={FormWidth.Medium}
            />
            <Form.Spacer />
            <Form.ListBuilder<CoPlaintiffFormNames>
                name="Counties"
                label="Counties"
                list={COUNTY_LIST}
                useListOption
            />
            <Form.Spacer />
            <Form.TextArea<CoPlaintiffFormNames>
                name="PetitionLanguage"
                label="Petition Language"
                formWidth={FormWidth.XXLarge}
                rows={10}
            />
            <Form.TextArea<CoPlaintiffFormNames>
                name="JudgmentLanguage"
                label="Judgment Language"
                formWidth={FormWidth.XXLarge}
                rows={10}
            />
        </>
    );
};
export default observer(CoPlaintiffForm);
