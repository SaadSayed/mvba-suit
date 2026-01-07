import Form from "../../../../../../../components/Form";
import { INCLUDE_EXCLUDE_ONLY } from "../../../../../WorkOrders/constants";
import { IBankruptcyAndSuitStatusFormNames } from "./interfaces";

const Status = () => {
    return (<>
        <Form.CheckGroup<IBankruptcyAndSuitStatusFormNames>
            label="Bankruptcy Accounts"
            name='IncludeBankruptcyAccounts'
            checkList={[
                { label: "Include", value: "includeBankruptcyAccounts" },
                
            ]}
        />
        <Form.RadioGroup<IBankruptcyAndSuitStatusFormNames>
            label="Active Suits"
            layout={'horizontal'}
            name='ActiveSuits'
            list={INCLUDE_EXCLUDE_ONLY}
        />
        <Form.RadioGroup<IBankruptcyAndSuitStatusFormNames>
            label="Judgments"
            layout={'horizontal'}
            name='Judgments'
            list={INCLUDE_EXCLUDE_ONLY}
        />
   </>);
}
export default Status;