import { observer } from 'mobx-react-lite';
import { STATE_LIST } from '../../../../../app/constants/STATE_LIST';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import Form from '../../../../../components/Form';
import NavItemLink from '../../../../../components/layout/SideNav/Menu/NavItemLink';
import { IBankruptcyCaseFormNames } from '../../interfaces';
import { ASSET_INDICATOR_LIST } from './ASSET_INDICATOR_LIST';
import CourtDivisions from './CourtDivisions';
import CourtDistricts from './CourtDistricts';

const CaseDetailsForm = () => {
    const { caseDetailsStore, mvbaAttorneyStore } = useBankruptcyCaseStore();
    return (
        <>
            <Form.Input<IBankruptcyCaseFormNames>
                name="CaseNumber"
                label="Case Number"
            />
            <Form.Select<IBankruptcyCaseFormNames>
                name="CourtState"
                label="Court State"
                list={STATE_LIST}
            />
            <CourtDistricts />
            <CourtDivisions />
            <Form.DatePicker<IBankruptcyCaseFormNames>
                name="DateFiled"
                label="Date Filed"
            />
            <Form.Select<IBankruptcyCaseFormNames>
                name="Chapter"
                label="Chapter"
                list={caseDetailsStore.chapterTypes}
            />
            <Form.Input<IBankruptcyCaseFormNames> name="Judge" label="Judge" />
            <Form.Select<IBankruptcyCaseFormNames>
                name="SigningAttorney"
                label="Signing Attorney"
                list={mvbaAttorneyStore.attorneyListOptions}
            />
            <Form.Select<IBankruptcyCaseFormNames>
                name="AssetIndicator"
                label="Asset Indicator"
                list={ASSET_INDICATOR_LIST}
            />
            <Form.DatePicker<IBankruptcyCaseFormNames>
                name="ConversionDate"
                label="Conversion Date"
            />
            <Form.Select<IBankruptcyCaseFormNames>
                name="Status"
                label="Status"
                list={caseDetailsStore.statusTypes}
            />
            <Form.DatePicker<IBankruptcyCaseFormNames>
                name="StatusDate"
                label="Status Date"
            />
            <Form.TextArea<IBankruptcyCaseFormNames>
                name="CaseAlert"
                label="Case Alert"
            />
        </>
    );
};
export default observer(CaseDetailsForm);
