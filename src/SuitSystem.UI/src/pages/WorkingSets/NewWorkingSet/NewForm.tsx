import Debug from 'debug';
import React from 'react';
import Form from '../../../components/Form';
import useGlobalFormContext from '../../../hooks/useFormContext';
import {
    ICreateWorkingSetData,
    WorkingSetType
} from '../../../app/api/user/createWorkingSet';
import { IListOption } from '../../../app/interfaces/IListOption';
import {
    COUNTY,
    COURT_NUMBER,
    COURT_TYPE,
    NAME,
    OTHER_LOCATION,
    SALE_DATE,
    SETTING_DATE,
    SETTING_LOCATION,
    SETTING_TIME,
    SETTING_TYPE,
    WORKING_SET_TYPE
} from './validation';
import { IWorkingSetData } from './interfaces';
const log = Debug('app/layout/menu/WokingSetsMenu/NewWorkingSet/Form.tsx');

export interface Props {
    handleSubmit: (data: ICreateWorkingSetData) => void;
    workingSetType: IListOption[];
    settingTypeList: IListOption[];
    settingLocationList: IListOption[];
    countyList: IListOption[];
    courtTypeList: IListOption[];
    getCourtsListByCountyandType: (
        county: string,
        courtType: string
    ) => Promise<IListOption[]>;
}

