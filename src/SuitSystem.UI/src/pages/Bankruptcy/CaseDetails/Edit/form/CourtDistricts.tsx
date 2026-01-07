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
import { useLocation } from "react-router-dom";

const CourtDistricts = () => {
    const { caseDetailsStore } = useBankruptcyCaseStore();
    const { currentValues, defaultValues, methods } = Form.useFormContext();
    const [districts, setDistricts] = useState<IListOption[]>([]);
    const location = useLocation();
    // TODO: Figure out where these lists come from.
    // https://github.com/mvbalaw/mvba-suit/issues/612#issuecomment-2777102407

    useEffect(() => {
        if (currentValues.CourtState) {
            const fetchCourtDistricts = async () => {
                const districts = await caseDetailsStore.getCourtDistrictsList(
                    currentValues.CourtState
                );
                setDistricts(districts);
                if (
                    currentValues.CourtState !== defaultValues.CourtState &&
                    !location.pathname.includes('new')
                ) {
                    //
                    methods.setValue('CourtDistrict', ''); // Reset district selection
                    methods.setValue('CourtDivision', ''); // Reset division selection
                }
            };
            fetchCourtDistricts();
        }
    }, [currentValues.CourtState]);

    return (
        <>
            <Form.Select<IBankruptcyCaseFormNames>
                name="CourtDistrict"
                label="Court District"
                list={districts}
                isDisabled={!currentValues.CourtState}
            />
        </>
    );
};
export default observer(CourtDistricts);
