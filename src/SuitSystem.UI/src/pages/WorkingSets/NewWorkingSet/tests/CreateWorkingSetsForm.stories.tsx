import type { Meta, StoryObj } from '@storybook/react-vite';

import React from 'react';
import NewForm, { Props } from '../NewForm';
import Form from '../../../../components/Form';
import { ICreateWorkingSetData } from '../../../../app/api/user/createWorkingSet';
import { convertListItemToListOption } from '../../../../components/Form/utils';
import {
    WORKING_SETS_LOCATION_TYPES,
    WORKING_SETS_SETTINGS_TYPES,
    WORKING_SET_TYPES
} from '../../../../app/stores/userStore/defaults';
import { COUNTY_LIST } from '../../../../app/constants/COUNTY_LIST';
import { COURT_TYPES } from '../../../../app/constants/COURT_TYPE';
import Debug from 'debug';
import { defaultValues, validation } from '../validation';
const log = Debug('WorkingSetsMenu.stories.tsx');

interface ITest extends Props {
    defaultValues: ICreateWorkingSetData;
    validation: any;
}

const Template = (args: ITest) => {
    return (
        <Form.Context
            defaultValues={defaultValues}
            validation={validation}
            isModal
        >
            <NewForm
                handleSubmit={args.handleSubmit}
                workingSetType={args.workingSetType}
                settingLocationList={args.settingLocationList}
                settingTypeList={args.settingTypeList}
                getCourtsListByCountyandType={args.getCourtsListByCountyandType}
                countyList={args.countyList}
                courtTypeList={args.courtTypeList}
            />
        </Form.Context>
    );
};

const meta: Meta<typeof Template> = {
    title: 'Pages/WorkingSets/CreateWorkingSetsForm',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const DefaultForm: Story = {
    args: {
        handleSubmit: (data: ICreateWorkingSetData) => log(data),
        // TOOD move this to mocks.
        workingSetType: convertListItemToListOption(WORKING_SET_TYPES.Values),
        settingLocationList: convertListItemToListOption(
            WORKING_SETS_LOCATION_TYPES.Values
        ),
        settingTypeList: convertListItemToListOption(
            WORKING_SETS_SETTINGS_TYPES.Values
        ),
        countyList: COUNTY_LIST,
        courtTypeList: COURT_TYPES,
        getCourtsListByCountyandType: (county: string, courtType: string) =>
            Promise.resolve([
                { value: '1', label: 'Court 1' },
                { value: '2', label: 'Court 2' }
            ])
    }
};
