import { Loader } from "../layout/SideNav/loaders/Loader";

const DisplayLoader = () => {
    // random loader width
    const loaderWidth = Math.floor(Math.random() * (300 - 100 + 1)) + 100;
    return <Loader width={loaderWidth} />;
};
export default DisplayLoader;
