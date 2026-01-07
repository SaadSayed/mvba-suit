import Form from '../../../../../../../components/Form';
import useFormContext from '../../../../../../../hooks/useFormContext';
import { MUST_MUST_NOT_MAY } from '../../../../../WorkOrders/constants';
import { Select } from '../../../../../../../components/Form/Select/Select';
import Wrapper from '../../../../../../../components/Form/helpers/Wrapper';
import { makeStyles, shorthands } from '@fluentui/react-components';
import { ITaxYearFormNames } from './interface';

const useStyles = makeStyles({
    leftContainer: {
        minWidth: '110px',
        ...shorthands.padding('5px'),
    },
    rightContainer: {
       width: '150px',
        ...shorthands.padding('5px'),
    }
});

const SpecificYear = ({ year }: { year?: string}) => {
    const { methods } = useFormContext();
    const show = methods.getValues('SpecificYearSelection');
    const displayYear = year ? year : new Date().getFullYear() - 1
    const styles = useStyles();
    const isError = typeof methods?.formState?.errors?.['PriorYearRequirement'] !== 'undefined';

    return (
        <>
            <Form.Checkbox<ITaxYearFormNames>
                label="Specific Year Selection"
                name={'SpecificYearSelection'}
            />
            <div key={show} style={{
                display: show ? 'block' : 'none'
            }} >
            <Wrapper
                label=""
                name={isError ? 'PriorYearRequirement' : 'CurrentYearRequirement'}
                id="specificYear"
            >
                <div
                style={{
                    display: 'flex',
                    flexDirection: 'row'
                }}
            >
                <div style={{ float: 'left' }}>
                <Select
                    key={`currentYearRequirement`}
                    name='CurrentYearRequirement'
                    label={''}
                    id="currentYearRequirement"
                    list={MUST_MUST_NOT_MAY}
                    formWidth={'120px'}
                />
                </div>
                <div className={styles.leftContainer}>
                {`owe in ${displayYear} and`}
                </div>
                <div>
                <Select
                    key={`priorYearRequiremen`}
                    name='PriorYearRequirement'
                    id="priorYearRequirement"
                    label={`owe in prior years`}
                    list={MUST_MUST_NOT_MAY}
                    formWidth={'120px'}
                />
                </div>
                <div className={styles.rightContainer}>
                    owe in prior years
                </div>
            </div>
  
            </Wrapper>
            </div>
        </>
    );
};
export default SpecificYear;
