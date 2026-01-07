import { Outlet } from "react-router-dom";
import WorkOrderTitle from "./WorkOrderTitle";

const WorkOrderTemplateLayout = () => {
    return (<>
            <WorkOrderTitle />
            <Outlet />
    </>)
}

export default WorkOrderTemplateLayout;