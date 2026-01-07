import {Link} from "react-router-dom";

const Home = () => {
    return (
        <div>
            <span>iMPACT</span>
            <Link to="/holds">Holds</Link>
        </div>
    );
};

export default Home;