const NewForm = ({
    handleSubmit,
    workingSetType,
    settingTypeList,
    settingLocationList,
    countyList,
    courtTypeList,
    getCourtsListByCountyandType
}: Props) => {
    const [settingType, setSettingType] = React.useState<string | null>(
        'normal'
    );
    const [locationType, setLocationType] = React.useState<string | null>(null);
    const [courtType, setCourtType] = React.useState<string | null>(null);
    const [county, setCounty] = React.useState<string | null>(null);
    const [courtList, setCourtList] = React.useState<IListOption[]>([]);
    const [isDisabled, setCourtNumberDisable] = React.useState(true);

    const { currentValues } = useGlobalFormContext();

    React.useEffect(() => {
        log('watching', currentValues);

        // Watch for setting type changes
        if (
            currentValues[WORKING_SET_TYPE] === WorkingSetType.Setting &&
            settingType !== WorkingSetType.Setting
        ) {
            log('working set setting');
            setSettingType(WorkingSetType.Setting);

            // TOOD clear the fields that are not needed.
        } else if (
            currentValues[WORKING_SET_TYPE] === WorkingSetType.Sale &&
            settingType !== WorkingSetType.Sale
        ) {
            log('working set sale');
            setSettingType(WorkingSetType.Sale);
        } else if (
            currentValues[WORKING_SET_TYPE] === WorkingSetType.Normal &&
            settingType !== WorkingSetType.Normal
        ) {
            log('working set normal');
            setSettingType(WorkingSetType.Normal);
        } else if (
            currentValues[WORKING_SET_TYPE] === null &&
            settingType !== null
        ) {
            setSettingType(null);
            setLocationType(null);
            log('working set null');
        }

        // Watch for location type changes
        if (
            currentValues[SETTING_LOCATION] === 'otherlocation' &&
            locationType !== 'otherlocation'
        ) {
            setLocationType('otherlocation');
        } else if (
            currentValues[SETTING_LOCATION] === 'individualcourt' &&
            locationType !== 'individualcourt'
        ) {
            setLocationType('individualcourt');
        } else if (
            currentValues[SETTING_LOCATION] === null &&
            locationType !== null
        ) {
            setLocationType(null);
        }

        // Watch for County and Court Type changes.
        // We need update the court number list before we update teh courty and county types to avoid infinite loops in case of a null response
        if (
            currentValues[COUNTY] &&
            currentValues[COURT_TYPE] &&
            (currentValues[COUNTY] !== county ||
                currentValues[COURT_TYPE] !== courtType)
        ) {
            setCourtNumberDisable(false);
            log('fetch court list county: ', currentValues[COUNTY]);

            const fetchData = async () => {
                const courtListResponse = await getCourtsListByCountyandType(
                    currentValues[COUNTY],
                    currentValues[COURT_TYPE]
                );

                log('options', courtListResponse);
                setCourtList(courtListResponse);
            };
            fetchData();
        }

        // Watch for county changes
        if (currentValues[COUNTY] && currentValues[COUNTY] !== county) {
            setCounty(currentValues[COUNTY]);
        } else if (currentValues[COUNTY] === null && county !== null) {
            setCounty(null);
        }

        if (
            currentValues[COURT_TYPE] &&
            currentValues[COURT_TYPE] !== courtType
        ) {
            setCourtType(currentValues[COURT_TYPE]);
        } else if (currentValues[COURT_TYPE] === null && courtType !== null) {
            setCourtType(null);
        }
    }, [currentValues]);

    const formatAndSubmit = (data: IWorkingSetData) => {
        const request: ICreateWorkingSetData = {
            Name: data.Name,
            SelectedWorkingSetType: data.SelectedWorkingSetType as WorkingSetType
        };

        if (settingType === WorkingSetType.Sale) {
            request.SaleDate = data.SaleDate;
            request.SelectedCounty = data.SelectedCounty?.value ?? '';
        } else if (settingType === WorkingSetType.Setting) {
            request.SettingDate = data.SettingDate;
            request.SelectedSettingType = data.SelectedSettingType?.value ?? '';
            request.SettingTime = data.SettingTime;
            request.SelectedCounty = data.SelectedCounty?.value ?? '';
            request.SelectedCourtType = data.SelectedCourtType?.value ?? '';
            request.SelectedCourtNumber =
                data.SelectedCourtNumber?.value?? null;
            request.SelectedSettingLocation =
                data.SelectedSettingLocation?.value ?? '';
            request.OtherLocation = data.OtherLocation;
        }
        handleSubmit(request);
    };
    log('currentValues', currentValues);

    return (
        <>
            {' '}
            <Form.InputContainer>
                {/* Name and Working Set Type are required */}
                <Form.TextBox
                    id="addNewWorkingSetName"
                    name={NAME}
                    label="Name"
                />
                <Form.Select
                    id="addNewWorkingSetType"
                    name={WORKING_SET_TYPE}
                    label="Working Set Type"
                    list={workingSetType}
                />

                {/* Hide Date unless Working Set Type === Sale */}
                {settingType === WorkingSetType.Sale && (
                    <Form.DatePicker
                        id="addNewWorkingSaleDate"
                        name={SALE_DATE}
                        label="Sale Date"
                    />
                )}

                {/* Setting Type unless Working Set Type === Setting */}
                {settingType === WorkingSetType.Setting && (
                    <>
                        <Form.Select
                            id="addNewWorkingSettingType"
                            name={SETTING_TYPE}
                            label="Setting Type"
                            list={settingTypeList}
                        />
                        <Form.DatePicker
                            id="addNewWorkingSettingDate"
                            name={SETTING_DATE}
                            label="Setting Date"
                        />
                        <Form.TextBox
                            id="addNewWorkingSettingTime"
                            name={SETTING_TIME}
                            label="Setting Time"
                        />
                    </>
                )}

                {/* Hide if working set type === Normal */}
                {settingType !== WorkingSetType.Normal && settingType && (
                    <Form.Select
                        id="addNewWorkingCounty"
                        name={COUNTY}
                        label="County"
                        list={countyList}
                    />
                )}

                {/* Hide unless working set type === Setting */}
                {settingType === WorkingSetType.Setting && (
                    <Form.Select
                        id="addNewWorkingSettingLocation"
                        name={SETTING_LOCATION}
                        label="Setting Location"
                        list={settingLocationList}
                    />
                )}

                {/* Hide unless setting location === other location */}
                {locationType === 'otherlocation' && (
                    <Form.TextBox
                        id="addNewWorkingOtherLocation"
                        name={OTHER_LOCATION}
                        label="Other Location"
                    />
                )}

                {/* Hide unless setting location  === individual Court */}
                {locationType === 'individualcourt' && (
                    <>
                        <Form.Select
                            id="addNewWorkingCourtType"
                            name={COURT_TYPE}
                            label="Court Type"
                            list={courtTypeList}
                        />
                        <Form.Select
                            id="addNewWorkingCourtNumber"
                            name={COURT_NUMBER}
                            label="Court Number"
                            list={courtList}
                            isDisabled={isDisabled}
                        />
                    </>
                )}
            </Form.InputContainer>
            <Form.ButtonContainer>
                <Form.SaveButton text="Add" onSubmit={formatAndSubmit} />
                <Form.ResetButton />
            </Form.ButtonContainer>
        </>
    );
};
export default NewForm;
