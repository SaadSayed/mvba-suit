import { formatDate } from "../../../app/utilities/date/formatDate";

const DataGridDate = ({ date }: { date?: Date | string }) => {
    return (
        <div >
            {formatDate(date)}
        </div>
    );
}
export default DataGridDate;