import { IListOption } from '../interfaces/IListOption';

export const LITIGATION_CASE_OUTCOME: IListOption[] = [
    {
        value: 'agreedfinaljudgment',
        label: 'Agreed Final Judgment'
    },
    {
        value: 'judgmentforplaintiff',
        label: 'Judgment for Plaintiff'
    },
    {
        value: 'judgmentfordefendant',
        label: 'Judgment for Defendant'
    },
    {
        value: 'casedismissed',
        label: 'Case Dismissed'
    }
];
