import { SubHeading } from '../SubHeading';

export const AddressHeader = ({
    isMailAddress,
    isPhysicalAddress,
    isPropertyAddress
}: {
    isMailAddress: boolean;
    isPhysicalAddress: boolean;
    isPropertyAddress: boolean;
}) => {
    return (
        <>
            {isMailAddress && <SubHeading text="Mailing Address" />}
            {isPropertyAddress && <SubHeading text="Property Address" />}
            {isPhysicalAddress && <SubHeading text="Physical Address" />}
        </>
    );
};
