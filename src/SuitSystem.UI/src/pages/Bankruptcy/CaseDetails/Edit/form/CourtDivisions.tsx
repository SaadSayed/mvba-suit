import { observer } from 'mobx-react-lite';
import { STATE_LIST } from '../../../../../app/constants/STATE_LIST';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import Form from '../../../../../components/Form';
import NavItemLink from '../../../../../components/layout/SideNav/Menu/NavItemLink';
import { IBankruptcyCase, IBankruptcyCaseFormNames } from '../../interfaces';
import { ASSET_INDICATOR_LIST } from './ASSET_INDICATOR_LIST';
import { useEffect, useState } from 'react';
import { IListOption } from '../../../../../app/interfaces/IListOption';
import { set } from 'date-fns';

const CaseDetailsForm = () => {
    const { caseDetailsStore } = useBankruptcyCaseStore();
    const { currentValues, defaultValues } = Form.useFormContext();
    const [divisions, setDivisions] = useState<IListOption[]>([]);
    // TODO: Figure out where these lists come from.
    // https://github.com/mvbalaw/mvba-suit/issues/612#issuecomment-2777102407

    useEffect(() => {
        if (currentValues.CourtState !== defaultValues.CourtState) {
            setDivisions([]); // Reset divisions when state changes
        }
    }, [currentValues.CourtState]);

    useEffect(() => {
        if (currentValues.CourtState && currentValues.CourtDistrict) {
            const fetchDivisions = async () => {
                const divisions = await caseDetailsStore.getCourtDivisionsList(
                    currentValues.CourtState,
                    currentValues.CourtDistrict
                );
                setDivisions(divisions);
            };
            fetchDivisions();
        }
    }, [currentValues.CourtDistrict, currentValues.CourtState]);

    return (
        <>

            <Form.Select<IBankruptcyCaseFormNames>
                name="CourtDivision"
                label="Court Division"
                list={divisions}
                isDisabled={!currentValues.CourtDistrict}
            />
        </>
    );
};
export default observer(CaseDetailsForm);
