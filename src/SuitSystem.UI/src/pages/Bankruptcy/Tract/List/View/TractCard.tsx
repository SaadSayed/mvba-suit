import { Badge, MenuItem, SkeletonItem, Spinner } from '@fluentui/react-components';
import { DisplayAddress, DisplayText } from '../../../../../components/CasePanel';
import Card from '../../../../../components/ViewCard';
import { IBankruptcyTract } from '../../interfaces';
import { useState } from 'react';
import { PrioritySort } from '../../../../../components/ContextMenu/PrioritySort';
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import { DeleteButton } from '../../../../../components/Toolbar/Components/DeleteButton';
import { useToggleActiveStyles } from '../../../../Mailouts/LetterTemplates/LetterTemplate/ActionBar';
import { StatusIcon } from '../../../../../components/icons';

import { formatCurrency } from '../../../../../components/Form/Currency/CurrencyInput';
import { ICommentConfig } from '../../../../../components/layout/SideNav/PageWithPanelScroll';
import AlertPanel from '../../../../../components/layout/Comment/AlertPanel';
import PageLink from '../../../../../components/layout/SideNav/Menu/PageLink';
import { printListOptions } from '../../../../../app/utilities/listOption/printListOptions';
import { DisplayDate } from '../../../../../components/CasePanel/DisplayDate';

interface IOwnProps {
    tract: IBankruptcyTract;
    onSelect?: (id: string) => void;
    isSelected?: boolean;
    isUpdatingSortOrder?: boolean;
}

const TractCard = ({
    tract,
    onSelect,
    isSelected,
    isUpdatingSortOrder
}: IOwnProps) => {
    const { tractStore } = useBankruptcyCaseStore();
    const [open, setOpen] = useState(false);
    const [updating, setUpdating] = useState(false);
    const activeStyles = useToggleActiveStyles();
    const ACTIVE = 'Deactivate tract';
    const INACTIVE = 'Activate tract';
    
    const handleStatusChange = async () => {
        setUpdating(true);
        await tractStore.toggleIsActive(tract.id);
        setUpdating(false);
    };
    const commentConfig: ICommentConfig = {
        path: `/bankruptcy/${tract.bankruptcyCaseId}/tracts/${tract.id}`
    };

    return (
        <Card
            title={printListOptions(tract.jurisdictions)}
            style={{
                minWidth: '480px',
                maxWidth: '480px'
            }}
            image={
                isUpdatingSortOrder ? (
                    <Badge appearance="outline">
                        <SkeletonItem size={8} shape="circle" />
                    </Badge>
                ) : (
                    <Badge>{tract.displayOrderNumber}</Badge>
                )
            }
            //route={`/bankruptcy/${tract.bankruptcyCaseId}/tracts/${tract.id}`}
            onSelectionChange={onSelect ? () => onSelect(tract?.id) : undefined}
            isSelected={isSelected}
            description={''}
            actionList={
                tractStore.data.canEdit ? (
                    <>
                        <DeleteButton
                            onClick={() =>
                                tractStore.deleteTract({
                                    ids: [tract.id]
                                })
                            }
                            type="menu"
                            subtitle={`Are you sure you want to delete account ${tract?.accountNumber}?`}
                        />

                        <MenuItem
                            icon={updating ? <Spinner /> : <StatusIcon />}
                            onClick={handleStatusChange}
                            className={
                                tract.isActive
                                    ? activeStyles.inactive
                                    : activeStyles.active
                            }
                            disabled={updating}
                        >
                            {tract.isActive ? ACTIVE : INACTIVE}
                        </MenuItem>
                        <PrioritySort
                            sortNumber={parseInt(tract.displayOrderNumber)}
                            setOpen={setOpen}
                            setSortOrder={tractStore.setSortOrder}
                        />
                    </>
                ) : undefined
            }
        >
            <div
                style={{
                    paddingLeft: '30px'
                }}
            >
                <DisplayText
                    text={
                        <>
                        <div style={{ display: 'flex'}}>                            
                            Account Number:{' '}
                            <PageLink
                                to={`/bankruptcy/${tract.bankruptcyCaseId}/tracts/${tract.id}`}
                            >
                                {tract.accountNumber}
                            </PageLink>
                             {!tract.isActive && <div style={{ marginLeft: '6px' }}><Badge color='danger' >Inactive</Badge></div>}
                        </div>
                        </>
                    }
                />
                <DisplayText text={'Assessed Name: ' + tract.assessedName} />
                <DisplayText
                    label={'Property Description:'}
                    text={tract.propertyDescription}
                />
                {tract.situsAddress && tract.situsAddress.street && (
                    <>
                        <DisplayText
                            label={'Situs:'}
                            text={
                                <DisplayAddress
                                    address={tract.situsAddress}
                                    printSingleLine
                                />
                            }
                        />
                    </>
                )}

                <DisplayText
                    label={'Base Tax:'}
                    text={formatCurrency(tract.baseTax)}
                />
                <DisplayText
                    label={'Total Due:'}
                    text={formatCurrency(tract.totalTax)}
                />
                <DisplayText label={'Years Due:'} text={tract.yearsDue} />
                <DisplayDate
                    label={'Date of last claim:'}
                    date={tract.dateOfLastClaim ?? ''}
                />
                <AlertPanel commentConfig={commentConfig} />
            </div>
        </Card>
    );
};
export default TractCard;
