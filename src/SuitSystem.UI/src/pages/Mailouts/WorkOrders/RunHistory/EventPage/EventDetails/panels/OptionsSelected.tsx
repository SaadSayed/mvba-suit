import { IWorkOrderEvent } from '../../../interface';
import { Text } from '../../../../../../../components/typography/Text';
import { Date } from '../../../../../../../components/typography/Date';
import { getRunType } from '../../../getRunType';

interface IOwnProps {
    workOrderEvent: IWorkOrderEvent;
}
const OptionsSelected = ({ workOrderEvent }: IOwnProps) => {
    const boolToIncludeExclude = (value: boolean) =>
        value ? 'include' : 'exclude';

    return (
        <>
            <Text>Work Order Code = {workOrderEvent.workOrderNumber} </Text>
            <br />
            <Text>Run Type = {getRunType(workOrderEvent.runType)}</Text>
            <br />
            <Text>Data Load = {workOrderEvent.dataloadEventName}</Text>
            <br />
            <Text>
                Calculation Month/Year = {workOrderEvent.calculationMonth}/
                {workOrderEvent.calculationYear}
            </Text>
            <br />
            <Text>
                Number of months to calculate taxes ={' '}
                {workOrderEvent.numberOfMonths}
            </Text>
            <br />

            <Text>
                Letter Date = <Date date={workOrderEvent.letterDate} options="MM/dd/yyyy" />
            </Text>
            <br />
            <Text>
                Cutoff Date = <Date date={workOrderEvent.cutoffDate} options="MM/dd/yyyy" />
            </Text>
            <br />
            <Text>
                Deadline Date = <Date date={workOrderEvent.deadlineDate} options="MM/dd/yyyy" />
            </Text>
            <br />

            {workOrderEvent.taxCodeDate && (
                <>
                    <Text>
                        Tax Code Date ={' '}
                        <Date date={workOrderEvent.taxCodeDate} options="MM/dd/yyyy" />
                    </Text>
                    <br />
                </>
            )}

            <Text>
                Correction Notice Flag ={' '}
                {workOrderEvent.correctionNotice ? 'Y' : 'N'}{' '}
            </Text>
            <br />
            <Text>Letter Template = {workOrderEvent.letterTemplate}</Text>
            <br />
            <Text>
                Property Type(s) ={' '}
                {workOrderEvent.propertyTypes.map((pt) => pt.label).join(', ')}
            </Text>
            <br />
            <Text>Returns = {workOrderEvent.returns.label}</Text>
            <br />
            <Text>
                Invalid Name Accounts ={' '}
                {boolToIncludeExclude(workOrderEvent.includeInvalidNames)}
            </Text>
        </>
    );
};
export default OptionsSelected;
