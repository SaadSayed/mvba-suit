import { Link } from "react-router-dom";
import { BankruptcyCaseDetailsRoutes } from "../CaseDetails/routes";
import { useBankruptcyStyles } from "../styles"
import { Button } from "@fluentui/react-components";
import { AddCircleIcon } from "../../../components/icons";

const CreateCaseButton = () => {
    const styles = useBankruptcyStyles();
    return (<>
        <Link to={'/bankruptcy/new'}>
            <Button icon={<AddCircleIcon className={styles.caseIcon} />}>
                Create Case
            </Button>
        </Link>
    </>);
}
export default CreateCaseButton;