import { IListOption } from '../../../../app/interfaces/IListOption';

/**
 * Are these lists user editable?
 * If so, they should be stored in the database and fetched from the API
 * https://github.com/mvbalaw/mvba-suit/issues/582#issuecomment-2711560456
 */
export const SERVICE_TYPE_LIST: IListOption[] = [
    {
        label: 'Electronic Notification',
        value: 'electronic'
    },
    {
        label: 'Fax',
        value: 'fax'
    },
    {
        label: 'First Class U.S. Mail',
        value: 'mail'
    }
];

export const PARTICIPANT_TYPE_LIST: IListOption[] = [
    {
        label: 'Claims Agent',
        value: 'claims-agent'
    },
    {
        label: 'Custom',
        value: 'custom'
    },
    {
        label: 'Debtor',
        value: 'debtor'
    },
    {
        label: 'Trustee',
        value: 'trustee'
    },
    {
        label: 'U.S. Trustee',
        value: 'ustrustee'
    }
];
