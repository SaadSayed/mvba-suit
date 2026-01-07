import { useParams } from "react-router-dom";
import WorkOrderNavButton from '../WorkOrderNavButton';

const EventNav = () => {
    const { id, workOrderEventId } = useParams<{
        id: string;
        workOrderEventId: string;
    }>();
    return (
        <>
            <WorkOrderNavButton />
        </>
    );
};
export default EventNav;
