import { HISTORY_LIST } from './constants';
import { filterEventTypes } from '../filterEventTypes';
import { describe, it, expect } from 'vitest';

import { BankruptcyCaseEventFilterType, BankruptcyCaseEventType } from '../../../../../pages/Bankruptcy/CaseHistory/interface';
import { APIToBankruptcyEventHistory } from '../../../../api/bankruptcy/caseHistory/transforms';

// tell vitest to use jsdom for this file
// @vitest-environment jsdom

describe('CaseHistoryStore - Event Type Filter', () => {
    const mockList = HISTORY_LIST.map(APIToBankruptcyEventHistory);

    it('should return all items when no filter is applied', () => {
        const result = filterEventTypes([], mockList);
        expect(result.length).toBe(mockList.length);
    });
    it('should filter by Case Status', () => {
        const result = filterEventTypes(
            [BankruptcyCaseEventFilterType.CaseStatus],
            mockList
        );
        const expectedTypes = new Set([
            BankruptcyCaseEventType.CaseRemoved,
            BankruptcyCaseEventType.ChapterChanged,
            BankruptcyCaseEventType.StatusChanged
        ]);
        expect(result.every((item) => expectedTypes.has(item.eventCategory.value as BankruptcyCaseEventType))).toBe(true);
    });
    it('should filter by Claimants', () => {
        const result = filterEventTypes(
            [BankruptcyCaseEventFilterType.Claimants],
            mockList
        );
        const expectedTypes = new Set([
            BankruptcyCaseEventType.ClaimantEvent
        ]);
        expect(result.every((item) => expectedTypes.has(item.eventCategory.value as BankruptcyCaseEventType))).toBe(true);
    });
    it('should filter by Comments', () => {
        const result = filterEventTypes(
            [BankruptcyCaseEventFilterType.Comments],
            mockList
        );
        const expectedTypes = new Set([
            BankruptcyCaseEventType.Comment
        ]);
        expect(result.every((item) => expectedTypes.has(item.eventCategory.value as BankruptcyCaseEventType))).toBe(true);
    });
    it('should filter by Documents', () => {
        const result = filterEventTypes(
            [BankruptcyCaseEventFilterType.Documents],
            mockList
        );
        const expectedTypes = new Set([
            BankruptcyCaseEventType.DocumentCreated
        ]);
        expect(result.every((item) => expectedTypes.has(item.eventCategory.value as BankruptcyCaseEventType))).toBe(true);
    });
    it('should filter by Files', () => {
        const result = filterEventTypes(
            [BankruptcyCaseEventFilterType.Files],
            mockList
        );
        const expectedTypes = new Set([
            BankruptcyCaseEventType.FileDelete,
            BankruptcyCaseEventType.FileEdit,
            BankruptcyCaseEventType.FileUpload
        ]);
        expect(result.every((item) => expectedTypes.has(item.eventCategory.value as BankruptcyCaseEventType))).toBe(true);
    });
    it('should filter by Accounts & Tracts', () => {
        const result = filterEventTypes(
            [BankruptcyCaseEventFilterType.AccountsTracts],
            mockList
        );
        const expectedTypes = new Set([
            BankruptcyCaseEventType.PropertyAdded,
            BankruptcyCaseEventType.PropertyDeactivated,
            BankruptcyCaseEventType.PropertyReactivated,
            BankruptcyCaseEventType.PropertyRemoved,
            BankruptcyCaseEventType.TractAdded,
            BankruptcyCaseEventType.TractDeactivated,
            BankruptcyCaseEventType.TractReactivated,
            BankruptcyCaseEventType.TractRemoved
        ]);
        expect(result.every((item) => expectedTypes.has(item.eventCategory.value as BankruptcyCaseEventType))).toBe(true);
    });
    it('should filter by Linked Suits', () => {
        const result = filterEventTypes(
            [BankruptcyCaseEventFilterType.LinkedSuits],
            mockList
        );
        const expectedTypes = new Set([
            BankruptcyCaseEventType.SuitFlagRemoved,
            BankruptcyCaseEventType.SuitFlagged,
            BankruptcyCaseEventType.SuitsSearched
        ]);
        expect(result.every((item) => expectedTypes.has(item.eventCategory.value as BankruptcyCaseEventType))).toBe(true);
    });
    it('should filter by multiple categories', () => {
        const result = filterEventTypes(
            [
                BankruptcyCaseEventFilterType.Comments,
                BankruptcyCaseEventFilterType.Files
            ],
            mockList
        );
        const expectedTypes = new Set([
            BankruptcyCaseEventType.Comment,
            BankruptcyCaseEventType.FileDelete,
            BankruptcyCaseEventType.FileEdit,
            BankruptcyCaseEventType.FileUpload
        ]);
        expect(result.every((item) => expectedTypes.has(item.eventCategory.value as BankruptcyCaseEventType))).toBe(true);
    });
});
