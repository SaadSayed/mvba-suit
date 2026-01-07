import { useStore } from '../../../app/stores/store';

import Form from '../../../components/Form';
import ViewCard from '../../../components/ViewCard';
import NewForm from './NewForm';
import { defaultValues, validation } from './validation';
import { ICreateWorkingSetData } from '../../../app/api/user/createWorkingSet';
import { useNavigate } from "react-router-dom";
import { IWorkingSetData } from './interfaces';

const Page = () => {
    const { userStore, commonStore } = useStore();
    const {
        workingSetSettingLocationTypeList,
        workingSetTypesList,
        workingSetSettingTypeList,
        createNewWorkingSet
    } = userStore;
    const { countyList, courtTypeList, getCourtsListByCountyandType } =
        commonStore;

    const navigate = useNavigate();

    const handleSubmit = (data: ICreateWorkingSetData) => {
        createNewWorkingSet(data);
        navigate('/working-sets/change-active-working-set');
    };
    return (
        <>
            <ViewCard title={'Create New Working Set'} description="" isForm>
                <Form.Context<IWorkingSetData>
                    validation={validation}
                    defaultValues={defaultValues}
                >
                    <NewForm
                        handleSubmit={handleSubmit}
                        workingSetType={workingSetTypesList}
                        settingLocationList={workingSetSettingLocationTypeList}
                        settingTypeList={workingSetSettingTypeList}
                        countyList={countyList}
                        courtTypeList={courtTypeList}
                        getCourtsListByCountyandType={
                            getCourtsListByCountyandType
                        }
                    />
                </Form.Context>
            </ViewCard>
        </>
    );
};
export default Page;
