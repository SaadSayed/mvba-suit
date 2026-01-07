import { describe, it, expect } from 'vitest';
import { validateWorkOrderTemplate } from '../validation';
import { IWorkOrder } from '../interface';
import { TEMPLATE_FORM_1 } from '../../../../../mocks/mailouts/constants/workOrders/TEMPLATE_FORM_1';
import { APIToWorkOrderTemplate } from '../../../../../app/api/mailout/workOrders/transforms/APIToWorkOrderTemplate';
import { OptionIncludeExcludeOnly } from '../../../../../app/interfaces/options';

const EXCLUDE_OPTION = {
    label: 'Exclude',
    value: OptionIncludeExcludeOnly.Exclude
};

describe('Work Order Template Validation', () => {
    const mock = APIToWorkOrderTemplate(TEMPLATE_FORM_1.Item);

    it('should return false for an undefined object', () => {
        const result = validateWorkOrderTemplate(undefined);
        expect(result).toEqual(false);
    });

    it('should return true for a valid object', () => {
        const workOrderTemplate = {
            ...mock,
            ...{
                payName: 'Test Letter',
                calculationMonth: 'January',
                numberOfMonths: '1',
                letterDate: new Date(),
                cutoffDate: new Date(),
                deadlineDate: new Date(),
                returns: EXCLUDE_OPTION,
                filterBySubjurisdiction: EXCLUDE_OPTION
            }
        };

        const result = validateWorkOrderTemplate(workOrderTemplate);
        expect(result).toEqual(true);
    });

    it('should retun false with a missing pay name', () => {
        const workOrderTemplate = {
            ...mock,
            ...{
                payName: '',
                calculationMonth: 'January',
                numberOfMonths: '1',
                letterDate: new Date(),
                cutoffDate: new Date(),
                deadlineDate: new Date(),
                returns: EXCLUDE_OPTION,
                filterBySubjurisdiction: EXCLUDE_OPTION
            }
        };

        const result = validateWorkOrderTemplate(workOrderTemplate);
        expect(result).toEqual(false);
    });

    it('should return false with a missing calculation month', () => {
        const workOrderTemplate = {
            ...mock,
            ...{
                payName: 'Test Letter',
                calculationMonth: '',
                numberOfMonths: '1',
                letterDate: new Date(),
                cutoffDate: new Date(),
                deadlineDate: new Date(),
                returns: EXCLUDE_OPTION,
                filterBySubjurisdiction: EXCLUDE_OPTION
            }
        };

        const result = validateWorkOrderTemplate(workOrderTemplate);
        expect(result).toEqual(false);
    });

    it('should return false with a missing number of months', () => {
        const workOrderTemplate = {
            ...mock,
            ...{
                payName: 'Test Letter',
                calculationMonth: 'January',
                numberOfMonths: '',
                letterDate: new Date(),
                cutoffDate: new Date(),
                deadlineDate: new Date(),
                returns: EXCLUDE_OPTION,
                filterBySubjurisdiction: EXCLUDE_OPTION
            }
        };

        const result = validateWorkOrderTemplate(workOrderTemplate);
        expect(result).toEqual(false);
    });

    it('should return false with a missing letter date', () => {
        const workOrderTemplate = {
            ...mock,
            ...{
                payName: 'Test Letter',
                calculationMonth: 'January',
                numberOfMonths: '1',
                letterDate: null,
                cutoffDate: new Date(),
                deadlineDate: new Date(),
                returns: EXCLUDE_OPTION,
                filterBySubjurisdiction: EXCLUDE_OPTION
            }
        };

        const result = validateWorkOrderTemplate(workOrderTemplate);
        expect(result).toEqual(false);
    });

    it('should return false with a missing cutoff date', () => {
        const workOrderTemplate = {
            ...mock,
            ...{
                payName: 'Test Letter',
                calculationMonth: 'January',
                numberOfMonths: '1',
                letterDate: new Date(),
                cutoffDate: null,
                deadlineDate: new Date(),
                returns: EXCLUDE_OPTION,
                filterBySubjurisdiction: EXCLUDE_OPTION
            }
        };

        const result = validateWorkOrderTemplate(workOrderTemplate);
        expect(result).toEqual(false);
    });

    it('should return false with a missing deadline date', () => {
        const workOrderTemplate = {
            ...mock,
            ...{
                payName: 'Test Letter',
                calculationMonth: 'January',
                numberOfMonths: '1',
                letterDate: new Date(),
                cutoffDate: new Date(),
                deadlineDate: null,
                returns: EXCLUDE_OPTION,
                filterBySubjurisdiction: EXCLUDE_OPTION
            }
        };

        const result = validateWorkOrderTemplate(
            workOrderTemplate as unknown as IWorkOrder
        );
        expect(result).toEqual(false);
    });

    it('should return false with a missing returns', () => {
        const workOrderTemplate = {
            ...mock,
            ...{
                payName: 'Test Letter',
                calculationMonth: 'January',
                numberOfMonths: '1',
                letterDate: new Date(),
                cutoffDate: new Date(),
                deadlineDate: new Date(),
                returns: { label: '', value: '' },
                filterBySubjurisdiction: EXCLUDE_OPTION
            }
        };

        const result = validateWorkOrderTemplate(
            workOrderTemplate as unknown as IWorkOrder
        );
        expect(result).toEqual(false);
    });

    it('should return false with a missing filter by subjurisdiction', () => {
        const workOrderTemplate = {
            ...mock,
            ...{
                payName: 'Test Letter',
                calculationMonth: 'January',
                numberOfMonths: '1',
                letterDate: new Date(),
                cutoffDate: new Date(),
                deadlineDate: new Date(),
                returns: EXCLUDE_OPTION,
                filterBySubjurisdiction: ''
            }
        };

        const result = validateWorkOrderTemplate(
            workOrderTemplate as unknown as IWorkOrder
        );
        expect(result).toEqual(false);
    });
});
