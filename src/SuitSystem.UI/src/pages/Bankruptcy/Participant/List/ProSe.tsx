import {
    DisplayEmail,
    DisplayPhone,
    DisplayText
} from '../../../../components/CasePanel';
import { IBankruptcyParticipant } from '../interfaces';

export interface IProSeProps {
    debtor: IBankruptcyParticipant;
}
const ProSe = ({ debtor }: IProSeProps) => {
    if (debtor.isProSe) {
        return (
            <>
                <DisplayText label="" text={'Attorney'} bold />
                <DisplayText
                    text={`${debtor?.name} (Pro Se)`}
                    to={`/bankruptcy/${debtor.bankruptcyCaseId}/participants/${debtor?.id}`}
                    label=""
                    bold
                />
                <DisplayText
                    label="Service Type"
                    text={debtor.serviceType.label}
                />
                <DisplayEmail email={debtor.email} />
                <DisplayPhone phone={debtor.phone} />
            </>
        );
    }
    return <></>;
};
export default ProSe;
