import { MenuDivider, MenuGroupHeader } from '@fluentui/react-components';
import BankruptcyMenuList from '../../../components/layout/Menu/BankruptcyMenuList';
import BankruptcyReference from '../../reference/ReferencePageMenu/BankruptcyReference';

const BankruptcyBaseRouteMenu = () => {
    return (
        <>
            <BankruptcyMenuList />
            <MenuDivider />
            <MenuGroupHeader>Reference</MenuGroupHeader>
            <BankruptcyReference />
        </>
    );
};
export default BankruptcyBaseRouteMenu;
