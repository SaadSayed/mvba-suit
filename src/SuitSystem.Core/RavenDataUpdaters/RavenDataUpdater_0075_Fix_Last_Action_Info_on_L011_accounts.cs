using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0075_Fix_Last_Action_Info_on_L011_accounts : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0075_Fix_Last_Action_Info_on_L011_accounts(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public bool CanBeReRun => false;

		public void Update()
		{
			Console.WriteLine(GetType().Name + " starts..."); // https://github.com/mvbalaw/mvba-suit/issues/730

            var changeList = CHANGES.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x =>
                {
                    var parts = x.Split('\t');
                    return new Tuple<string, string, string, string>(parts[0], parts[1], parts.Length > 2 ? parts[2] : "", parts.Length > 3 ? parts[3] : "");
                })
                .ToList();

            changeList = changeList.Where(x => x.Item2 != "No Data Change").ToList();

            var changeLookup = changeList.ToDictionary(x => x.Item1);
            
            var jurisdictionKeys = new[]{ "L011" };
			var numUpdated = 0;
			foreach (var jurisdictionKey in jurisdictionKeys)
			{
				List<EnterprisePropertyAccount> items;
				using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                        .Where(x => x.JurisdictionKey == jurisdictionKey);
					items = session.GetAllFrom(query)
                        .Where(x=>changeLookup.ContainsKey(x.EnterprisePropertyAccountId))
						.ToList();
				}

                foreach (var grp in items.InSetsOf(1000))
                {
                    using (var session = _ravenDbRepository.OpenSessionForUpdate)
                    {
                        session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(10), throwOnTimeout: false);
                        foreach (var account in grp)
                        {
                            var changeRequest = changeLookup[account.EnterprisePropertyAccountId];
                            switch (changeRequest.Item2)
                            {
                                case "Remove Cause Number":
                                    account.SetSuitCauseNumber(null, InformationSource.MVBA);
                                    break;
                                case "Use Previous Values":
                                    account.SetSuitCauseNumber(changeRequest.Item3, InformationSource.MVBA);
                                    account.SetJudgmentDate(!string.IsNullOrEmpty(changeRequest.Item4) ? changeRequest.Item4.ToDateTime() : (DateTime?)null, InformationSource.MVBA);
                                    break;
                                default:
                                    continue;
                            }

                            numUpdated++;
                            session.Store(account);
                        }

                        session.SaveChanges(GetType().Name);
                    }
                    
                }
            }

            Console.WriteLine("Updated "+numUpdated+" accounts.");
			Console.WriteLine(GetType().Name + " ends...");
		}

        private const string CHANGES = @"L011_R12117	No Data Change	423-T-14529	
