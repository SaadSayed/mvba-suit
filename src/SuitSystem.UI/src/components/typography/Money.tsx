import { formatAsCurrency } from "../../app/utilities/text/formatAsCurrency"

export const Money = ({ value }: { value: number | string }) => {
    return (<>
        {formatAsCurrency(value)}
    </>)
}