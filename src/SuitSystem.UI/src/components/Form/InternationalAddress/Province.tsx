import { useEffect, useState } from "react";
import { IListOption } from "../../../app/interfaces/IListOption";
import { getStateListByCountry } from "../../../app/api/address/getStateListByCountry";
import { STATE_LIST } from "../../../app/constants/STATE_LIST";
import { CANADIAN_PROVINCE_LIST } from "../../../app/constants/CANADIAN_PROVINCE_LIST";
import { MEXICAN_STATE_LIST } from "../../../app/constants/MEXICAN_STATE_LIST";
import { Select } from "../Select";

interface ProvinceProps {
    name?: string;
    id?: string;
    countryCode?: string;
}

export const Province = ({
    name = 'State',
    id = 'State',
    countryCode
}: ProvinceProps) => {
    const [ list, setList ] = useState<IListOption[]>([]);
    const [ label, setLabel ] = useState<string>('State');

    useEffect(() => {
        const fetchList = async () => {
            if (!countryCode) return;
            const response = await getStateListByCountry(countryCode);
            setList(response);
        }
        if (countryCode === 'us') {
            setList(STATE_LIST)
            setLabel('State');
        } else if (countryCode === 'ca') {
            setList(CANADIAN_PROVINCE_LIST);
            setLabel('Province');
        } else if (countryCode === 'mx') {
            setList(MEXICAN_STATE_LIST)
            setLabel('State');
        } else {
            fetchList();
            setLabel('Subnational Division');
        }
    }, [countryCode]);

   return (<>
        <Select 
            label={label}
            list={list}
            name={name}
            id={id}
        />
   </>)
}