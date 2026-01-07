import { FormWidth } from '../interfaces';
import { AddressProps } from './interface';
import { TextBox } from '../TextBox';
import { useStore } from '../../../app/stores/store';

export const Street = (props: AddressProps) => {
    const { layoutStore } = useStore();
    return (
        <TextBox
            isDisabled={props.isFetching}
            placeholder={props.isFetching ? 'Updating...' : ''}
            label={'Street'}
            formWidth={layoutStore.fontSize === 'large' ? undefined : FormWidth.Medium}
            name={props. name ?? 'Street'}
            id={props.id ?? 'Street'}
            onBlur={props.onBlur}
            onKeyPress={props.onKeyPress}
            keyboardKey={props.keyboardKey}
        />
    );
}