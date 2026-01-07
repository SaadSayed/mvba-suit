import NavItemLink from '../SideNav/Menu/NavItemLink';

const ReportsMenuList = () => {
    return (
        <>
            <NavItemLink href="/#/bTotalsReport/new/">B-Totals</NavItemLink>
            <NavItemLink href="/#/statistics/">Statistics</NavItemLink>
            <NavItemLink href="/#/teaReport/">
                Texas Education Agency (TEA)
            </NavItemLink>
            <NavItemLink href="/#/yearTotalsReport/new/">
                Year Totals
            </NavItemLink>
        </>
    );
};
export default ReportsMenuList;
