import BankruptcyTitle from "../../controls/BankruptcyTitle";
import List from "../../SearchPropertyAccounts/List";

const SearchPropertyAccounts = () => {
    return (
        <>
            <BankruptcyTitle />
            <div style={{ overflowX: 'hidden' }}>
                <List tractOrPropertyAccount='propertyAccount'/>
            </div>
        </>
    );
};
export default SearchPropertyAccounts;
