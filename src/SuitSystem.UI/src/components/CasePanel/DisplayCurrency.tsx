import { DisplayText, IDisplayTextProps } from './DisplayText';
import { formatCurrency } from '../Form/Currency/CurrencyInput';

export const DisplayCurrency = (props: IDisplayTextProps) => {

    if (!props.text && !props.showBlank) return <></>;
    else {
        const text = typeof props.text === "string" ? formatCurrency(props.text) : "$0.00";
        return <DisplayText
            text={text}
            label={props.label}
            boldLabel={props.boldLabel}
            bold={props.bold}
            className={props.className}
            to={props.to}
            href={props.href}
        />;
    }
};
