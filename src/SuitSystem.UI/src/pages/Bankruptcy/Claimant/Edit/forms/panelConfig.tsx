import { IPanelConfig } from "../../../../../components/layout/SideNav/PageWithPanelScroll";
import { ClaimantForm } from "./ClaimantForm";
import ClaimFormList from "./ClaimFormList";

export const claimantPanelConfig: IPanelConfig[] = [
    {
        value: 'claimant-details',
        label: 'Claimant Details',
        panelTitle: 'Claimant Details',
        content: <ClaimantForm />,
        panelType: 'form'
 
    },
    {
        value: 'comments',
        label: 'Comments',
        panelTitle: 'Comments',
        content: <></>,
        commentConfig: {
            isFullPage: true,
        }
    },
    {
        value: 'claim-history',
        label: 'Claim History',
        panelTitle: 'Claim History',
        content: <ClaimFormList />,
        panelType: 'standard'
    }
]

export const ClaimForm = (

) => {
    return (<>
        <ClaimantForm />
        <ClaimFormList />
    </>)
}