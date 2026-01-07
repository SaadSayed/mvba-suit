import { staticCoPlaintiffRoutes } from './CoPlaintiffs/routes';
import { staticNewspaperRoutes } from './Newspapers/routes';
import { staticClerkRoutes } from './Clerks/routes';
import { staticCommonBankruptcyAttorneyRoutes } from './CommonBankruptcyAttorneys/routes';
import { staticCommonBankruptcyTrusteeRoutes } from './CommonBankruptcyTrustees/routes';
import { staticBankruptcyCourtRoutes } from './BankruptcyCourt/routes';
import { staticPacerNameRoutes } from './PacerNames/routes';
import { staticClaimAgentsRoutes } from './claimsAgents/routes';
import { RouteObject } from 'react-router-dom';

export const suitReferenceRoutes: RouteObject[] = [
    ...staticCoPlaintiffRoutes,
    ...staticNewspaperRoutes,
    ...staticClerkRoutes
]
 

