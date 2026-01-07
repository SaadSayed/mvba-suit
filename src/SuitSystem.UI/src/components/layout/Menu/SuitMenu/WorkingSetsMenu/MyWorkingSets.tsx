import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';
import MenuLoader from '../../MenuLoader';
import { MenuItemLink, Badge } from '@fluentui/react-components';
import NavItemLink from '../../../SideNav/Menu/NavItemLink';

interface Props {
    total: number;
}
export const Button = ({ total }: Props) => {
    return (
        <>
            <NavItemLink href="/#/workingSets/">
                My Working Sets <Badge shape="rounded">{total}</Badge>
            </NavItemLink>
        </>
    );
};

const MyWorkingSets = () => {
    const { userStore } = useStore();
    const { userWorkingSets, userWorkingSetsLoading } = userStore;

    if (userWorkingSetsLoading) return <MenuLoader />;
    else if (!userWorkingSets) return <></>;
    const total = userWorkingSets?.Values?.length ?? 0;
    return <Button total={total} />;
};
export default observer(MyWorkingSets);
