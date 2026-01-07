import { useEffect, useState } from "react";
import { sleep } from "../../app/utilities/test_utilities/sleep";
import { Spinner } from "@fluentui/react-components";
import { Message } from "../../pages/error/Message";

export const FormTimeOutMessage = () => {
    const [ loading, setLoading ] = useState(!true);
    const [ timeout, setTimeout ] = useState(false);

    useEffect(() => {
        const timmer = async () => {
            await sleep(10000);
            setLoading(false);
            setTimeout(true);
        }
        timmer();
    }, []);

    if (loading) return <Spinner />
    if (timeout) return <Message title="Timeout" intent="warning" message={"Attempting to load data for this form took longer than expected."}/>;
    else return <></>
}