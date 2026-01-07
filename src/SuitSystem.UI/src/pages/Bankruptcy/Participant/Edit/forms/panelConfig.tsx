import { IPanelConfig } from '../../../../../components/layout/SideNav/PageWithPanelScroll';
import { Address } from './Address';
import Attorneys from './Attorneys';
import { ParticipantForm } from './Participant';

export const participantPanelConfig: IPanelConfig[] = [
    {
        value: 'participant',
        label: 'Participant',
        panelTitle: 'Participant',
        content: <ParticipantForm />,
        panelType: 'form'
    },
    {
        value: 'comments',
        label: 'Comments',
        panelTitle: 'Comments',
        content: <></>,
        commentConfig: {
            isFullPage: true
        }
    },
    {
        value: 'address',
        label: 'Address',
        panelTitle: 'Mailing Address',
        content: <Address />,
        panelType: 'form'
    },
    {
        value: 'attorney',
        label: 'Attorney',
        panelTitle: 'Attorney',
        content: <Attorneys />,
        panelType: 'form'
    }
];
