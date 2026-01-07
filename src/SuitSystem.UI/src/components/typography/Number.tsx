
export const Number = ({ value }: { value: string | number}) => {
    if (typeof value === 'string') {
        value = parseFloat(value);
    }
    let nf = new Intl.NumberFormat('en-US');
    const formattedValue = nf.format(value);
    return (<>
        {formattedValue}
    </>)
}