import { OpenIcon } from '../../../../../components/icons';
import { NewNavButton } from '../../../../../components/Toolbar/Components/NewNavButton';
import { Address } from './Address';
import { Claimants } from './Claimants';
import { PropertyAccounts } from './PropertyAccounts';
import TractActionBar from './TractActionBar';
import TractDetails from './TractDetails';

export const tractsPanelConfig = [
    {
        value: 'tractDetails',
        label: 'Tract Details',
        panelTitle: 'Tract Details',
        content: <TractDetails />,
        panelType: 'form',
        action: (
            <TractActionBar />
        )
    },
    {
        value: 'propertyAccounts',
        label: 'Property Accounts',
        panelTitle: 'Property Accounts',
        content: <PropertyAccounts />,
        action: (
            <>
                <NewNavButton
                    to={'property-accounts'}
                    icon={<OpenIcon />}
                    tooltip="Go to property accounts"
                />
            </>
        )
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
        label: 'Situs Address',
        panelTitle: 'Situs Address',
        content: <Address />,
        panelType: 'form'
        
    },
    {
        value: 'claimants',
        label: 'Claim History',
        panelTitle: 'Claim History',
        content: <Claimants />
    }
];

export const newTractPanelConfig = [
    {
        value: 'tractDetails',
        label: 'Tract Details',
        panelTitle: 'Tract Details',
        content: <TractDetails />
    },
    {
        value: 'address',
        label: 'Situs Address',
        panelTitle: 'Situs Address',
        content: <Address />
    }
];
