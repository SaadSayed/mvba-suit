import React from "react";
import { CSSProperties } from "react";
import { Input, InputOnChangeData } from "@fluentui/react-components";
import { useStore } from "../../../app/stores/store";

interface ISearchBoxProps {
    searchTerm: string;
    setSearchTerm: (ev: React.ChangeEvent<HTMLInputElement>, data: InputOnChangeData) => void;
    placeholder?: string;
    float?: Exclude<CSSProperties["float"], undefined>;
    id?: string;
}

const SearchBox = ({ id, searchTerm, setSearchTerm, placeholder, float="left" }: ISearchBoxProps) => {
    const { layoutStore } = useStore();
    return (
        <>
            <span style={{float, marginLeft: '8px'}}>
                <Input
                    name="Search"
                    id={id ? id : 'listSearch'}
                    type="text"
                    aria-label={placeholder ? `${placeholder}` : 'Search'}
                    placeholder={placeholder ? `${placeholder}`: 'Search ...'}
                    value={searchTerm}
                    onChange={setSearchTerm}
                    className="search-menu-box"
                />
            </span>
        </>
    );
}
export default SearchBox;