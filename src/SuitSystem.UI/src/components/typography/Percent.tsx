
export const Percent = ({ value }: { value: number }) => {
    const p = Number(value.toFixed(4));

    return (<>
        {p}%
    </>)
}