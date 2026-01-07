import { Badge } from '@fluentui/react-components';
import { TaxRecordState } from '../interfaces';
import { useStore } from '../../../../app/stores/store';
import { observer } from 'mobx-react-lite';

export interface IStatusBadgeProps {
    taxRecordState: TaxRecordState;
    truncate?: boolean;
    className?: string;
}

const StatusBadge = ({ taxRecordState, truncate = false, className }: IStatusBadgeProps) => {
    const { layoutStore } = useStore();
    const fullBadgeText =  layoutStore.screenSize === 'medium'

    if (taxRecordState === TaxRecordState.Changed) {
        return (
            <Badge appearance="tint" color="success" className={className}>
                {fullBadgeText  && !truncate ? 'Tax record was changed' : 'changed'}
            </Badge>
        );
    } else if (taxRecordState === TaxRecordState.Added) {
        return (
            <Badge appearance="tint" color="warning" className={className}>
                {fullBadgeText  && !truncate ? 'Tax record was added' : 'added'}
            </Badge>
        );
    } else if (taxRecordState === TaxRecordState.Removed) {
        return (
            <Badge appearance="tint" color="brand" className={className}>
                {fullBadgeText  && !truncate ? 'Tax record was removed' : 'removed'}
            </Badge>
        );
    }
    return <></>;
};
export default observer(StatusBadge);