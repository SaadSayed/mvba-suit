declare @numRows int

select @numRows = count(*)
from [FederalAttorney]

if (@numRows < 5)
begin
    delete from [FederalAttorney];
    exec('
   INSERT INTO [FederalAttorney] ([Id], [Division], [District], [CareOf], [Street], [County], [City], [State], [ZipCode], [ZipPlus]) VALUES
   (1, ''Abilene'', ''Northern'', NULL, ''801 Cherry Street, Suite 1700'', ''Tarrant'', ''Fort Worth'', ''tx'', ''76102'', ''6882''),
   (2, ''Amarillo'', ''Northern'', NULL, ''500 South Taylor Street, Suite 300, Lobby Box 238'', ''Potter'', ''Amarillo'', ''tx'', ''79101'', NULL),
   (3, ''Dallas'', ''Northern'', NULL, ''1100 Commerce Street, Suite 300'', ''Dallas'', ''Dallas'', ''tx'', ''75242'', NULL),
   (4, ''Fort Worth'', ''Northern'', NULL, ''801 Cherry Street, Suite 1700'', ''Tarrant'', ''Fort Worth'', ''tx'', ''76102'', NULL),
   (5, ''Lubbock'', ''Northern'', NULL, ''801 Cherry Street, Suite 1700'', ''Tarrant'', ''Fort Worth'', ''tx'', ''76102'', ''6882''),
   (6, ''San Angelo'', ''Northern'', NULL, ''801 Cherry Street, Suite 1700'', ''Tarrant'', ''Fort Worth'', ''tx'', ''76102'', ''6882''),
   (7, ''Wichita Falls'', ''Northern'', NULL, ''1205 Texas Avenue, Suite 700'', ''Lubbock'', ''Lubbock'', ''tx'', ''79401'', NULL),
   (8, ''Houston'', ''Southern'', NULL, ''1000 Louisiana, Ste. 2300'', ''Harris'', ''Houston'', ''tx'', ''77002'', NULL),
   (9, ''Galveston'', ''Southern'', NULL, ''1000 Louisiana, Ste. 2300'', ''Harris'', ''Houston'', ''tx'', ''77002'', NULL),
   (10, ''Laredo'', ''Southern'', NULL, ''1501 Matamoros Street'', ''Webb'', ''Laredo'', ''tx'', ''78042'', NULL),
   (11, ''McAllen'', ''Southern'', NULL, ''1701 West Highway 83'', ''Hidalgo'', ''McAllen'', ''tx'', ''78501'', NULL),
   (12, ''Brownsville'', ''Southern'', NULL, ''1036 East Levee Street'', ''Cameron'', ''Brownsville'', ''tx'', ''78520'', NULL),
   (13, ''Corpus Christi'', ''Southern'', NULL, ''606 N. Carancahua Street, Suite 1400'', ''Nueces'', ''Corpus Christi'', ''tx'', ''78042'', NULL),
   (14, ''Victoria'', ''Southern'', NULL, ''1000 Louisiana, Ste. 2300'', ''Harris'', ''Houston'', ''tx'', ''77002'', NULL),
   (15, ''Beaumont'', ''Eastern'', NULL, ''350 Magnolia Avenue, Suite 150'', ''Jefferson'', ''Beaumont'', ''tx'', ''77701'', NULL),
   (16, ''Lufkin'', ''Eastern'', NULL, ''415 South First Street, Suite 201'', ''Angelina'', ''Lufkin'', ''tx'', ''75901'', NULL),
   (17, ''Marshall'', ''Eastern'', NULL, ''110 North College, Suite 700'', ''Smith'', ''Tyler'', ''tx'', ''75702'', NULL),
   (18, ''Sherman'', ''Eastern'', NULL, ''600 East Taylor Street, Ste. 2000'', ''Grayson'', ''Sherman'', ''tx'', ''75090'', ''2881''),
   (19, ''Texarkana'', ''Eastern'', NULL, ''110 North College, Suite 700'', ''Smith'', ''Tyler'', ''tx'', ''75702'', NULL),
   (20, ''Plano'', ''Eastern'', NULL, ''101 E. Park Blvd., Suite 500'', ''Collin'', ''Plano'', ''tx'', ''75074'', NULL),
   (21, ''Tyler'', ''Eastern'', NULL, ''110 North College, Suite 700'', ''Smith'', ''Tyler'', ''tx'', ''75702'', NULL),
   (22, ''Alpine'', ''Western'', NULL, ''2500 N. Highway 118, Suite 200'', ''Brewster'', ''Alpine'', ''tx'', ''79830'', NULL),
   (23, ''Austin'', ''Western'', NULL, ''816 Congress Avenue, Suite 1000'', ''Travis'', ''Austin'', ''tx'', ''78701'', NULL),
   (24, ''Del Rio'', ''Western'', NULL, ''111 East Broadway, Room A306'', ''Val Verde'', ''Del Rio'', ''tx'', ''78840'', NULL),
   (25, ''El Paso'', ''Western'', NULL, ''700 E. San Antonio, Suite 200'', ''El Paso'', ''El Paso'', ''tx'', ''79901'', NULL),
   (26, ''Midland'', ''Western'', NULL, ''400 West Illinois Street, Suite 1200'', ''Midland'', ''Midland'', ''tx'', ''79701'', NULL),
   (27, ''Pecos'', ''Western'', NULL, ''410 S. Cedar, Room 255'', ''Reeves'', ''Pecos'', ''tx'', ''79772'', NULL),
   (28, ''San Antonio'', ''Western'', NULL, ''601 NW Loop 410, Suite 600'', ''Bexar'', ''San Antonio'', ''tx'', ''78216'', NULL),
   (29, ''Waco'', ''Western'', NULL, ''800 Franklin Avenue, Suite 280'', ''McLennan'', ''Waco'', ''tx'', ''76701'', NULL);

    ')
end