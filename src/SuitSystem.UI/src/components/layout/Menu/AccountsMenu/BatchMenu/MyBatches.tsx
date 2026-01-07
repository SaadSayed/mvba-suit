import { Badge, MenuItemLink } from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';
import MenuLoader from '../../MenuLoader';
import NavItemLink from '../../../SideNav/Menu/NavItemLink';

interface Props {
    total: number;
}
export const Button = ({ total }: Props) => {
    return (
        <>
            <NavItemLink
                href="/#/batches/"
            >
                My Batches {" "}
                <Badge
                    shape='rounded'
                >{total}</Badge>
            </NavItemLink>
        </>
    );
};

const MyBatches = () => {
    const { userStore } = useStore();
    const { userBatches, userBatchesLoading } = userStore;

    if (userBatchesLoading) {
        return <MenuLoader />; 
    }

    if (!userBatches) return <></>;
    const total = userBatches?.Values?.length ?? 0;
    return <Button total={total} />;
};
export default observer(MyBatches);
