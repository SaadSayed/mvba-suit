import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';
import MenuLoader from '../../MenuLoader';
import { MenuItemLink } from '@fluentui/react-components';
import { WORKINGSETCOUNT } from '../../../../../app/utilities/constants';

interface Props {
    total: number;
}
export const Button = ({ total }: Props) => {
    return (
        <>
            {total > WORKINGSETCOUNT && (
                <MenuItemLink id="lnkMoreWorkingSets" href="/#/workingSets/">
                    {total - WORKINGSETCOUNT} more working sets ...
                </MenuItemLink>
            )}
        </>
    );
};

const MoreWorkingSets = () => {
    const { userStore } = useStore();
    const { userWorkingSets, userWorkingSetsLoading } = userStore;

    if (userWorkingSetsLoading) return <MenuLoader />;
    else if (!userWorkingSets) return <></>;
    const total = userWorkingSets?.Values?.length ?? 0;
    return <Button total={total} />;
};
export default observer(MoreWorkingSets);
