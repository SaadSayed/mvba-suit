import { MenuItemLink } from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';
import MenuLoader from '../../MenuLoader';
import { BATCHCOUNT } from '../../../../../app/utilities/constants';

interface Props {
    total: number;
}
export const Button = ({ total }: Props) => {
    return (
        <>
            {total > BATCHCOUNT && (
                <MenuItemLink
                    id="lnkMoreBatches"
                    className="dropdown-item"
                    href="/#/batches/"
                >
                    {total - BATCHCOUNT} more batches ...
                </MenuItemLink>
            )}
        </>
    );
};

const MoreBatches = () => {
    const { userStore } = useStore();
    const { userBatches, userBatchesLoading } = userStore;
    if (userBatchesLoading) return <MenuLoader />;
    else if (!userBatches) return <></>;
    const total = userBatches?.Values?.length ?? 0;
    return <Button total={total} />;
};
export default observer(MoreBatches);
