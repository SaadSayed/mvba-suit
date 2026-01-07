import { IPanelConfig } from '../../../../../components/layout/SideNav/PageWithPanelScroll';
import { Address } from './Address';
import { ContactDetails } from './ContactDetails';
import ParticipantList from './Participants';

export const attorneyPanelConfig: IPanelConfig[] = [
    {
        value: 'contact-details',
        label: 'Contact Details',
        panelTitle: 'Contact Details',
        content: <ContactDetails />,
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
        panelTitle: 'Address',
        content: <Address />,
        panelType: 'form'
    },
    {
        value: 'participant-list',
        label: 'Participant List',
        panelTitle: 'Participant List',
        panelType: 'form',
        content: <ParticipantList />
    }
];
