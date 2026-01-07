import { useParams } from "react-router-dom";
import { makeStyles, tokens } from '@fluentui/react-components';
import { RoutePath } from '../routes';
import { DocumentIcon } from '../../../components/icons/DocumentIcon';
import NavItemRoute from '../../../components/layout/SideNav/Menu/NavItemRoute';

const useStyles = makeStyles({
    icon: {
        color: tokens.colorPaletteDarkOrangeForeground1
    }
});

const WorkOrderNavButton = () => {
    const className = useStyles();
    const { id } = useParams<{ id: string }>();
    return (
        <>
            <NavItemRoute
                to={`${RoutePath.WorkOrders}/${id}`}
                icon={<DocumentIcon className={className.icon} />}
            >
                Work Order
            </NavItemRoute>
        </>
    );
};
export default WorkOrderNavButton;