L011_R33091	No Data Change		
L011_M105397	No Data Change	423-T-14492	
L011_M112195	No Data Change	423-T-14671	
L011_M115758	No Data Change	423-T-14688	
L011_M126993	No Data Change	423-T-14701	
L011_M310031	No Data Change	423-T-14493	
L011_M56674	No Data Change	423-T-14700	
L011_M72502	No Data Change	423-T-14748	
L011_M75404	No Data Change	423-T-14639	
L011_M79800	No Data Change	423-T-14492	
L011_M87311	No Data Change	13245	
L011_M96110	No Data Change	13798	
L011_M99606	No Data Change	423-T-14713	
L011_N106930	No Data Change	111-21	
L011_P114188	No Data Change	423-T-14671	
L011_R11912	No Data Change	423-T-14758	
L011_R12606	No Data Change	423-T-14600	
L011_R15342	No Data Change	423-T-14661	
L011_R17951	No Data Change	12737	
L011_R17963	No Data Change	12737	
L011_R17966	No Data Change	12737	
L011_R18323	No Data Change	423-T-14682	
L011_R19821	No Data Change	13465	
L011_R22160	No Data Change	423-T-14738	
L011_R22523	No Data Change	423-T-14770	
L011_R24661	No Data Change	423-T-14698	
L011_R24825	No Data Change	423-T-14759	
L011_R25096	No Data Change	423-T-14686	
L011_R25882	No Data Change	423-T-14762	
L011_R25978	No Data Change	423-T-14292	
L011_R26034	No Data Change	423-T-14403	
L011_R26218	No Data Change	423-T-14292	
L011_R26476	No Data Change	13832	
L011_R27267	No Data Change	465-521	
L011_R27720	No Data Change	423-T-14705	
L011_R28853	No Data Change	423-T-14630	
L011_R28990	No Data Change	13112	
L011_R29028	No Data Change	423-T-14292	
L011_R30107	No Data Change	423-T-14686	
L011_R30481	No Data Change	423-T-14764	
L011_R31211	No Data Change	423-T-14763	
L011_R31566	No Data Change	423-T-14646	
L011_R35062	No Data Change	13851	
L011_R35548	No Data Change	423-T-14367	
L011_R36822	No Data Change	423-T-14246	
L011_R38502	No Data Change	13851	
L011_R39246	No Data Change	423-T-13984	
L011_R39536	No Data Change	423-T-14423	
L011_R40656	No Data Change	423-T-14382	
L011_R40662	No Data Change	423-T-14382	
L011_R41135	No Data Change	423-T-14753	
L011_R42010	No Data Change	423-T-14700	
L011_R44285	No Data Change	13188	
L011_R46294	No Data Change	423-T-14371	
L011_R46756	No Data Change	423-T-14769	
L011_R46757	No Data Change	423-T-14769	
L011_R47928	No Data Change	423-T-14513	
L011_R49252	No Data Change	423-T-14684	
L011_R49545	No Data Change	423-T-14690	
L011_R52021	No Data Change	423-T-14312	
L011_R53739	No Data Change	13188	
L011_R56591	No Data Change	423-T-14360	
L011_R57230	No Data Change	423-T-14768	
L011_R59125	No Data Change	423-T-14688	
L011_R59953	No Data Change	423-T-14719	
L011_R63114	No Data Change	423-T-14753	
L011_R76373	No Data Change	423-T-14765	
L011_R76379	No Data Change	423-T-14371	
L011_R76380	No Data Change	423-T-14371	
L011_R82208	No Data Change	423-T-13969	
L011_R89543	No Data Change	423-T-14328	
L011_R92260	No Data Change	423-T-14410	
L011_R92469	No Data Change	D-1-GN-24-000052	
L011_M310380	No Data Change	423-T-14553	
L011_M315667	No Data Change	423-T-14329	
L011_M315668	No Data Change	423-T-14329	
L011_M315669	No Data Change	423-T-14329	
L011_M315670	No Data Change	423-T-14329	
L011_R24747	No Data Change	2336-21	
L011_R49043	No Data Change	12716	
L011_R10942	No Data Change	D-1-GN-16-000809	
L011_R66635	No Data Change	423-T-13889	
L011_N113686	No Data Change	13680	
L011_N116309	No Data Change	13680	
L011_N116393	No Data Change	13680	
L011_N306324	No Data Change	13680	
L011_R24952	No Data Change	13375	
L011_R24960	No Data Change	13375	
L011_R66610	No Data Change	8988	
L011_M79761	No Data Change	12882	
L011_R11042	No Data Change	423-T-14777	
L011_R35191	No Data Change	423-T-14394	
L011_R44634	No Data Change	423-T-14774	
L011_M99556	No Data Change	12775	6/20/2018
L011_R21082	No Data Change	12684	6/20/2018
L011_M75567	No Data Change	12921	10/8/2020
L011_M77123	No Data Change	12810	10/8/2020
L011_P122300	No Data Change	13343	10/29/2020
L011_M69276	No Data Change	13550	3/11/2021
L011_M92214	No Data Change	13556	3/11/2021
L011_M93611	No Data Change	13558	8/10/2022
L011_M96085	No Data Change	13657	11/3/2022
L011_M109742	No Data Change	13535	3/29/2023
L011_M109767	No Data Change	12403	3/29/2023
L011_M93302	No Data Change	13823	3/29/2023
L011_R25477	No Data Change	13742	3/29/2023
L011_M87366	No Data Change	423-T-13950	8/30/2023
L011_R17715	No Data Change	13260	8/30/2023
L011_R44776	No Data Change	13213	9/27/2023
L011_R59512	No Data Change	423-T-14075	9/27/2023
L011_P111101	No Data Change	423-T-14126	3/27/2024
L011_R22298	No Data Change	2464-21	3/27/2024
L011_R26616	No Data Change	423-T-14315	4/17/2024
L011_M109750	No Data Change	13201	7/11/2024
L011_R76416	No Data Change	13445	7/11/2024
L011_M96221	No Data Change	13769	8/7/2024
L011_R39662	No Data Change	13769	8/7/2024
L011_R42376	No Data Change	423-T-14304	8/7/2024
L011_R42414	No Data Change	423-T-14304	8/7/2024
L011_M90704	No Data Change	423-T-14123	11/6/2024
L011_M86176	No Data Change	423-T-14068	3/20/2025
L011_R36382	No Data Change	423-T-14244	3/20/2025
L011_R36390	No Data Change	423-T-14244	3/20/2025
L011_R59952	No Data Change	423-T-14178	3/20/2025
L011_M68766	No Data Change	423-T-14366	5/7/2025
L011_M86763	No Data Change	423-T-14509	5/7/2025
L011_P126651	No Data Change	423-T-14530	5/7/2025
L011_P312672	No Data Change	423-T-14174	5/7/2025
L011_R36095	No Data Change	423-T-14136	5/7/2025
L011_R84300	No Data Change	423-T-14509	5/7/2025
L011_R30173	Remove Cause Number		
L011_R25859	Remove Cause Number		
L011_R25922	Remove Cause Number		
L011_R36302	Remove Cause Number		
L011_R37182	Remove Cause Number		
L011_R37814	Remove Cause Number		
L011_R38172	Remove Cause Number		
L011_R24218	Remove Cause Number		
L011_R24226	Remove Cause Number		
L011_R22522	Remove Cause Number		
L011_R23379	Remove Cause Number		
L011_R32166	Remove Cause Number		
L011_M105687	Remove Cause Number		
L011_M79188	Remove Cause Number		
L011_R39610	Remove Cause Number		
L011_R37669	Remove Cause Number		
L011_R28300	Remove Cause Number		
L011_R26577	Remove Cause Number		
L011_R22338	Remove Cause Number		
L011_R35222	Remove Cause Number		
L011_R36238	Remove Cause Number		
L011_R36318	Remove Cause Number		
L011_R26395	Remove Cause Number		
L011_R15779	Remove Cause Number		
L011_R29539	Remove Cause Number		
L011_R32464	Remove Cause Number		
L011_R34110	Remove Cause Number		
L011_R29515	Remove Cause Number		
L011_R29523	Remove Cause Number		
L011_R29531	Remove Cause Number		
L011_R35082	Remove Cause Number		
L011_R62340	Remove Cause Number		
L011_R22695	Remove Cause Number		
L011_R26107	Remove Cause Number		
L011_M93435	Remove Cause Number		
L011_R28580	Remove Cause Number		
L011_R28596	Remove Cause Number		
L011_R36613	Remove Cause Number		
L011_R12191	Remove Cause Number		
L011_R45708	Remove Cause Number		
L011_R15788	Remove Cause Number		
L011_R63690	Remove Cause Number		
L011_R29911	Remove Cause Number		
L011_R25042	Remove Cause Number		
L011_R28796	Remove Cause Number		
L011_R58743	Remove Cause Number		
L011_R24976	Remove Cause Number		
L011_R24984	Remove Cause Number		
L011_R35190	Remove Cause Number		
L011_M65718	Remove Cause Number		
L011_R28082	Remove Cause Number		
L011_R31427	Remove Cause Number		
L011_R28972	Remove Cause Number		
L011_R35061	Remove Cause Number		
L011_R44264	Remove Cause Number		
L011_R70277	Remove Cause Number		
L011_R38098	Remove Cause Number		
L011_R31944	Remove Cause Number		
L011_M116789	Remove Cause Number		
L011_R36924	Remove Cause Number		
L011_R36932	Remove Cause Number		
L011_R39660	Remove Cause Number		
L011_R22657	Remove Cause Number		
L011_R14830	Remove Cause Number		
L011_M96183	Remove Cause Number		
L011_R32130	Remove Cause Number		
L011_M90820	Remove Cause Number		
L011_R38942	Remove Cause Number		
L011_R70011	Remove Cause Number		
L011_R38731	Remove Cause Number		
L011_R23638	Remove Cause Number		
L011_R28132	Remove Cause Number		
L011_R25488	Remove Cause Number		
L011_R47554	Remove Cause Number		
L011_R49757	Remove Cause Number		
L011_R22666	Remove Cause Number		
L011_R22745	Remove Cause Number		
L011_R22753	Remove Cause Number		
L011_R22769	Remove Cause Number		
L011_M109753	Remove Cause Number		
L011_R49764	Remove Cause Number		
L011_R38833	Remove Cause Number		
L011_R38344	Remove Cause Number		
L011_R17936	Remove Cause Number		
L011_M86801	Remove Cause Number		
L011_R88080	Remove Cause Number		
L011_R27657	Remove Cause Number		
L011_R14499	Remove Cause Number		
L011_R27072	Remove Cause Number		
L011_M77138	Remove Cause Number		
L011_M95039	Remove Cause Number		
L011_R23562	Remove Cause Number		
L011_R94524	Remove Cause Number		
L011_R37012	Remove Cause Number		
L011_M87014	Remove Cause Number		
L011_R35430	Remove Cause Number		
L011_R36428	Remove Cause Number		
L011_R71004	Remove Cause Number		
L011_R28266	Remove Cause Number		
L011_R17945	Remove Cause Number		
L011_R17954	Remove Cause Number		
L011_R42923	Remove Cause Number		
L011_R72422	Remove Cause Number		
L011_R28510	Remove Cause Number		
L011_R39853	Remove Cause Number		
L011_R76898	Remove Cause Number		
L011_M118161	Remove Cause Number		
L011_R24368	Remove Cause Number		
L011_R28066	Remove Cause Number		
L011_R18406	Remove Cause Number		
L011_R17930	Remove Cause Number		
L011_M93459	Remove Cause Number		
L011_R19396	Remove Cause Number		
L011_R28923	Remove Cause Number		
L011_R11861	Remove Cause Number		
L011_R23643	Remove Cause Number		
L011_R28532	Remove Cause Number		
L011_R28540	Remove Cause Number		
L011_R36638	Remove Cause Number		
L011_R61442	Remove Cause Number		
L011_M96175	Remove Cause Number		
L011_R23487	Remove Cause Number		
L011_R11942	Remove Cause Number		
L011_R30355	Remove Cause Number		
L011_R39831	Remove Cause Number		
L011_R39832	Remove Cause Number		
L011_R35590	Remove Cause Number		
L011_R35519	Remove Cause Number		
L011_R84068	Remove Cause Number		
L011_R72288	Remove Cause Number		
L011_M123784	Remove Cause Number		
L011_P108196	Remove Cause Number		
L011_R36621	Remove Cause Number		
L011_R70999	Remove Cause Number		
L011_R37958	Remove Cause Number		
L011_R22733	Remove Cause Number		
L011_R32062	Remove Cause Number		
L011_R28939	Remove Cause Number		
L011_R31183	Remove Cause Number		
L011_R27484	Remove Cause Number		
L011_R36796	Remove Cause Number		
L011_R120792	Remove Cause Number		
L011_R23865	Remove Cause Number		
L011_R402518	Remove Cause Number		
L011_R75029	Remove Cause Number		
L011_R129026	Remove Cause Number		
L011_R42548	Remove Cause Number		
L011_R112143	Remove Cause Number		
L011_R34404	Remove Cause Number		
L011_R27475	Remove Cause Number		
L011_R27483	Remove Cause Number		
L011_R34868	Remove Cause Number		
L011_M99030	Remove Cause Number		
L011_M119575	Remove Cause Number		
L011_R35836	Remove Cause Number		
L011_R37269	Remove Cause Number		
L011_R32567	Remove Cause Number		
L011_R32080	Remove Cause Number		
L011_R25600	Remove Cause Number		
L011_R33020	Remove Cause Number		
L011_R35616	Remove Cause Number		
L011_R16868	Remove Cause Number		
L011_R37554	Remove Cause Number		
L011_R13037	Remove Cause Number		
L011_R51741	Remove Cause Number		
L011_R46751	Remove Cause Number		
L011_R29395	Remove Cause Number		
L011_R36695	Remove Cause Number		
L011_R20953	Remove Cause Number		
L011_M120373	Remove Cause Number		
L011_R37332	Remove Cause Number		
L011_M122889	Remove Cause Number		
L011_R16931	Remove Cause Number		
L011_M79093	Remove Cause Number		
L011_M117895	Remove Cause Number		
L011_R20132	Remove Cause Number		
L011_R24781	Remove Cause Number		
L011_R29524	Remove Cause Number		
L011_R30705	Remove Cause Number		
L011_R69750	Remove Cause Number		
L011_R69757	Remove Cause Number		
L011_R69777	Remove Cause Number		
L011_M120187	Remove Cause Number		
L011_R34412	Remove Cause Number		
L011_M60611	Remove Cause Number		
L011_M81161	Remove Cause Number		
L011_M55150	Remove Cause Number		
L011_R21829	Remove Cause Number		
L011_M98988	Remove Cause Number		
L011_P86531	Remove Cause Number		
L011_M117187	Remove Cause Number		
L011_M114715	Remove Cause Number		
L011_P113250	Remove Cause Number		
L011_P113255	Remove Cause Number		
L011_P113263	Remove Cause Number		
L011_P113270	Remove Cause Number		
L011_P116731	Remove Cause Number		
L011_P116735	Remove Cause Number		
L011_R83123	Remove Cause Number		
L011_M103492	Remove Cause Number		
L011_M125449	Remove Cause Number		
L011_R53940	Remove Cause Number		
L011_R19717	Remove Cause Number		
L011_R24265	Remove Cause Number		
L011_R23253	Remove Cause Number		
L011_P129361	Remove Cause Number		
L011_R27264	Remove Cause Number		
L011_R30545	Remove Cause Number		
L011_R44906	Remove Cause Number		
L011_R30946	Remove Cause Number		
L011_R59130	Remove Cause Number		
L011_R59131	Remove Cause Number		
L011_R26051	Remove Cause Number		
L011_M87306	Remove Cause Number		
L011_M85337	Remove Cause Number		
L011_M74040	Remove Cause Number		
L011_M105306	Remove Cause Number		
L011_M72950	Remove Cause Number		
L011_M108397	Remove Cause Number		
L011_M105290	Remove Cause Number		
L011_M115438	Remove Cause Number		
L011_M98121	Remove Cause Number		
L011_R28204	Remove Cause Number		
L011_M88572	Remove Cause Number		
L011_R11120	Remove Cause Number		
L011_R104071	Remove Cause Number		
L011_R51572	Remove Cause Number		
L011_R49587	Remove Cause Number		
L011_R16583	Remove Cause Number		
L011_R49726	Remove Cause Number		
L011_R23984	Remove Cause Number		
L011_R25890	Remove Cause Number		
L011_R27586	Remove Cause Number		
L011_R28172	Remove Cause Number		
L011_R28548	Remove Cause Number		
L011_R24756	Remove Cause Number		
L011_R35962	Remove Cause Number		
L011_R16709	Remove Cause Number		
L011_M95894	Remove Cause Number		
L011_M63092	Remove Cause Number		
L011_P116987	Remove Cause Number		
L011_R29468	Remove Cause Number		
L011_R24864	Remove Cause Number		
L011_R21229	Remove Cause Number		
L011_M118081	Remove Cause Number		
L011_M91733	Remove Cause Number		
L011_R30665	Remove Cause Number		
L011_M118333	Remove Cause Number		
L011_M309023	Remove Cause Number		
L011_R37229	Remove Cause Number		
L011_M311748	Remove Cause Number		
L011_R17759	Remove Cause Number		
L011_R17818	Remove Cause Number		
L011_P316004	Remove Cause Number		
L011_R21735	Remove Cause Number		
L011_M310329	Remove Cause Number		
L011_R24702	Remove Cause Number		
L011_R22138	Remove Cause Number		
L011_M103214	Remove Cause Number		
L011_R15989	Remove Cause Number		
L011_M103525	Remove Cause Number		
L011_P111291	Remove Cause Number		
L011_P129334	Remove Cause Number		
L011_P96644	Remove Cause Number		
L011_M310444	Remove Cause Number		
L011_R16228	Remove Cause Number		
L011_M118084	Remove Cause Number		
L011_R34109	Remove Cause Number		
L011_R62710	Remove Cause Number		
L011_R33944	Remove Cause Number		
L011_R16190	Remove Cause Number		
L011_R87063	Remove Cause Number		
L011_R90727	Remove Cause Number		
L011_R19678	Remove Cause Number		
L011_R32155	Remove Cause Number		
L011_R20641	Remove Cause Number		
L011_R36366	Remove Cause Number		
L011_R32838	Remove Cause Number		
L011_R54843	Remove Cause Number		
L011_R28202	Remove Cause Number		
L011_M114751	Remove Cause Number		
L011_R23144	Remove Cause Number		
L011_R46341	Remove Cause Number		
L011_M312667	Remove Cause Number		
L011_R33565	Remove Cause Number		
L011_M95854	Remove Cause Number		
L011_M130669	Remove Cause Number		
L011_R40608	Remove Cause Number		
L011_M130738	Remove Cause Number		
L011_R130298	Remove Cause Number		
L011_M309050	Remove Cause Number		
L011_R80464	Remove Cause Number		
L011_M70341	Remove Cause Number		
L011_R23436	Remove Cause Number		
L011_R53169	Remove Cause Number		
L011_R57172	Remove Cause Number		
L011_M119396	Remove Cause Number		
L011_M127835	Remove Cause Number		
L011_R27047	Remove Cause Number		
L011_P68858	Remove Cause Number		
L011_P92589	Remove Cause Number		
L011_R125008	Remove Cause Number		
L011_R37630	Remove Cause Number		
L011_R19552	Remove Cause Number		
L011_M122870	Remove Cause Number		
L011_R57823	Remove Cause Number		
L011_R455353	Remove Cause Number		
L011_R455189	Remove Cause Number		
L011_R455317	Remove Cause Number		
L011_R84428	Remove Cause Number		
L011_R35268	Remove Cause Number		
L011_R40535	Remove Cause Number		
L011_M105570	Remove Cause Number		
L011_R124863	Remove Cause Number		
L011_R124868	Remove Cause Number		
L011_R13496	Remove Cause Number		
L011_R455152	Remove Cause Number		
L011_R118275	Remove Cause Number		
L011_R42135	Remove Cause Number		
L011_M130739	Remove Cause Number		
L011_M83174	Remove Cause Number		
L011_R25112	Remove Cause Number		
L011_P126431	Remove Cause Number		
L011_R17994	Remove Cause Number		
L011_R53426	Remove Cause Number		
L011_R41394	Remove Cause Number		
L011_R35714	Remove Cause Number		
L011_R63352	Remove Cause Number		
L011_R85064	Remove Cause Number		
L011_R27998	Remove Cause Number		
L011_R10493	Remove Cause Number		
L011_M97988	Remove Cause Number		
L011_R128062	Remove Cause Number		
L011_R52599	Remove Cause Number		
L011_R17694	Remove Cause Number		
L011_R108425	Remove Cause Number		
L011_R46371	Remove Cause Number		
L011_R56861	Remove Cause Number		
L011_R122692	Remove Cause Number		
L011_M98672	Remove Cause Number		
L011_R66459	Remove Cause Number		
L011_R39681	Remove Cause Number		
L011_R33358	Remove Cause Number		
L011_R12658	Remove Cause Number		
L011_R51928	Remove Cause Number		
L011_R21792	Remove Cause Number		
L011_M315096	Remove Cause Number		
L011_R484010	Remove Cause Number		
L011_R484139	Remove Cause Number		
L011_R484603	Remove Cause Number		
L011_R118273	Remove Cause Number		
L011_R33976	Remove Cause Number		
L011_R82173	Remove Cause Number		
L011_R94553	Remove Cause Number		
L011_P82114	Remove Cause Number		
L011_R62683	Remove Cause Number		
L011_R25003	Remove Cause Number		
L011_R455664	Remove Cause Number		
L011_R22986	Remove Cause Number		
L011_R24339	Remove Cause Number		
L011_R24347	Remove Cause Number		
L011_R25697	Remove Cause Number		
L011_R36414	Remove Cause Number		
L011_M309070	Remove Cause Number		
L011_R31525	Remove Cause Number		
L011_R25151	Remove Cause Number		
L011_R97756	Remove Cause Number		
L011_R97761	Remove Cause Number		
L011_M79114	Remove Cause Number		
L011_R20032	Remove Cause Number		
L011_M81910	Remove Cause Number		
L011_M312558	Remove Cause Number		
L011_N106689	Remove Cause Number		
L011_R16185	Remove Cause Number		
L011_R37583	Remove Cause Number		
L011_R68567	Remove Cause Number		
L011_M56590	Remove Cause Number		
L011_R59121	Remove Cause Number		
L011_N113552	Remove Cause Number		
L011_M62565	Remove Cause Number		
L011_M72558	Remove Cause Number		
L011_M79763	Remove Cause Number		
L011_M96217	Remove Cause Number		
L011_R64332	Remove Cause Number		
L011_R28951	Remove Cause Number		
L011_R39474	Remove Cause Number		
L011_R53897	Remove Cause Number		
L011_R402534	Remove Cause Number		
L011_M112411	Remove Cause Number		
L011_M79110	Remove Cause Number		
L011_R21916	Remove Cause Number		
L011_R22737	Remove Cause Number		
L011_R23767	Remove Cause Number		
L011_R24879	Remove Cause Number		
L011_R32165	Remove Cause Number		
L011_R35267	Remove Cause Number		
L011_R36624	Remove Cause Number		
L011_R77794	Remove Cause Number		
L011_R25632	Remove Cause Number		
L011_R16663	Remove Cause Number		
L011_R24047	Remove Cause Number		
L011_R50376	Remove Cause Number		
L011_R30725	Remove Cause Number		
L011_M127827	Use Previous Values	13353	8/10/2022
L011_P312092	Use Previous Values	423-T-14009	11/9/2023
L011_M104101	Use Previous Values	423-T-13972	
L011_R41972	Use Previous Values	423-T-14105	
L011_R61830	Use Previous Values	423-T-14643";
    }
}