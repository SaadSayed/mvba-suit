import { Outlet, useLocation, useParams } from "react-router-dom";

const TractLayout = () => {
    const location = useLocation();
    const { id, id2, id3 } = useParams<{
        id: string;
        id2: string;
        id3: string;
    }>();
    return (
        <div key={` ${location.pathname}-${id}-${id2}-${id3} `}>
            <Outlet />
        </div>
    );
};
export default TractLayout;
