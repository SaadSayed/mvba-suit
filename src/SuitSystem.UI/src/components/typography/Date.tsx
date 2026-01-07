import { makeStyles } from '@fluentui/react-components';
import { formatDate } from '../../app/utilities/date/formatDate';

const useStyle = makeStyles({
    text: {}
});

export const Date = ({ date, options }: { date: string | Date, options?: string  }) => {
    const dateOptions = options ?? 'M/d/yyyy';
    return (
        <>
          {formatDate(date, dateOptions)}     
        </>
    );
};
