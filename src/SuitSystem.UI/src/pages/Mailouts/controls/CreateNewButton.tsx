import {
    Menu,
    MenuList,
    MenuPopover,
    MenuTrigger,
    Button
} from '@fluentui/react-components';

import { Link, useNavigate } from "react-router-dom";
import { RoutePath } from '../routes';
import {
    AddCircleIcon,
    AddIcon,
    DocumentBulletListIcon
} from '../../../components/icons';
import { useMailoutStyles } from '../styles';
import NavItemRoute from '../../../components/layout/SideNav/Menu/NavItemRoute';

const CreateNewButton = () => {
    const styles = useMailoutStyles();
    return (
        <>
            <Link to={RoutePath.SetupWorkOrder}>
                <Button icon={<AddIcon className={styles.workOrderIcon} />}>
                    Create Work Order
                </Button>
            </Link>
        </>
    );
};
export default CreateNewButton;
