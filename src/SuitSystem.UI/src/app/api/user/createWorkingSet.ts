import Debug from 'debug';
import { Request as NormalRequest } from '../../../TypeScript/WorkingSetsController.CreateNormalWorkingSet.request';
import { WorkingSetSavedResult } from '../../../TypeScript/WorkingSetsController.CreateNormalWorkingSet.response';
import { Request as SaleRequest } from '../../../TypeScript/WorkingSetsController.CreateSaleWorkingSet.request';
import { Request as SettingRequest } from '../../../TypeScript/WorkingSetsController.CreateSettingWorkingSet.request';
import { createNormalWorkingSet } from './createNormalWorkingSet';
import { createSaleWorkingSet } from './createSaleWorkingSet';
import { createSettingWorkingSet } from './createSettingWorkingSet';

const log = Debug('api:user:createNoramlWorkingSet');

export enum WorkingSetType {
    Normal = 'normal',
    Setting = 'setting',
    Sale = 'sale'
}

export interface ICreateWorkingSetData {
    Name: string;
    SelectedWorkingSetType: WorkingSetType;
    SelectedSettingType?: string | null;
    SaleDate?: Date | null;
    SettingDate?: Date | null;
    SettingTime?: string;
    SelectedCounty?: string | null;
    SelectedCourtType?: string | null;
    SelectedCourtNumber?: string | null ;
    SelectedSettingLocation?: string | null;
    OtherLocation?: string;
}

/**
 * Create Working Set
 * @param data \
 */
export const createWorkingSet = async (
    data: ICreateWorkingSetData
): Promise<WorkingSetSavedResult> => {
    log("createWorkingSet", data);

    switch (data.SelectedWorkingSetType) {
        case WorkingSetType.Setting: {
            const settingData = {
                Name: data.Name,
                 // eslint-disable-next-line
                SettingDate: data.SettingDate ? data.SettingDate.toISOString() : null,
                SelectedSettingType: data.SelectedSettingType,
                SettingTime: data.SettingTime,
                SelectedCounty: data.SelectedCounty,
                CourtType: data.SelectedCourtType,
                CourtNumber: data.SelectedCourtNumber,
                SelectedSettingLocation: data.SelectedSettingLocation,
                OtherLocation: data.OtherLocation,
            } as SettingRequest;
            return await createSettingWorkingSet(settingData);
        }
        case WorkingSetType.Sale: {
            const saleData = {
                Name: data.Name,
                // eslint-disable-next-line
                SaleDate: data.SaleDate ? data.SaleDate.toISOString() : null,
                SelectedCounty: data.SelectedCounty,
            } as SaleRequest;
            return  await createSaleWorkingSet(saleData);
        }
        default: {
            const normalData: NormalRequest = {
                Name: data.Name
            }
            return await createNormalWorkingSet(normalData);
        }
    }
};
