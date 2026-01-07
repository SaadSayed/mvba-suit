import { IWorkOrderEvent } from '../../../interface';
import { Text } from '../../../../../../../components/typography/Text';
import { capitalizeFirstLetter } from '../../../../../../../app/utilities/text/capitalizeFirstLetter';
import { mustMustNotMayToString } from '../utils.';

interface IOwnProps {
    workOrderEvent: IWorkOrderEvent;
}

const SpecificYearSelection = ({ workOrderEvent }: IOwnProps) => {
    const taxFilter = (taxYearFilterType: string, taxCodeYear: string) => {
        switch (taxYearFilterType) {
            case 'all':
                return 'Include all tax records.';
            case 'between':
                return `Include tax records between ${workOrderEvent.taxYearEnd} and year ${workOrderEvent.taxYearBegin}.`;
            case 'priorToAndIncludingCurrentYear':
                return 'Include tax records prior to the current year.';
            case 'forCurrentYear':
                return `Include tax records for ${taxCodeYear}.`;
            case 'priorToCurrentYear':
                return 'Include tax records prior to and including current year.';
            default:
                return taxYearFilterType;
        }
    };

    return (
        <>
            {workOrderEvent.taxYearFilterType && (
                <>
                    <Text>
                        {taxFilter(
                            workOrderEvent.taxYearFilterType.value,
                            workOrderEvent.taxCodeYear
                        )}
                    </Text>
                    <br />
                </>
            )}
            {workOrderEvent.specificYearSelection && (
                <>
                    <Text>
                        {capitalizeFirstLetter(
                            mustMustNotMayToString(
                                workOrderEvent.currentYearRequirement.value
                            )
                        )}{' '}
                        owe in {workOrderEvent.currentTaxYear} and{' '}
                        {workOrderEvent.priorYearRequirement.value} owe in prior
                        years.
                    </Text>
                    <br />
                </>
            )}

            {workOrderEvent.taxYearBegin && (
                <>
                    <Text>Tax Year Begin = {workOrderEvent.taxYearBegin}</Text>
                    <br />
                </>
            )}
            {workOrderEvent.taxYearEnd && (
                <>
                    <Text>Tax Year End = {workOrderEvent.taxYearEnd}</Text>
                    <br />
                </>
            )}
            {workOrderEvent.cannotHaveTaxesBefore ? (
                <>
                    <Text>
                        Cannot have taxes before{' '}
                        {workOrderEvent.cannotHaveTaxesBefore}.
                    </Text>
                    <br />
                </>
            ) : (
                ''
            )}
            {workOrderEvent.cannotHaveTaxesAfter ? (
                <>
                    <Text>
                        Cannot have taxes after{' '}
                        {workOrderEvent.cannotHaveTaxesAfter}.
                    </Text>
                    <br />
                </>
            ) : (
                ''
            )}
            {workOrderEvent.mostRecentTaxesAfter ? (
                <>
                    <Text>
                        Most recent taxes must be after{' '}
                        {workOrderEvent.mostRecentTaxesAfter}.
                    </Text>
                    <br />
                </>
            ) : (
                ''
            )}
        </>
    );
};
export default SpecificYearSelection;
