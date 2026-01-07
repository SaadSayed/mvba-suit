import Spinner from "../../components/Spinner"
import NavBarWrapper from "../../components/layout/Menu/NavBarWrapper"

export const AppLoadingScreen = () => {
    return (<>
        <NavBarWrapper>
            <></>
        </NavBarWrapper>
        <div
             className={`page`}
         >
            <Spinner />
        </div>
    </>)
}