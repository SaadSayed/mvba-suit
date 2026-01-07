import { Outlet } from "react-router-dom";
import BankruptcyTitle from '../controls/BankruptcyTitle';
import { CommonActionButtons } from '../controls/CommonActionButtons';

const BankruptcyCaseLayout = () => {
    return (
        <>
            <BankruptcyTitle action={<CommonActionButtons />} />
            <Outlet />
        </>
    );
}
export default BankruptcyCaseLayout;
