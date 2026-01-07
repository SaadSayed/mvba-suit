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
    public class RavenDataUpdater_0076_Fix_Last_Action_Info_on_accounts_Jurisdiction_group_2 : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0076_Fix_Last_Action_Info_on_accounts_Jurisdiction_group_2(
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
            
            var numUpdated = 0;
            var numRemoveSuitInfo = 0;
            var numRemoveJudgmentDate = 0;
            var numUpdateJudgmentDate = 0;
            var numUsePreviousValues = 0;
            var numPreviousCauseUpdateJudgment = 0;
            {
                foreach (var grp in LoadEnterprisePropertyAccounts(changeLookup.Keys).InSetsOf(1000))
                {
                    using (var session = _ravenDbRepository.OpenSessionForUpdate)
                    {
                        session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(10), throwOnTimeout: false);
                        foreach (var account in grp)
                        {
                            var changeRequest = changeLookup[account.EnterprisePropertyAccountId];
                            switch (changeRequest.Item2)
                            {
                                case "Previous Cause/Update Judgment":
                                    account.SetSuitCauseNumber(changeRequest.Item3, InformationSource.MVBA);
                                    account.SetJudgmentDate(!string.IsNullOrEmpty(changeRequest.Item4) ? changeRequest.Item4.ToDateTime() : (DateTime?)null, InformationSource.MVBA);
                                    numPreviousCauseUpdateJudgment++;
                                    break;
                                case "Remove Suit Info":
                                    account.SetSuitCauseNumber(null, InformationSource.MVBA);
                                    account.SetJudgmentDate(null, InformationSource.MVBA);
                                    numRemoveSuitInfo++;
                                    break;
                                case "Remove Judgment Date":
                                    account.SetJudgmentDate(null, InformationSource.MVBA);
                                    numRemoveJudgmentDate++;
                                    break;
                                case "Update Judgment Date":
                                    account.SetJudgmentDate(!string.IsNullOrEmpty(changeRequest.Item4) ? changeRequest.Item4.ToDateTime() : (DateTime?)null, InformationSource.MVBA);
                                    numUpdateJudgmentDate++;
                                    break;
                                case "Use Previous Values":
                                    account.SetSuitCauseNumber(changeRequest.Item3, InformationSource.MVBA);
                                    account.SetJudgmentDate(!string.IsNullOrEmpty(changeRequest.Item4) ? changeRequest.Item4.ToDateTime() : (DateTime?)null, InformationSource.MVBA);
                                    numUsePreviousValues++;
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

            Console.WriteLine("Previous Cause/Update Judgment changed "+ numPreviousCauseUpdateJudgment + " accounts.");
            Console.WriteLine("Remove Suit Info changed " + numRemoveSuitInfo + " accounts.");
            Console.WriteLine("Remove Judgment Date changed " + numRemoveJudgmentDate + " accounts.");
            Console.WriteLine("Update Judgment Date changed " + numUpdateJudgmentDate + " accounts.");
            Console.WriteLine("Use Previous Values changed " + numUsePreviousValues + " accounts.");
            Console.WriteLine("In total, updated "+numUpdated+" accounts.");
            Console.WriteLine(GetType().Name + " ends...");
        }



        private IEnumerable<EnterprisePropertyAccount> LoadEnterprisePropertyAccounts(IEnumerable<string> distinctEnterprisePropertyAccountIds)
        {
            foreach (var group in distinctEnterprisePropertyAccountIds.InSetsOf(512)) // bugz: 49959
            {
                Dictionary<string, EnterprisePropertyAccount> accounts;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    accounts = session.Load<EnterprisePropertyAccount>(group.Select(x => x));
                }

                foreach (var account in accounts.Where(x => !(x.Value is null)))
                {
                    yield return account.Value;
                }
            }
        }

        private const string CHANGES = @"L021_000000010115	Remove Suit Info		
L021_000000010200	Remove Suit Info		
L021_000000011265	Remove Suit Info		
L021_000000011692	Remove Suit Info		
L021_000000011698	No Data Change	23-001570-CV-272	
L021_000000011699	Remove Suit Info		
L021_000000011701	Remove Suit Info		
L021_000000011702	No Data Change	24-002407-CV-85	
L021_000000012222	Remove Suit Info		
L021_000000012722	Remove Suit Info		
L021_000000013607	No Data Change	22-002124-CV-472	
L021_000000013965	No Data Change	24-001814-CV-472	
L021_000000014479	No Data Change	24-000992-CV-472	
L021_000000014491	Remove Suit Info		
L021_000000015060	Remove Suit Info		
L021_000000015061	Remove Suit Info		
L021_000000015150	No Data Change	22-002124-CV-472	
L021_000000015693	Remove Suit Info		
L021_000000015707	Remove Judgment Date	24-000622-CV-272	
L021_000000015867	No Data Change	24-001810-CV-472	
L021_000000015941	No Data Change	24-002391-CV-472	4/16/2025
L021_000000016259	Remove Suit Info		
L021_000000017114	Remove Suit Info		
L021_000000017469	Remove Suit Info		
L021_000000017482	Remove Suit Info		
L021_000000017483	Remove Suit Info		
L021_000000017516	Remove Suit Info		
L021_000000017529	No Data Change	22-002124-CV-472	
L021_000000017532	Remove Suit Info		
L021_000000017533	Remove Suit Info		
L021_000000017668	No Data Change	24-002760-CV-472	
L021_000000017674	Remove Suit Info		
L021_000000017683	Remove Suit Info		
L021_000000017889	Remove Suit Info		
L021_000000017891	Remove Suit Info		
L021_000000017976	Remove Suit Info		
L021_000000017996	Remove Suit Info		
L021_000000017997	Remove Suit Info		
L021_000000018016	Remove Suit Info		
L021_000000018017	Remove Suit Info		
L021_000000018018	Remove Suit Info		
L021_000000018056	No Data Change	22-002780-CV-85	
L021_000000018057	No Data Change	22-002780-CV-85	
L021_000000018147	Remove Suit Info		
L021_000000018377	No Data Change	24-000174-CV-272	12/18/2024
L021_000000018378	No Data Change	24-000174-CV-272	12/18/2024
L021_000000018387	Remove Suit Info		
L021_000000019447	No Data Change	21-001163-CV-361	
L021_000000019839	Remove Suit Info		
L021_000000019873	Remove Suit Info		
L021_000000019874	Remove Suit Info		
L021_000000019911	Remove Suit Info		
L021_000000019954	Remove Suit Info		
L021_000000019965	Remove Suit Info		
L021_000000020202	No Data Change	24-002769-CV-272	
L021_000000020226	Remove Suit Info		
L021_000000020291	Remove Suit Info		
L021_000000020324	No Data Change	22-000035-CV-272	
L021_000000020329	No Data Change	22-000035-CV-272	
L021_000000020335	No Data Change	23-001425-CV-272	
L021_000000020351	No Data Change	22-001969-CV-85	
L021_000000020359	No Data Change	24-001892-CV-85	
L021_000000020360	No Data Change	22-000035-CV-272	
L021_000000020361	No Data Change	24-001892-CV-85	
L021_000000020437	Remove Suit Info		
L021_000000020439	Remove Suit Info		
L021_000000020440	Remove Suit Info		
L021_000000020441	Remove Suit Info		
L021_000000020471	Remove Suit Info		
L021_000000020502	Remove Suit Info		
L021_000000020845	No Data Change	22-000035-CV-272	
L021_000000020846	Remove Suit Info		
L021_000000020874	Remove Suit Info		
L021_000000021098	Remove Suit Info		
L021_000000021354	Remove Suit Info		
L021_000000021361	Remove Suit Info		
L021_000000021364	No Data Change	22-002403-CV-85	1/24/2024
L021_000000021382	Remove Suit Info		
L021_000000021388	Remove Suit Info		
L021_000000021441	Remove Suit Info		
L021_000000021442	Remove Suit Info		
L021_000000021486	Remove Suit Info		
L021_000000021501	Remove Suit Info		
L021_000000021502	Remove Suit Info		
L021_000000021511	No Data Change	22-002669-CV-272	
L021_000000021516	Remove Suit Info		
L021_000000021535	No Data Change	22-000403-CV-472	
L021_000000021556	No Data Change	23-001564-CV-85	4/16/2025
L021_000000021566	Remove Suit Info		
L021_000000021579	Remove Suit Info		
L021_000000021580	No Data Change	22-002712-CV-472	
L021_000000021605	Remove Suit Info		
L021_000000021625	Use Previous Values	10-001507-CV-361	11/15/2010
L021_000000021667	Remove Suit Info		
L021_000000021844	Remove Suit Info		
L021_000000022006	No Data Change	25-000875-CV-472	
L021_000000022143	Remove Suit Info		
L021_000000022202	No Data Change	22-002124-CV-472	
L021_000000022279	Remove Suit Info		
L021_000000022294	Remove Suit Info		
L021_000000022298	Remove Suit Info		
L021_000000022310	No Data Change	23-000135-CV-272	5/20/2024
L021_000000022355	No Data Change	23-000703-CV-85	
L021_000000022359	Remove Suit Info		
L021_000000022363	No Data Change	22-002124-CV-472	
L021_000000022365	Remove Suit Info		
L021_000000022366	Remove Suit Info		
L021_000000022381	Remove Suit Info		
L021_000000022409	No Data Change	24-000633-CV-472	
L021_000000022457	Remove Suit Info		
L021_000000022559	No Data Change	24-001671-CV-472	
L021_000000022666	Remove Suit Info		
L021_000000022673	No Data Change	19-000808-CV-361	8/18/2022
L021_000000022682	Remove Suit Info		
L021_000000022736	No Data Change	25-001111-CV-85	
L021_000000022756	Remove Suit Info		
L021_000000022784	Remove Suit Info		
L021_000000022936	Remove Suit Info		
L021_000000022940	Remove Suit Info		
L021_000000022945	Remove Suit Info		
L021_000000022995	No Data Change	23-000430-CV-472	
L021_000000023052	Remove Suit Info		
L021_000000023091	No Data Change	23-000430-CV-472	
L021_000000023092	No Data Change	23-000430-CV-472	
L021_000000023093	No Data Change	23-000430-CV-472	
L021_000000023095	No Data Change	23-000430-CV-472	
L021_000000023096	No Data Change	23-000430-CV-472	
L021_000000023177	Remove Suit Info		
L021_000000023186	Remove Suit Info		
L021_000000023234	Remove Suit Info		
L021_000000023256	No Data Change	23-000430-CV-472	
L021_000000023262	Use Previous Values	21-000968-CV-272	
L021_000000023271	Remove Suit Info		
L021_000000023291	Remove Suit Info		
L021_000000024259	Remove Suit Info		
L021_000000024273	No Data Change	22-000035-CV-272	
L021_000000024275	No Data Change	22-000035-CV-272	
L021_000000024278	No Data Change	22-000035-CV-272	
L021_000000024279	Remove Suit Info		
L021_000000024280	No Data Change	22-000035-CV-272	
L021_000000024287	Remove Suit Info		
L021_000000024381	Remove Suit Info		
L021_000000024640	Remove Suit Info		
L021_000000024728	No Data Change	24-001061-CV-85	
L021_000000024749	No Data Change	24-000633-CV-472	
L021_000000024763	Remove Suit Info		
L021_000000024764	Remove Suit Info		
L021_000000025035	Remove Suit Info		
L021_000000025562	Remove Suit Info		
L021_000000025563	Remove Suit Info		
L021_000000025567	Remove Suit Info		
L021_000000025603	Remove Suit Info		
L021_000000025621	Remove Suit Info		
L021_000000025629	Remove Suit Info		
L021_000000025681	Remove Suit Info		
L021_000000025718	Remove Suit Info		
L021_000000025787	Remove Suit Info		
L021_000000026396	Remove Suit Info		
L021_000000026398	Remove Suit Info		
L021_000000026399	Remove Suit Info		
L021_000000026481	Remove Suit Info		
L021_000000026526	Remove Suit Info		
L021_000000026527	Remove Suit Info		
L021_000000026574	No Data Change	22-002280-CV-85	
L021_000000026583	Remove Suit Info		
L021_000000027185	No Data Change	25-001139-CV-361	
L021_000000027228	Remove Suit Info		
L021_000000027245	Remove Suit Info		
L021_000000027301	No Data Change	23-000289-CV-85	5/20/2024
L021_000000028252	No Data Change	22-002669-CV-272	
L021_000000028421	Remove Suit Info		
L021_000000028423	Remove Suit Info		
L021_000000028617	Remove Suit Info		
L021_000000028691	Remove Suit Info		
L021_000000028726	Remove Suit Info		
L021_000000028734	Remove Suit Info		
L021_000000028798	Remove Suit Info		
L021_000000028811	Remove Suit Info		
L021_000000028852	No Data Change	22-002124-CV-472	
L021_000000028866	No Data Change	23-001251-CV-272	12/18/2024
L021_000000029161	Remove Suit Info		
L021_000000029170	No Data Change	21-000538-CV-361	
L021_000000029420	Remove Suit Info		
L021_000000029513	No Data Change	23-001310-CV-85	
L021_000000029633	Remove Suit Info		
L021_000000029866	Remove Suit Info		
L021_000000029872	Remove Suit Info		
L021_000000030199	Remove Suit Info		
L021_000000030203	Remove Suit Info		
L021_000000030204	Remove Suit Info		
L021_000000030208	Remove Suit Info		
L021_000000030210	Remove Suit Info		
L021_000000030211	Remove Suit Info		
L021_000000030222	Remove Suit Info		
L021_000000030239	No Data Change	24-001240-CV-472	1/13/2025
L021_000000030257	Remove Suit Info		
L021_000000030284	Remove Suit Info		
L021_000000030291	Remove Suit Info		
L021_000000030507	Remove Suit Info		
L021_000000030712	Remove Suit Info		
L021_000000031151	Remove Suit Info		
L021_000000031154	Remove Suit Info		
L021_000000031230	Remove Suit Info		
L021_000000031414	No Data Change	22-002124-CV-472	
L021_000000031430	Remove Suit Info		
L021_000000031693	Remove Suit Info		
L021_000000031694	Remove Suit Info		
L021_000000031707	No Data Change	24-001262-CV-85	
L021_000000031721	Remove Suit Info		
L021_000000031742	Remove Suit Info		
L021_000000031772	Remove Suit Info		
L021_000000031792	Remove Suit Info		
L021_000000031815	Remove Suit Info		
L021_000000031882	Remove Suit Info		
L021_000000031979	Remove Suit Info		
L021_000000032458	No Data Change	22-002124-CV-472	
L021_000000032459	No Data Change	22-002124-CV-472	
L021_000000032465	Remove Suit Info		
L021_000000032519	Remove Suit Info		
L021_000000032571	Remove Suit Info		
L021_000000032590	Remove Suit Info		
L021_000000032606	Remove Suit Info		
L021_000000032682	Remove Suit Info		
L021_000000033019	No Data Change	19-002764-CV-472	
L021_000000033194	Remove Suit Info		
L021_000000033195	Remove Suit Info		
L021_000000033196	Remove Suit Info		
L021_000000033215	Remove Suit Info		
L021_000000033295	Remove Suit Info		
L021_000000033333	No Data Change	24-002536-CV-472	
L021_000000033668	Remove Suit Info		
L021_000000033683	Remove Suit Info		
L021_000000033702	Remove Suit Info		
L021_000000033752	Remove Suit Info		
L021_000000033846	Remove Suit Info		
L021_000000034328	Remove Suit Info		
L021_000000034383	Remove Suit Info		
L021_000000034481	Remove Suit Info		
L021_000000034612	No Data Change	21-000979-CV-272	
L021_000000034984	Remove Suit Info		
L021_000000035031	Remove Suit Info		
L021_000000035125	Remove Suit Info		
L021_000000035741	Remove Suit Info		
L021_000000035757	Remove Suit Info		
L021_000000036643	Remove Suit Info		
L021_000000036697	No Data Change	24-001059-CV-472	
L021_000000036704	No Data Change	21-001724-CV-85	
L021_000000036726	No Data Change	23-001551-CV-85	1/13/2025
L021_000000036733	No Data Change	25-000083-CV-472	
L021_000000036934	No Data Change	22-002779-CV-272	5/20/2024
L021_000000036962	Remove Suit Info		
L021_000000037292	Remove Suit Info		
L021_000000037642	No Data Change	23-000320-CV-472	
L021_000000037759	Remove Suit Info		
L021_000000037760	Remove Suit Info		
L021_000000037811	Remove Suit Info		
L021_000000038061	No Data Change	24-003161-CV-272	
L021_000000038077	No Data Change	24-002650-CV-85	
L021_000000038234	No Data Change	23-000934-CV-85	
L021_000000038428	Remove Suit Info		
L021_000000038775	Remove Suit Info		
L021_000000038784	Remove Suit Info		
L021_000000038929	No Data Change	24-001820-CV-472	
L021_000000038957	Remove Suit Info		
L021_000000038962	Remove Suit Info		
L021_000000038988	Remove Suit Info		
L021_000000039399	Remove Suit Info		
L021_000000039411	No Data Change	24-003279-CV-472	
L021_000000039576	Remove Suit Info		
L021_000000039594	No Data Change	23-000300-CV-85	
L021_000000039666	No Data Change	24-002178-CV-472	
L021_000000039671	No Data Change	24-002178-CV-472	
L021_000000039718	No Data Change	20-002647-CV-272	9/27/2022
L021_000000039747	Remove Judgment Date	24-000633-CV-472	
L021_000000039883	Remove Suit Info		
L021_000000039934	Remove Suit Info		
L021_000000039952	No Data Change	22-002124-CV-472	
L021_000000039976	No Data Change	24-002970-CV-85	
L021_000000040311	No Data Change	20-002028-CV-272	
L021_000000040326	Remove Suit Info		
L021_000000040327	Remove Suit Info		
L021_000000040557	Remove Suit Info		
L021_000000040631	Remove Suit Info		
L021_000000040855	Remove Suit Info		
L021_000000040901	Remove Suit Info		
L021_000000041187	Remove Suit Info		
L021_000000041193	Remove Suit Info		
L021_000000041211	No Data Change	24-001235-CV-85	
L021_000000041213	Remove Suit Info		
L021_000000041268	Remove Suit Info		
L021_000000041574	Remove Suit Info		
L021_000000041684	Remove Suit Info		
L021_000000042015	No Data Change	24-001415-CV-85	1/13/2025
L021_000000042841	Remove Suit Info		
L021_000000044113	No Data Change	24-002473-CV-472	
L021_000000044505	Remove Suit Info		
L021_000000044655	No Data Change	22-000035-CV-272	
L021_000000044658	Remove Suit Info		
L021_000000044687	Remove Suit Info		
L021_000000044692	Remove Suit Info		
L021_000000044710	Remove Suit Info		
L021_000000044711	No Data Change	22-003003-CV-85	
L021_000000044719	Remove Suit Info		
L021_000000044747	Remove Suit Info		
L021_000000045056	Remove Suit Info		
L021_000000045057	Remove Suit Info		
L021_000000045202	Remove Suit Info		
L021_000000045303	No Data Change	24-002986-CV-472	
L021_000000046369	Remove Suit Info		
L021_000000046567	Remove Suit Info		
L021_000000046582	Remove Suit Info		
L021_000000046689	Remove Suit Info		
L021_000000046696	Remove Suit Info		
L021_000000046771	No Data Change	22-002749-CV-272	
L021_000000046786	Remove Suit Info		
L021_000000046790	Remove Suit Info		
L021_000000046842	No Data Change	21-002726-CV-361	6/13/2023
L021_000000046895	Remove Suit Info		
L021_000000046912	Remove Suit Info		
L021_000000046922	Remove Suit Info		
L021_000000046932	Remove Suit Info		
L021_000000046933	Remove Suit Info		
L021_000000046941	Remove Suit Info		
L021_000000046943	Remove Suit Info		
L021_000000046961	No Data Change	24-001906-CV-472	
L021_000000046970	Remove Suit Info		
L021_000000046981	No Data Change	21-000780-CV-472	
L021_000000047292	No Data Change	25-000878-CV-85	
L021_000000047636	Remove Judgment Date	24-000633-CV-472	
L021_000000048031	Remove Suit Info		
L021_000000048529	Remove Suit Info		
L021_000000048538	Remove Suit Info		
L021_000000048658	Remove Suit Info		
L021_000000049050	No Data Change	24-002395-CV-85	
L021_000000050052	Remove Suit Info		
L021_000000050442	Remove Suit Info		
L021_000000050754	Remove Suit Info		
L021_000000050887	Remove Suit Info		
L021_000000050888	Remove Suit Info		
L021_000000050924	No Data Change	23-001311-CV-272	
L021_000000050932	No Data Change	24-002970-CV-85	
L021_000000051096	Remove Suit Info		
L021_000000051115	Remove Suit Info		
L021_000000051199	No Data Change	22-002124-CV-472	
L021_000000060366	Remove Suit Info		
L021_000000060686	Remove Suit Info		
L021_000000060967	No Data Change	17-000162-CV-272	8/8/2018
L021_000000060970	No Data Change	24-001897-CV-85	
L021_000000072506	No Data Change	11-003386-CV-272	6/25/2012
L021_000000072523	Remove Suit Info		
L021_000000073335	Remove Suit Info		
L021_000000076205	Remove Suit Info		
L021_000000076843	Remove Suit Info		
L021_000000077283	Remove Suit Info		
L021_000000077296	Remove Suit Info		
L021_000000077805	Remove Suit Info		
L021_000000079060	Remove Suit Info		
L021_000000079617	Remove Suit Info		
L021_000000080154	No Data Change	24-001059-CV-472	
L021_000000080720	Remove Suit Info		
L021_000000080777	No Data Change	23-000584-CV-472	
L021_000000081381	Remove Suit Info		
L021_000000081396	No Data Change	24-000633-CV-472	
L021_000000081411	No Data Change	24-000633-CV-472	
L021_000000081415	No Data Change	24-000633-CV-472	
L021_000000081537	No Data Change	24-000633-CV-472	
L021_000000082823	No Data Change	21-003201-CV-85	
L021_000000083757	Remove Suit Info		
L021_000000085008	Remove Suit Info		
L021_000000085266	Remove Suit Info		
L021_000000086237	Remove Suit Info		
L021_000000086702	Remove Suit Info		
L021_000000088224	No Data Change	23-000416-CV-272	8/28/2024
L021_000000088235	No Data Change	23-003462-CV-272	
L021_000000088788	No Data Change	24-001239-CV-472	
L021_000000089142	Remove Suit Info		
L021_000000089244	Remove Suit Info		
L021_000000089329	Remove Suit Info		
L021_000000090756	Remove Suit Info		
L021_000000090810	No Data Change	24-001058-CV-472	
L021_000000090827	No Data Change	24-000994-CV-472	9/24/2024
L021_000000090927	Remove Suit Info		
L021_000000091252	Remove Suit Info		
L021_000000091506	No Data Change	23-000419-CV-472	8/28/2024
L021_000000091637	Remove Suit Info		
L021_000000091812	Remove Suit Info		
L021_000000092024	No Data Change	17-002372-CV-85	
L021_000000092335	Remove Suit Info		
L021_000000092336	Remove Suit Info		
L021_000000092544	Remove Suit Info		
L021_000000092698	Remove Suit Info		
L021_000000092767	Remove Suit Info		
L021_000000093872	Remove Suit Info		
L021_000000094064	Remove Suit Info		
L021_000000094708	No Data Change	23-000208-CV-272	5/20/2024
L021_000000094854	Remove Suit Info		
L021_000000094912	No Data Change	22-000880-CV-272	10/20/2022
L021_000000095041	No Data Change	24-000992-CV-472	
L021_000000095588	No Data Change	23-000609-CV-272	9/24/2024
L021_000000095822	Remove Suit Info		
L021_000000095859	Remove Suit Info		
L021_000000095930	Remove Suit Info		
L021_000000095978	No Data Change	24-000992-CV-472	
L021_000000096408	Remove Suit Info		
L021_000000096451	Remove Suit Info		
L021_000000096484	No Data Change	22-001501-CV-272	8/2/2023
L021_000000096515	Remove Suit Info		
L021_000000097079	Remove Suit Info		
L021_000000097234	No Data Change	23-000210-CV-85	
L021_000000097437	Remove Suit Info		
L021_000000097517	Remove Suit Info		
L021_000000097884	Remove Suit Info		
L021_000000097967	No Data Change	25-000878-CV-85	
L021_000000098407	Remove Suit Info		
L021_000000098568	No Data Change	22-002867-CV-272	
L021_000000098637	Remove Suit Info		
L021_000000098912	Remove Suit Info		
L021_000000098950	Remove Suit Info		
L021_000000099042	Remove Suit Info		
L021_000000099664	No Data Change	23-000150-CV-272	6/11/2024
L021_000000100482	Remove Suit Info		
L021_000000100562	Remove Suit Info		
L021_000000100769	Remove Suit Info		
L021_000000101215	No Data Change	23-000307-CV-472	
L021_000000101248	No Data Change	18-000847-CV-272	12/6/2018
L021_000000101290	No Data Change	23-000008-CV-272	5/20/2024
L021_000000101475	No Data Change	24-002798-CV-85	
L021_000000101860	Remove Suit Info		
L021_000000101951	Remove Suit Info		
L021_000000101953	Remove Suit Info		
L021_000000102172	Remove Suit Info		
L021_000000102429	Remove Suit Info		
L021_000000102579	Remove Suit Info		
L021_000000102923	Remove Suit Info		
L021_000000103305	No Data Change	23-000590-CV-272	2/19/2024
L021_000000103731	No Data Change	15-002368-CV-272	12/14/2016
L021_000000103802	No Data Change	23-000308-CV-472	
L021_000000103813	No Data Change	18-001364-CV-361	12/6/2018
L021_000000103830	Remove Suit Info		
L021_000000103866	Remove Suit Info		
L021_000000103870	Remove Suit Info		
L021_000000103948	Remove Suit Info		
L021_000000104938	Remove Suit Info		
L021_000000104965	Remove Suit Info		
L021_000000105303	No Data Change	24-001903-CV-472	
L021_000000105644	Remove Suit Info		
L021_000000106169	No Data Change	23-000585-CV-472	6/11/2024
L021_000000106412	Remove Suit Info		
L021_000000106429	No Data Change	20-002028-CV-272	
L021_000000106515	Remove Suit Info		
L021_000000107139	No Data Change	24-002401-CV-472	
L021_000000107649	Remove Suit Info		
L021_000000107710	Remove Suit Info		
L021_000000107749	Remove Suit Info		
L021_000000107772	No Data Change	19-001484-CV-361	3/16/2022
L021_000000108295	Remove Suit Info		
L021_000000108409	No Data Change	24-001263-CV-85	
L021_000000108452	No Data Change	23-001254-CV-472	12/18/2024
L021_000000108885	Remove Suit Info		
L021_000000108899	No Data Change	23-000461-CV-85	6/11/2024
L021_000000109549	Remove Suit Info		
L021_000000110205	Remove Suit Info		
L021_000000110352	Remove Suit Info		
L021_000000110460	Remove Suit Info		
L021_000000110473	Remove Suit Info		
L021_000000110510	No Data Change	16-001954-CV-85	10/23/2018
L021_000000110668	Remove Suit Info		
L021_000000110780	Remove Suit Info		
L021_000000110838	No Data Change	13-002924-CV-272	
L021_000000110839	Remove Suit Info		
L021_000000110868	Update Judgment Date	23-000462-CV-272	6/11/2024
L021_000000111268	Remove Suit Info		
L021_000000111487	Remove Suit Info		
L021_000000112484	Remove Suit Info		
L021_000000113511	No Data Change	23-000153-CV-272	6/11/2024
L021_000000113523	Use Previous Values	22-000886-CV-272	
L021_000000113713	Remove Suit Info		
L021_000000113844	Update Judgment Date	18-001881-CV-272	7/27/2020
L021_000000114031	Remove Suit Info		
L021_000000114038	Remove Suit Info		
L021_000000114267	Remove Suit Info		
L021_000000114568	Remove Suit Info		
L021_000000115086	Remove Suit Info		
L021_000000115290	Remove Suit Info		
L021_000000115455	Remove Suit Info		
L021_000000115493	Remove Suit Info		
L021_000000115567	Remove Suit Info		
L021_000000116163	Remove Suit Info		
L021_000000117032	Use Previous Values	11-002819-CV-85	5/14/2012
L021_000000117104	Remove Suit Info		
L021_000000117231	No Data Change	18-000217-CV-272	8/17/2021
L021_000000117458	Remove Suit Info		
L021_000000117487	No Data Change	24-002798-CV-85	
L021_000000117527	Remove Suit Info		
L021_000000117748	Remove Suit Info		
L021_000000117840	Remove Suit Info		
L021_000000118350	No Data Change	23-001310-CV-85	
L021_000000118616	Remove Suit Info		
L021_000000118617	Remove Suit Info		
L021_000000300520	No Data Change	22-002719-CV-472	
L021_000000300701	Remove Suit Info		
L021_000000301234	Remove Suit Info		
L021_000000301729	No Data Change	23-000589-CV-85	6/11/2024
L021_000000301880	Remove Suit Info		
L021_000000301962	Remove Suit Info		
L021_000000304144	No Data Change	21-002670-CV-472	
L021_000000305371	Remove Suit Info		
L021_000000305545	Remove Suit Info		
L021_000000306869	Remove Suit Info		
L021_000000307182	Remove Suit Info		
L021_000000331368	Remove Suit Info		
L021_000000332355	Remove Suit Info		
L021_000000332745	Remove Suit Info		
L021_000000335884	Remove Suit Info		
L021_000000335945	No Data Change	22-002665-CV-361	1/24/2024
L021_000000335977	No Data Change	22-002857-CV-472	5/20/2024
L021_000000336616	No Data Change	18-000218-CV-272	8/8/2018
L021_000000337165	No Data Change	23-000212-CV-472	
L021_000000337168	Update Judgment Date	23-000211-CV-85	3/19/2024
L021_000000337183	No Data Change	23-000147-CV-472	
L021_000000337316	Remove Suit Info		
L021_000000337358	No Data Change	23-001619-CV-85	3/19/2024
L021_000000337635	No Data Change	23-000422-CV-472	
L021_000000337803	Remove Suit Info		
L021_000000337861	No Data Change	23-000586-CV-272	
L021_000000338058	No Data Change	23-000759-CV-472	6/11/2024
L021_000000338139	No Data Change	19-001364-CV-361	9/18/2019
L021_000000338303	No Data Change	24-000424-CV-472	
L021_000000338309	No Data Change	13-001187-CV-85	9/11/2013
L021_000000338557	No Data Change	24-001261-CV-472	
L021_000000338591	Remove Suit Info		
L021_000000338605	Remove Suit Info		
L021_000000338618	Remove Suit Info		
L021_000000338674	Remove Suit Info		
L021_000000338965	Remove Suit Info		
L021_000000338977	Remove Suit Info		
L021_000000338985	Remove Suit Info		
L021_000000338995	Remove Suit Info		
L021_000000339000	Remove Suit Info		
L021_000000345114	Remove Suit Info		
L021_000000345144	Remove Suit Info		
L021_000000345148	Remove Suit Info		
L021_000000345347	Remove Suit Info		
L021_000000347712	Remove Suit Info		
L021_000000347719	No Data Change	21-000963-CV-361	6/13/2023
L021_000000347731	No Data Change	23-000083-CV-85	5/20/2024
L021_000000348242	No Data Change	22-003087-CV-272	
L021_000000349491	No Data Change	23-000306-CV-85	
L021_000000349684	No Data Change	22-002869-CV-472	5/20/2024
L021_000000350746	Remove Suit Info		
L021_000000350747	Remove Suit Info		
L021_000000350850	Remove Suit Info		
L021_000000352706	No Data Change	23-000148-CV-472	5/20/2024
L021_000000354348	No Data Change	23-000009-CV-272	5/20/2024
L021_000000354991	No Data Change	22-002749-CV-272	
L021_000000356240	No Data Change	21-000978-CV-85	
L021_000000356910	Remove Suit Info		
L021_000000357083	Use Previous Values	12-001462-CV-272	
L021_000000357225	Remove Suit Info		
L021_000000357430	No Data Change	23-000305-CV-272	
L021_000000357570	Remove Suit Info		
L021_000000358128	Remove Suit Info		
L021_000000358278	No Data Change	24-002184-cv-472	
L021_000000358385	Remove Suit Info		
L021_000000358604	Remove Suit Info		
L021_000000359091	No Data Change	23-000760-CV-472	6/11/2024
L021_000000359709	Remove Suit Info		
L021_000000360791	No Data Change	22-002287-CV-85	
L021_000000360802	Remove Suit Info		
L021_000000361327	No Data Change	23-000583-CV-272	6/11/2024
L021_000000361328	Remove Suit Info		
L021_000000361369	No Data Change	23-000421-CV-85	4/16/2025
L021_000000361625	Remove Suit Info		
L021_000000361879	Remove Suit Info		
L021_000000362028	No Data Change	20-002028-CV-272	
L021_000000362233	Use Previous Values	24-000655-CV-472	10/8/2024
L021_000000362420	Update Judgment Date	23-000425-CV-85	4/16/2025
L021_000000362493	No Data Change	19-001085-CV-272	7/27/2020
L021_000000362980	No Data Change	25-001093-CV-472	
L021_000000363399	No Data Change	21-000964-CV-272	8/17/2021
L021_000000363731	Remove Suit Info		
L021_000000363975	Remove Suit Info		
L021_000000364029	No Data Change	19-001485-CV-85	
L021_000000364143	No Data Change	23-000423-CV-272	
L021_000000364550	Use Previous Values	23-001025-CV-85	6/11/2024
L021_000000364578	No Data Change	24-000186-CV-85	
L021_000000365680	No Data Change	19-002480-CV-85	6/22/2021
L021_000000365713	Remove Suit Info		
L021_000000366572	Remove Suit Info		
L021_000000366595	No Data Change	25-001093-CV-472	
L021_000000367523	No Data Change	24-001718-CV-85	4/16/2025
L021_000000367718	No Data Change	20-001862-CV-361	6/22/2021
L021_000000368111	Remove Suit Info		
L021_000000368828	No Data Change	25-001093-CV-472	
L021_000000368868	No Data Change	23-001315-CV-85	
L021_000000369190	Remove Suit Info		
L021_000000369490	No Data Change	25-001093-CV-472	
L021_000000369785	No Data Change	18-000084-CV-272	5/22/2018
L021_000000369793	Remove Suit Info		
L021_000000371117	Remove Suit Info		
L021_000000372237	No Data Change	24-001048-CV-85	
L021_000000373353	No Data Change	25-001110-CV-472	
L021_000000373377	No Data Change	23-000756-CV-85	9/24/2024
L021_000000374259	Remove Suit Info		
L021_000000374326	No Data Change	23-000309-CV-272	
L021_000000374368	Remove Suit Info		
L021_000000374457	No Data Change	24-001266-CV-85	
L021_000000374581	No Data Change	24-000191-CV-472	
L021_000000374584	No Data Change	23-000311-CV-85	
L021_000000374673	No Data Change	24-001265-CV-472	
L021_000000375328	Remove Suit Info		
L021_000000375433	No Data Change	21-000999-CV-361	11/17/2021
L021_000000375745	No Data Change	23-000146-CV-472	5/20/2024
L021_000000375814	Remove Suit Info		
L021_000000375932	Remove Suit Info		
L021_000000376132	No Data Change	23-001426-CV-472	9/24/2024
L021_000000385599	No Data Change	25-000735-CV-472	
L021_000000389849	Remove Suit Info		
L021_000000389865	No Data Change	23-000310-CV-472	8/28/2024
L021_000000393603	No Data Change	24-001941-CV-85	
L021_000000394553	No Data Change	24-001838-CV-472	
L021_000000395425	No Data Change	23-000470-CV-272	6/11/2024
L021_000000395541	No Data Change	22-000880-CV-272	10/20/2022
L021_000000396011	Remove Suit Info		
L021_000000397075	Remove Suit Info		
L021_000000397626	No Data Change	24-002487-CV-361	
L021_000000397627	No Data Change	23-000850-CV-85	
L021_000000397634	No Data Change	23-000424-CV-85	8/28/2024
L021_000000398990	Remove Suit Info		
L021_000000403038	No Data Change	25-000735-CV-472	
L021_000000403183	Remove Suit Info		
L021_000000404556	No Data Change	25-000739-CV-472	
L021_000000405835	No Data Change	23-002190-CV-85	9/24/2024
L021_000000405905	No Data Change	23-000295-CV-272	
L021_000000406791	Remove Suit Info		
L021_000000407428	No Data Change	22-000882-CV-472	
L021_000000407512	No Data Change	24-002407-CV-85	
L021_000000407625	Remove Suit Info		
L021_000000407690	No Data Change	23-000208-CV-272	5/20/2024
L021_000000407724	No Data Change	24-000179-CV-85	10/8/2024
L021_000000407729	Remove Suit Info		
L021_000000407736	No Data Change	23-000154-CV-272	6/11/2024
L021_000000408561	Remove Suit Info		
L021_000000411090	Remove Suit Info		
L021_000000413240	No Data Change	23-000304-CV-472	
L021_000000413637	No Data Change	24-002773-CV-272	
L021_000000413865	No Data Change	24-001251-CV-472	
L021_000000413900	No Data Change	22-002943-CV-272	5/20/2024
L021_000000413918	No Data Change	24-002489-CV-85	
L021_000000415369	Remove Suit Info		
L021_000000415442	Remove Suit Info		
L021_000000415498	Remove Suit Info		
L021_000000415576	Remove Suit Info		
L021_000000415597	No Data Change	25-000739-CV-472	
L021_000000415997	No Data Change	23-000463-CV-472	
L021_000000416252	Remove Suit Info		
L021_000000416524	Remove Suit Info		
L021_000000416637	No Data Change	25-000739-CV-472	
L021_000000416909	Remove Suit Info		
L021_000000416920	No Data Change	23-000289-CV-85	5/20/2024
L021_000000416970	No Data Change	25-001023-CV-85	
L021_000000418538	No Data Change	24-000417-CV-85	
L021_000000418554	No Data Change	22-002858-CV-85	
L021_000000419605	No Data Change	24-001004-CV-472	
L021_000000419664	No Data Change	23-000460-CV-85	6/11/2024
L021_000000423096	No Data Change	25-000739-CV-472	
L021_000000425713	No Data Change	22-002719-CV-472	
L021_000000426937	Remove Suit Info		
L021_000000432692	Remove Judgment Date	25-001136-CV-272	
L021_000000432702	Remove Suit Info		
L021_000000432755	No Data Change	24-001740-CV-272	
L021_000000432767	No Data Change	24-000398-CV-85	4/16/2025
L021_000000433103	Remove Suit Info		
L021_000000435625	No Data Change	23-001024-CV-361	2/19/2024
L021_000000435671	No Data Change	24-002799-CV-361	
L021_000000536615	Remove Suit Info		
L021_000000536619	Remove Suit Info		
L021_000008509423	Remove Suit Info		
L021_000008509878	Remove Suit Info		
L021_000008827775	Remove Suit Info		
L021_000008831965	No Data Change	24-000633-CV-472	
L021_000008832895	Remove Suit Info		
L021_000008835025	No Data Change	21-001279-CV-85	
L021_000008836451	Remove Suit Info		
L021_000008836548	Remove Suit Info		
L021_000008837173	No Data Change	21-001279-CV-85	
L021_000008837901	Remove Suit Info		
L021_000008841234	No Data Change	24-000633-CV-472	
L021_000008859813	Remove Suit Info		
L021_000008868300	Remove Suit Info		
L021_000008876906	Remove Suit Info		
L021_000008879643	Remove Suit Info		
L102_I010090261	Remove Suit Info		
L102_N000507642	Remove Suit Info		
L102_N000520253	Remove Suit Info		
L102_N000526859	Remove Suit Info		
L102_N000531137	Remove Suit Info		
L102_N000534609	No Data Change	17-1071T	
L102_N000535992	Remove Suit Info		
L102_N000536803	Remove Suit Info		
L102_N000624470	Remove Suit Info		
L102_N000802092	Remove Suit Info		
L102_N000811603	Remove Suit Info		
L102_N000817940	Remove Suit Info		
L102_N000823595	Remove Suit Info		
L102_N000825095	Remove Suit Info		
L102_N000917520	No Data Change	13-0099-T	4/17/2015
L102_N000917522	Remove Suit Info		
L102_N002029155	Remove Suit Info		
L102_N002038526	Remove Suit Info		
L102_N002044472	Remove Suit Info		
L102_N002045305	Remove Suit Info		
L102_N009202172	Remove Suit Info		
L102_N009217359	Remove Suit Info		
L102_N009224091	Remove Suit Info		
L102_N009224092	Remove Suit Info		
L102_N009310961	Remove Suit Info		
L102_N009437929	Remove Suit Info		
L102_N009635968	Remove Suit Info		
L102_N009705785	No Data Change	24-0246T	
L102_N009720259	Remove Suit Info		
L102_N009726879	Remove Suit Info		
L102_N009914920	Remove Suit Info		
L102_N009953348	Remove Suit Info		
L102_N009982113	Remove Suit Info		
L102_N009982150	Remove Suit Info		
L102_N009982312	Remove Suit Info		
L102_N010020775	Remove Suit Info		
L102_N010028895	Remove Suit Info		
L102_N010050099	Remove Suit Info		
L102_N010056931	Remove Suit Info		
L102_N010084467	Remove Suit Info		
L102_N010110129	Remove Suit Info		
L102_N010226952	Remove Suit Info		
L102_N010290776	Remove Suit Info		
L102_N010323385	Remove Suit Info		
L102_N010326908	Remove Suit Info		
L102_N010327260	Remove Suit Info		
L102_N010328011	Remove Suit Info		
L102_N010328012	Remove Suit Info		
L102_N010329013	No Data Change	13-0099-T	4/17/2015
L102_N010330155	Remove Suit Info		
L102_N010331287	Remove Suit Info		
L102_N010335020	Remove Suit Info		
L102_N010337409	Remove Suit Info		
L102_N010339086	Remove Suit Info		
L102_N010339087	Remove Suit Info		
L102_N010339088	Remove Suit Info		
L102_N010341518	Remove Suit Info		
L102_N010344985	Remove Suit Info		
L102_N010345431	Remove Suit Info		
L102_N010345432	Remove Suit Info		
L102_N010347541	Remove Suit Info		
L102_N010347542	Remove Suit Info		
L102_N010347713	Remove Suit Info		
L102_N010351949	Remove Suit Info		
L102_N010353321	Remove Suit Info		
L102_N010353322	Remove Suit Info		
L102_N010354991	Remove Suit Info		
L102_N010356439	Remove Suit Info		
L102_N010364258	Remove Suit Info		
L102_N010364359	Remove Suit Info		
L102_N010366817	Remove Suit Info		
L102_N010367003	Remove Suit Info		
L102_N010367663	Remove Suit Info		
L102_N010368407	Remove Suit Info		
L102_N010371348	Remove Suit Info		
L102_N010371794	Remove Suit Info		
L102_N010373928	Remove Suit Info		
L102_N010374189	Remove Suit Info		
L102_N010374270	Remove Suit Info		
L102_N010376309	Remove Suit Info		
L102_N010376394	Remove Suit Info		
L102_N010376575	Remove Suit Info		
L102_N010376744	Remove Suit Info		
L102_N010377749	Remove Suit Info		
L102_N010377750	Remove Suit Info		
L102_N010377751	Remove Suit Info		
L102_N010378377	Remove Suit Info		
L102_N010378378	Remove Suit Info		
L102_N010378379	Remove Suit Info		
L102_N010378608	Remove Suit Info		
L102_N010379890	Remove Suit Info		
L102_N010379892	Remove Suit Info		
L102_N010380061	Remove Suit Info		
L102_N010383562	Remove Suit Info		
L102_N010388366	Remove Suit Info		
L102_N010388762	Remove Suit Info		
L102_N010389883	Remove Suit Info		
L102_N010392168	Remove Suit Info		
L102_N010392701	Remove Suit Info		
L102_N010393813	Remove Suit Info		
L102_N010394212	Remove Suit Info		
L102_N010394214	Remove Suit Info		
L102_N010394216	Remove Suit Info		
L102_N010394218	Remove Suit Info		
L102_N010394726	Remove Suit Info		
L102_N010398967	Remove Suit Info		
L102_N010399013	Remove Suit Info		
L102_N010399140	Remove Suit Info		
L102_N010400103	Remove Suit Info		
L102_N010403828	Remove Suit Info		
L102_N010404864	Remove Suit Info		
L102_N010405927	Remove Suit Info		
L102_N010406734	Remove Suit Info		
L102_N010408158	Remove Suit Info		
L102_N010408705	Remove Suit Info		
L102_N010411351	Remove Suit Info		
L102_N010412186	Remove Suit Info		
L102_N010412322	Remove Suit Info		
L102_N010412324	Remove Suit Info		
L102_N010416860	Remove Suit Info		
L102_N010417434	Remove Suit Info		
L102_N010417587	Remove Suit Info		
L102_N010417588	Remove Suit Info		
L102_N010418342	Remove Suit Info		
L102_N010418752	No Data Change	17-1071T	
L102_N010418753	No Data Change	17-1071T	
L102_N010419679	Remove Suit Info		
L102_N010419733	Remove Suit Info		
L102_N010420534	Remove Suit Info		
L102_N010421354	Remove Suit Info		
L102_N010421402	Remove Suit Info		
L102_N010421482	Remove Suit Info		
L102_N010422191	Remove Suit Info		
L102_N010422192	Remove Suit Info		
L102_N010422373	No Data Change	24-1014T	
L102_N010425410	Remove Suit Info		
L102_N010427733	Remove Suit Info		
L102_N010427757	Remove Suit Info		
L102_N010427988	Remove Suit Info		
L102_N010427989	Remove Suit Info		
L102_N010427990	Remove Suit Info		
L102_N010427991	Remove Suit Info		
L102_N010427992	Remove Suit Info		
L102_N010427993	Remove Suit Info		
L102_N010427994	Remove Suit Info		
L102_N010427995	Remove Suit Info		
L102_N010428478	Remove Suit Info		
L102_N010428480	Remove Suit Info		
L102_N010429299	Remove Suit Info		
L102_N010435701	Remove Suit Info		
L102_N010440850	No Data Change	13-0099-T	4/17/2015
L102_N010443610	No Data Change	20-1224T	
L102_N010446172	Remove Suit Info		
L102_N010450985	Remove Suit Info		
L102_N010452313	Remove Suit Info		
L102_N010452722	Remove Suit Info		
L102_N010452970	Remove Suit Info		
L102_N010453919	Remove Suit Info		
L102_N010454095	Remove Suit Info		
L102_N010454172	Remove Suit Info		
L102_N010454745	Remove Suit Info		
L102_N010455433	Remove Suit Info		
L102_N010455434	Remove Suit Info		
L102_N010455509	Remove Suit Info		
L102_N010456203	Remove Suit Info		
L102_N010456204	Remove Suit Info		
L102_N010456206	Remove Suit Info		
L102_N010456207	Remove Suit Info		
L102_N010457366	Remove Suit Info		
L102_N010457367	Remove Suit Info		
L102_N010459732	Remove Suit Info		
L102_N010459915	Remove Suit Info		
L102_N010459942	No Data Change	13-0099-T	4/17/2015
L102_N010464004	Remove Suit Info		
L102_N010466757	Remove Suit Info		
L102_N010466758	Remove Suit Info		
L102_N010468144	Remove Suit Info		
L102_N010469220	Remove Suit Info		
L102_N010471946	No Data Change	13-0099-T	4/17/2015
L102_N010476024	Remove Suit Info		
L102_N010476035	Remove Suit Info		
L102_N010476608	Remove Suit Info		
L102_N010477020	Remove Suit Info		
L102_N010477021	Remove Suit Info		
L102_N010477060	Remove Suit Info		
L102_N010477061	Remove Suit Info		
L102_N010477062	Remove Suit Info		
L102_N010477063	Remove Suit Info		
L102_N010477064	Remove Suit Info		
L102_N010477580	Remove Suit Info		
L102_N010478507	Remove Suit Info		
L102_N010478601	Remove Suit Info		
L102_N010479187	Remove Suit Info		
L102_N010479768	Remove Suit Info		
L102_N010479847	Remove Suit Info		
L102_N010482926	Remove Suit Info		
L102_N010484236	Remove Suit Info		
L102_N010484237	Remove Suit Info		
L102_N010484379	Remove Suit Info		
L102_N010485422	Remove Suit Info		
L102_N010485479	Remove Suit Info		
L102_N010493806	Remove Suit Info		
L102_N010494036	Remove Suit Info		
L102_N010494171	Remove Suit Info		
L102_N010494449	Remove Suit Info		
L102_N010494679	Remove Suit Info		
L102_N010495722	Remove Suit Info		
L102_N010507260	Remove Suit Info		
L102_N010508676	Remove Suit Info		
L102_N010508973	Remove Suit Info		
L102_N010509787	Remove Suit Info		
L102_N010510994	Remove Suit Info		
L102_N010514128	Remove Suit Info		
L102_N010518335	No Data Change	17-1071T	
L102_N010522357	Remove Suit Info		
L102_N010525191	Remove Suit Info		
L102_N010534188	Remove Suit Info		
L102_N010534231	Remove Suit Info		
L102_N010536900	Use Previous Values	25-0330T	
L102_N010536908	Use Previous Values	25-0331T	
L102_N010537842	Remove Suit Info		
L102_N010537881	Remove Suit Info		
L102_N010537908	Remove Suit Info		
L102_N010538604	No Data Change	18-0855T	
L102_N010541602	Remove Suit Info		
L102_N010542486	No Data Change	23-0129T	
L102_N010542540	Remove Suit Info		
L102_N010545287	Remove Suit Info		
L102_N010545336	Remove Suit Info		
L102_N010551968	Remove Suit Info		
L102_N010552073	Remove Suit Info		
L102_N010552916	Remove Suit Info		
L102_N010554056	No Data Change	24-1014T	
L102_N010554062	No Data Change	24-1014T	
L102_N010554565	Remove Suit Info		
L102_N010555586	Remove Suit Info		
L102_N010563448	Remove Suit Info		
L102_N010563822	Remove Suit Info		
L102_N010563850	Remove Suit Info		
L102_N010564849	Remove Suit Info		
L102_N010566652	Remove Suit Info		
L102_N010566724	Remove Suit Info		
L102_N010566872	Remove Suit Info		
L102_N010566943	Remove Suit Info		
L102_N010567622	Remove Suit Info		
L102_N010568838	Remove Suit Info		
L102_N010571578	Remove Suit Info		
L102_N010571595	Remove Suit Info		
L102_N010571600	Remove Suit Info		
L102_N010571604	Remove Suit Info		
L102_N010571685	Remove Suit Info		
L102_N010571694	Remove Suit Info		
L102_N010571741	No Data Change	20-1224T	
L102_N010572054	Remove Suit Info		
L102_N010572073	Remove Suit Info		
L102_N010573084	Remove Suit Info		
L102_N010573131	Remove Suit Info		
L102_N010573744	Remove Suit Info		
L102_N010580863	Remove Suit Info		
L102_N010581829	Remove Suit Info		
L102_N010583025	Remove Suit Info		
L102_N010583044	Remove Suit Info		
L102_N010583074	Remove Suit Info		
L102_N010585719	Remove Suit Info		
L102_N010588755	Remove Suit Info		
L102_N010592336	Remove Suit Info		
L102_N010603364	Remove Suit Info		
L102_N010604749	Remove Suit Info		
L102_N010605331	Remove Suit Info		
L102_N010606477	Remove Suit Info		
L102_N010606486	Remove Suit Info		
L102_N010610792	Remove Suit Info		
L102_N010611165	Remove Suit Info		
L102_N010611445	No Data Change	24-1014T	
L102_N010613413	Remove Suit Info		
L102_N010615641	No Data Change	23-0129T	
L102_N010615643	Remove Suit Info		
L102_N010615781	Remove Suit Info		
L102_N010615784	Remove Suit Info		
L102_N010615787	Remove Suit Info		
L102_N010615789	Remove Suit Info		
L102_N010616066	Remove Suit Info		
L102_N010616067	Remove Suit Info		
L102_N010616068	Remove Suit Info		
L102_N010616069	Remove Suit Info		
L102_N010616219	Remove Suit Info		
L102_N010617103	No Data Change	23-0129T	
L102_N010617400	Remove Suit Info		
L102_N010618234	Remove Suit Info		
L102_N010618453	Remove Suit Info		
L102_N010618509	Remove Suit Info		
L102_N010624738	Remove Suit Info		
L102_N010624855	Remove Suit Info		
L102_N010625052	Remove Suit Info		
L102_N010625053	Remove Suit Info		
L102_N010625059	Remove Suit Info		
L102_N010625060	Remove Suit Info		
L102_N010625085	Remove Suit Info		
L102_N010625086	Remove Suit Info		
L102_N010625813	Remove Suit Info		
L102_N010625961	Remove Suit Info		
L102_N010626060	Remove Suit Info		
L102_N010626109	Remove Suit Info		
L102_N010627862	Remove Suit Info		
L102_N010627883	Remove Suit Info		
L102_N010627888	Remove Suit Info		
L102_N010627911	Remove Suit Info		
L102_N010627912	Remove Suit Info		
L102_N010627966	Remove Suit Info		
L102_N010627978	Remove Suit Info		
L102_N010627979	Remove Suit Info		
L102_N010627980	Remove Suit Info		
L102_N010628259	Remove Suit Info		
L102_N010630765	Remove Suit Info		
L102_N010630766	Remove Suit Info		
L102_N010630767	Remove Suit Info		
L102_N010631323	Remove Suit Info		
L102_N010634408	Remove Suit Info		
L102_N010639076	Remove Suit Info		
L102_N010640919	Remove Suit Info		
L102_N010641024	Remove Suit Info		
L102_N010642227	No Data Change	25-0141T	
L102_N010644509	Remove Suit Info		
L102_N010645021	No Data Change	25-0141T	
L102_N010645060	Remove Suit Info		
L102_N010645858	No Data Change	25-0141T	
L102_N010647267	Remove Suit Info		
L102_N010647899	Remove Suit Info		
L102_N010650724	Remove Suit Info		
L102_N010650783	Remove Suit Info		
L102_N010650848	Remove Suit Info		
L102_N010651059	Remove Suit Info		
L102_N010651077	Remove Suit Info		
L102_N010651489	Remove Suit Info		
L102_N010651595	Remove Suit Info		
L102_N010651631	Remove Suit Info		
L102_N010652515	Remove Suit Info		
L102_N010652521	Remove Suit Info		
L102_N010653120	Remove Suit Info		
L102_N010653375	Remove Suit Info		
L102_N010654911	Remove Suit Info		
L102_N010654912	No Data Change	23-0129T	
L102_N010655161	Use Previous Values	25-0330T	
L102_N010655165	Use Previous Values	25-0331T	
L102_N010655943	Remove Suit Info		
L102_N010656215	Remove Suit Info		
L102_N010657050	No Data Change	23-0129T	
L102_N010657053	Remove Suit Info		
L102_N010657058	No Data Change	23-0129T	
L102_N010657060	Remove Suit Info		
L102_N010657069	No Data Change	23-0129T	
L102_N010657071	Remove Suit Info		
L102_N010657460	Remove Suit Info		
L102_N010660816	Remove Suit Info		
L102_N010660817	Remove Suit Info		
L102_N010661846	Remove Suit Info		
L102_N010661856	Remove Suit Info		
L102_N010661984	Remove Suit Info		
L102_N010667541	Remove Suit Info		
L102_N010669926	No Data Change	25-0141T	
L102_N010673578	Remove Suit Info		
L102_N010675636	Remove Suit Info		
L102_N010676024	Remove Suit Info		
L102_N010679929	Remove Suit Info		
L102_N010682983	Remove Suit Info		
L102_N010691671	No Data Change	25-0141T	
L102_N010694413	Remove Suit Info		
L102_N010696962	No Data Change	24-1014T	
L102_N010697269	Remove Suit Info		
L102_N010697455	Remove Suit Info		
L102_N010697598	Remove Suit Info		
L102_N010697895	Remove Suit Info		
L102_N010700393	Remove Suit Info		
L102_N010700903	Remove Suit Info		
L102_N010701101	Remove Suit Info		
L102_N010701368	No Data Change	23-0129T	
L102_N010701472	Remove Suit Info		
L102_N010701576	No Data Change	23-0129T	
L102_N010701687	Remove Suit Info		
L102_N010702237	Remove Suit Info		
L102_N010702503	No Data Change	25-0141T	
L102_N010704413	No Data Change	25-0141T	
L102_N010704848	No Data Change	24-1014T	
L102_N010704855	No Data Change	24-1014T	
L102_N010704906	Remove Suit Info		
L102_N010705371	No Data Change	24-1014T	
L102_N010705378	No Data Change	24-1014T	
L102_N010705429	Remove Suit Info		
L102_N010705686	Remove Suit Info		
L102_N010705904	Remove Suit Info		
L102_N010706161	Remove Suit Info		
L102_N010706302	Remove Suit Info		
L102_N010706432	Remove Suit Info		
L102_N010706437	No Data Change	25-0141T	
L102_N010706646	Remove Suit Info		
L102_N010706693	Remove Suit Info		
L102_N010706694	Remove Suit Info		
L102_N010706780	Remove Suit Info		
L102_N010706781	Remove Suit Info		
L102_N010706799	Use Previous Values	25-0330T	
L102_N010706800	Use Previous Values	25-0331T	
L102_N010706824	Use Previous Values	25-0330T	
L102_N010706825	Use Previous Values	25-0331T	
L102_N010706830	Use Previous Values	25-0330T	
L102_N010706831	Use Previous Values	25-0331T	
L102_N010706846	Remove Suit Info		
L102_N010706951	Remove Suit Info		
L102_N010706984	Remove Suit Info		
L102_N010707065	Remove Suit Info		
L102_N010708151	Remove Suit Info		
L102_N010709260	Remove Suit Info		
L102_N010710038	Remove Suit Info		
L102_N010710902	Remove Suit Info		
L102_N010711080	Remove Suit Info		
L102_N010711170	Remove Suit Info		
L102_N010712992	Use Previous Values	25-0330T	
L102_N010713545	Remove Suit Info		
L102_N010713546	Remove Suit Info		
L102_N010719690	Use Previous Values	25-0330T	
L102_N010719691	Use Previous Values	25-0331T	
L102_N010723965	Remove Suit Info		
L102_N010725628	Remove Suit Info		
L102_N010726772	Remove Suit Info		
L102_N010726773	Remove Suit Info		
L102_N010726775	Remove Suit Info		
L102_N010726779	Remove Suit Info		
L102_N010726781	Remove Suit Info		
L102_N010727378	Remove Suit Info		
L102_N010727380	Remove Suit Info		
L102_N010727384	Remove Suit Info		
L102_N010727386	Remove Suit Info		
L102_N010728493	Remove Suit Info		
L102_N010728703	Remove Suit Info		
L102_N010728833	Remove Suit Info		
L102_N010730827	Remove Suit Info		
L102_N010730832	No Data Change	25-0141T	
L102_N010731157	Remove Suit Info		
L102_N010731531	Remove Suit Info		
L102_N010735113	Remove Suit Info		
L102_N010741426	No Data Change	25-0330T	
L102_N010741427	No Data Change	25-0331T	
L102_N010745714	No Data Change	25-0330T	
L102_N010745715	No Data Change	25-0331T	
L102_N010746890	No Data Change	25-0330T	
L102_N010746891	No Data Change	25-0331T	
L102_N010759509	Remove Suit Info		
L102_N010760228	Remove Suit Info		
L102_N010760633	Remove Suit Info		
L102_N010762794	Remove Suit Info		
L102_N010763234	Remove Suit Info		
L102_N010763705	Remove Suit Info		
L102_N010763901	Remove Suit Info		
L102_N010765152	Remove Suit Info		
L102_N010765558	Remove Suit Info		
L102_N010768208	Remove Suit Info		
L102_N010768214	No Data Change	25-0141T	
L102_N010768727	Remove Suit Info		
L102_N010768733	No Data Change	25-0141T	
L102_N010769716	Remove Suit Info		
L102_N010769722	No Data Change	25-0141T	
L102_N010770800	No Data Change	25-0330T	
L102_N010770801	No Data Change	25-0331T	
L102_N010771190	No Data Change	25-0330T	
L102_N010771191	No Data Change	25-0331T	
L102_N010772091	Remove Suit Info		
L102_N010773333	Remove Suit Info		
L102_N010773747	Remove Suit Info		
L102_N010774125	Remove Suit Info		
L102_N010774457	Remove Suit Info		
L102_N010774556	Remove Suit Info		
L102_N010774596	Remove Suit Info		
L102_N010775639	Remove Suit Info		
L102_N010776291	Remove Suit Info		
L102_N010776743	No Data Change	25-0330T	
L102_N010776747	No Data Change	25-0331T	
L102_N010776913	No Data Change	25-0330T	
L102_N010776917	No Data Change	25-0331T	
L102_N010777084	No Data Change	25-0330T	
L102_N010777088	No Data Change	25-0331T	
L102_N010777617	Remove Suit Info		
L102_N010778095	Remove Suit Info		
L102_N010778929	Remove Suit Info		
L102_N010781149	Remove Suit Info		
L102_N010781430	Remove Suit Info		
L102_N010781669	Remove Suit Info		
L102_N010781920	Remove Suit Info		
L102_N010788562	No Data Change	25-0331T	
L102_N010789191	No Data Change	25-0330T	
L102_N010789192	No Data Change	25-0331T	
L102_N010789304	No Data Change	25-0330T	
L102_N010789305	No Data Change	25-0331T	
L102_N010789417	No Data Change	25-0330T	
L102_N010789418	No Data Change	25-0331T	
L102_N010793843	No Data Change	25-0141T	
L102_N010796895	Remove Suit Info		
L102_N010798046	Remove Suit Info		
L102_N010798616	No Data Change	25-0330T	
L102_N010798617	No Data Change	25-0331T	
L102_N010801316	No Data Change	25-0141T	
L102_N010801321	No Data Change	25-0141T	
L102_N010801329	No Data Change	25-0141T	
L102_N010801331	No Data Change	25-0141T	
L102_N010801333	No Data Change	25-0141T	
L102_N010802304	No Data Change	25-0141T	
L102_N010807678	Remove Suit Info		
L102_N010809404	Remove Suit Info		
L102_P000047190	Remove Suit Info		
L102_P000062767	Remove Suit Info		
L102_P000073906	Remove Suit Info		
L102_P008956466	Remove Suit Info		
L102_P008957455	Remove Suit Info		
L102_P010084453	Remove Suit Info		
L102_P010085753	Remove Suit Info		
L102_P010088276	No Data Change	22-0946T	6/21/2023
L102_P010088773	Remove Suit Info		
L102_P010089042	Remove Suit Info		
L102_P010089591	Remove Suit Info		
L102_P010089827	Remove Suit Info		
L102_P010089835	Remove Suit Info		
L102_P010090106	No Data Change	20-0729T	5/21/2021
L102_P010090277	No Data Change	24-0092T	
L102_P010091131	No Data Change	22-0015T	5/31/2022
L102_R000000010	Remove Suit Info		
L102_R000000120	No Data Change	24-0963T	
L102_R000000142	Remove Suit Info		
L102_R000000180	Remove Suit Info		
L102_R000000232	Remove Suit Info		
L102_R000000309	No Data Change	24-0390T	3/24/2025
L102_R000000326	Remove Suit Info		
L102_R000000388	Remove Suit Info		
L102_R000000414	Remove Suit Info		
L102_R000000470	No Data Change	24-0739T	
L102_R000000472	Remove Suit Info		
L102_R000000535	Remove Suit Info		
L102_R000000559	Remove Suit Info		
L102_R000000590	Remove Suit Info		
L102_R000000747	Remove Suit Info		
L102_R000000772	Remove Suit Info		
L102_R000000773	Remove Suit Info		
L102_R000000804	Remove Suit Info		
L102_R000000967	Remove Suit Info		
L102_R000000998	Remove Suit Info		
L102_R000000999	Remove Suit Info		
L102_R000001000	Remove Suit Info		
L102_R000001001	Remove Suit Info		
L102_R000001002	Remove Suit Info		
L102_R000001003	Remove Suit Info		
L102_R000001004	Remove Suit Info		
L102_R000001021	Remove Suit Info		
L102_R000001144	Remove Suit Info		
L102_R000001192	Remove Suit Info		
L102_R000001325	Remove Suit Info		
L102_R000001579	Remove Suit Info		
L102_R000001737	Remove Suit Info		
L102_R000001794	No Data Change	23-0138T	
L102_R000001799	No Data Change	24-0835T	2/25/2025
L102_R000001801	Remove Suit Info		
L102_R000001922	Remove Suit Info		
L102_R000001924	Remove Suit Info		
L102_R000001938	Remove Suit Info		
L102_R000001958	Remove Suit Info		
L102_R000002092	Remove Suit Info		
L102_R000002097	Remove Suit Info		
L102_R000002099	Remove Suit Info		
L102_R000002155	Remove Suit Info		
L102_R000002197	Remove Suit Info		
L102_R000002327	Remove Suit Info		
L102_R000002359	Remove Suit Info		
L102_R000002379	No Data Change	24-0831T	
L102_R000002535	Remove Suit Info		
L102_R000002586	Remove Suit Info		
L102_R000002593	Remove Suit Info		
L102_R000002847	Remove Suit Info		
L102_R000002921	Remove Suit Info		
L102_R000002969	Remove Suit Info		
L102_R000002970	Remove Suit Info		
L102_R000003051	Remove Suit Info		
L102_R000003113	Remove Suit Info		
L102_R000003121	Remove Suit Info		
L102_R000003139	Remove Suit Info		
L102_R000003159	Remove Suit Info		
L102_R000003295	Remove Suit Info		
L102_R000003333	Remove Suit Info		
L102_R000003388	Remove Suit Info		
L102_R000003392	Remove Suit Info		
L102_R000003463	Remove Suit Info		
L102_R000003503	Remove Suit Info		
L102_R000003576	Remove Suit Info		
L102_R000003668	Remove Suit Info		
L102_R000003680	Remove Suit Info		
L102_R000003683	Remove Suit Info		
L102_R000003699	Remove Suit Info		
L102_R000003777	Remove Suit Info		
L102_R000003795	Remove Suit Info		
L102_R000003808	Remove Suit Info		
L102_R000003811	No Data Change	23-0451T	7/10/2024
L102_R000003862	Remove Suit Info		
L102_R000003910	Remove Suit Info		
L102_R000003985	Remove Suit Info		
L102_R000004060	Remove Suit Info		
L102_R000004063	Remove Suit Info		
L102_R000004064	Remove Suit Info		
L102_R000004101	No Data Change	24-0614T	
L102_R000004166	Remove Suit Info		
L102_R000004278	No Data Change	24-0835T	2/25/2025
L102_R000004288	Remove Suit Info		
L102_R000004289	Remove Suit Info		
L102_R000004293	Remove Suit Info		
L102_R000004324	Remove Suit Info		
L102_R000004328	Remove Suit Info		
L102_R000004471	Remove Suit Info		
L102_R000004597	Remove Suit Info		
L102_R000004606	Remove Suit Info		
L102_R000004607	Remove Suit Info		
L102_R000004608	Remove Suit Info		
L102_R000004717	Remove Suit Info		
L102_R000004753	Remove Suit Info		
L102_R000004777	Remove Suit Info		
L102_R000004898	Remove Suit Info		
L102_R000004941	Remove Suit Info		
L102_R000004997	No Data Change	25-0023T	
L102_R000005025	Remove Suit Info		
L102_R000005047	Remove Suit Info		
L102_R000005050	Remove Suit Info		
L102_R000005122	Remove Suit Info		
L102_R000005143	No Data Change	24-0833T	
L102_R000005147	Remove Suit Info		
L102_R000005181	Remove Suit Info		
L102_R000005203	No Data Change	16-0851	
L102_R000005219	Remove Suit Info		
L102_R000005408	Remove Suit Info		
L102_R000005438	Remove Suit Info		
L102_R000005523	Remove Suit Info		
L102_R000005533	Remove Suit Info		
L102_R000005581	No Data Change	24-0964T	2/25/2025
L102_R000005715	Remove Suit Info		
L102_R000005772	Remove Suit Info		
L102_R000005773	Remove Suit Info		
L102_R000005929	Remove Suit Info		
L102_R000005978	Remove Suit Info		
L102_R000006163	Remove Suit Info		
L102_R000006164	Remove Suit Info		
L102_R000006189	Remove Suit Info		
L102_R000006190	Remove Suit Info		
L102_R000006209	Remove Suit Info		
L102_R000006526	Remove Suit Info		
L102_R000006527	Remove Suit Info		
L102_R000006537	Remove Suit Info		
L102_R000006668	Remove Suit Info		
L102_R000006672	Remove Suit Info		
L102_R000006712	Remove Suit Info		
L102_R000006723	Remove Suit Info		
L102_R000006727	Remove Suit Info		
L102_R000006735	Remove Suit Info		
L102_R000006757	Remove Suit Info		
L102_R000006759	Remove Suit Info		
L102_R000006769	Remove Suit Info		
L102_R000006920	No Data Change	24-0835T	2/25/2025
L102_R000006998	No Data Change	15-0129T	10/28/2015
L102_R000007007	No Data Change	23-0362T	8/20/2024
L102_R000007059	Remove Suit Info		
L102_R000007090	Remove Suit Info		
L102_R000007101	Remove Suit Info		
L102_R000007113	Remove Suit Info		
L102_R000007167	Remove Suit Info		
L102_R000007207	Remove Suit Info		
L102_R000007259	Remove Suit Info		
L102_R000007341	Remove Suit Info		
L102_R000007379	Remove Suit Info		
L102_R000007399	Remove Suit Info		
L102_R000007473	Remove Suit Info		
L102_R000007514	Remove Suit Info		
L102_R000007528	Remove Suit Info		
L102_R000007555	Remove Suit Info		
L102_R000007618	Remove Suit Info		
L102_R000007625	Remove Suit Info		
L102_R000007630	Remove Suit Info		
L102_R000007968	Remove Suit Info		
L102_R000008025	Remove Suit Info		
L102_R000008279	Remove Suit Info		
L102_R000008437	Remove Suit Info		
L102_R000008449	Remove Suit Info		
L102_R000008531	Remove Suit Info		
L102_R000008559	Remove Suit Info		
L102_R000008591	Remove Suit Info		
L102_R000008801	Remove Suit Info		
L102_R000008949	Remove Suit Info		
L102_R000008997	Remove Suit Info		
L102_R000009015	Remove Suit Info		
L102_R000009099	No Data Change	24-0922T	
L102_R000009121	Remove Suit Info		
L102_R000009184	Remove Suit Info		
L102_R000009191	Remove Suit Info		
L102_R000009365	Remove Suit Info		
L102_R000009366	Remove Suit Info		
L102_R000009389	Remove Suit Info		
L102_R000009426	Remove Suit Info		
L102_R000009471	Remove Suit Info		
L102_R000009534	Remove Suit Info		
L102_R000009649	Remove Suit Info		
L102_R000009653	Remove Suit Info		
L102_R000009654	Remove Suit Info		
L102_R000009813	Remove Suit Info		
L102_R000009960	Remove Suit Info		
L102_R000009961	No Data Change	24-0596T	
L102_R000009976	Remove Suit Info		
L102_R000010045	Remove Suit Info		
L102_R000010046	Remove Suit Info		
L102_R000010048	Remove Suit Info		
L102_R000010049	Remove Suit Info		
L102_R000010051	Remove Suit Info		
L102_R000010052	Remove Suit Info		
L102_R000010157	Remove Suit Info		
L102_R000010160	Remove Suit Info		
L102_R000010204	Remove Suit Info		
L102_R000010240	Remove Suit Info		
L102_R000010258	Remove Suit Info		
L102_R000010429	Remove Suit Info		
L102_R000010469	Remove Suit Info		
L102_R000010677	Remove Suit Info		
L102_R000010819	Remove Suit Info		
L102_R000010820	Remove Suit Info		
L102_R000010833	Remove Suit Info		
L102_R000010861	Remove Suit Info		
L102_R000010862	Remove Suit Info		
L102_R000010871	Remove Suit Info		
L102_R000010874	Remove Suit Info		
L102_R000010875	Remove Suit Info		
L102_R000010876	Remove Suit Info		
L102_R000010877	Remove Suit Info		
L102_R000010878	Remove Suit Info		
L102_R000010879	Remove Suit Info		
L102_R000010884	Remove Suit Info		
L102_R000010888	Remove Suit Info		
L102_R000011023	Remove Suit Info		
L102_R000011108	Remove Suit Info		
L102_R000011257	Remove Suit Info		
L102_R000011294	Remove Suit Info		
L102_R000011309	Remove Suit Info		
L102_R000011336	Remove Suit Info		
L102_R000011383	Remove Suit Info		
L102_R000011450	Remove Suit Info		
L102_R000011453	Remove Suit Info		
L102_R000011508	Remove Suit Info		
L102_R000011630	Remove Suit Info		
L102_R000011655	Remove Suit Info		
L102_R000011745	Remove Suit Info		
L102_R000011757	Remove Suit Info		
L102_R000011798	Remove Suit Info		
L102_R000011811	Remove Suit Info		
L102_R000011980	Remove Suit Info		
L102_R000011981	Remove Suit Info		
L102_R000012141	Remove Suit Info		
L102_R000012245	Remove Suit Info		
L102_R000012250	Remove Suit Info		
L102_R000012262	Remove Suit Info		
L102_R000012281	Remove Suit Info		
L102_R000012307	Remove Suit Info		
L102_R000012321	Remove Suit Info		
L102_R000012568	Remove Suit Info		
L102_R000012885	Remove Suit Info		
L102_R000012997	Remove Suit Info		
L102_R000013082	Remove Suit Info		
L102_R000013221	Remove Suit Info		
L102_R000013232	Remove Suit Info		
L102_R000013240	Remove Suit Info		
L102_R000013303	Remove Suit Info		
L102_R000013327	Remove Suit Info		
L102_R000013517	No Data Change	24-0835T	2/25/2025
L102_R000013612	Remove Suit Info		
L102_R000013685	Remove Suit Info		
L102_R000013693	No Data Change	24-0835T	2/25/2025
L102_R000013772	Remove Suit Info		
L102_R000013817	Remove Suit Info		
L102_R000013839	Remove Suit Info		
L102_R000014003	Remove Suit Info		
L102_R000014004	Remove Suit Info		
L102_R000014025	Remove Suit Info		
L102_R000014044	No Data Change	18-0658T	5/17/2019
L102_R000014244	Remove Suit Info		
L102_R000014308	Remove Suit Info		
L102_R000014341	Remove Suit Info		
L102_R000014343	Remove Suit Info		
L102_R000014348	Remove Suit Info		
L102_R000014357	Remove Suit Info		
L102_R000014388	Remove Suit Info		
L102_R000014406	Remove Suit Info		
L102_R000014717	Remove Suit Info		
L102_R000014719	Remove Suit Info		
L102_R000014769	Remove Suit Info		
L102_R000014770	Remove Suit Info		
L102_R000015132	Remove Suit Info		
L102_R000015427	Remove Suit Info		
L102_R000015582	No Data Change	22-0204T	
L102_R000015661	Remove Suit Info		
L102_R000015709	Remove Suit Info		
L102_R000015831	Remove Suit Info		
L102_R000015863	Remove Suit Info		
L102_R000015864	Remove Suit Info		
L102_R000015892	Remove Suit Info		
L102_R000015911	Remove Suit Info		
L102_R000015923	Remove Suit Info		
L102_R000015943	Remove Suit Info		
L102_R000015955	Remove Suit Info		
L102_R000016036	Remove Suit Info		
L102_R000016154	No Data Change	24-0835T	2/25/2025
L102_R000016155	Remove Suit Info		
L102_R000016198	Remove Suit Info		
L102_R000016256	Remove Suit Info		
L102_R000016354	Remove Suit Info		
L102_R000016459	Remove Suit Info		
L102_R000016484	Remove Suit Info		
L102_R000016508	Remove Suit Info		
L102_R000016509	Remove Suit Info		
L102_R000016525	Remove Suit Info		
L102_R000016533	Remove Suit Info		
L102_R000016558	Remove Suit Info		
L102_R000016710	Remove Suit Info		
L102_R000016771	Remove Suit Info		
L102_R000016797	Remove Suit Info		
L102_R000016847	Remove Suit Info		
L102_R000016942	Remove Suit Info		
L102_R000016954	Remove Suit Info		
L102_R000016964	Remove Suit Info		
L102_R000017033	No Data Change	24-0390T	3/24/2025
L102_R000017063	No Data Change	24-0906T	3/24/2025
L102_R000017074	Remove Suit Info		
L102_R000017182	Remove Suit Info		
L102_R000017188	Remove Suit Info		
L102_R000017246	Remove Suit Info		
L102_R000017300	Remove Suit Info		
L102_R000017304	No Data Change	25-0094T	
L102_R000017318	Remove Suit Info		
L102_R000017357	Remove Suit Info		
L102_R000017564	Remove Suit Info		
L102_R000017565	Remove Suit Info		
L102_R000017590	Remove Suit Info		
L102_R000017602	Remove Suit Info		
L102_R000017739	Remove Suit Info		
L102_R000017901	Remove Suit Info		
L102_R000017913	Remove Suit Info		
L102_R000018067	Remove Suit Info		
L102_R000018096	Remove Suit Info		
L102_R000018112	Remove Suit Info		
L102_R000018131	No Data Change	23-0138T	
L102_R000018393	Remove Suit Info		
L102_R000018471	No Data Change	18-0401T	12/20/2019
L102_R000018638	Remove Suit Info		
L102_R000018682	Remove Suit Info		
L102_R000018764	No Data Change	23-0906T	3/19/2024
L102_R000018844	Remove Suit Info		
L102_R000018848	No Data Change	24-0835T	2/25/2025
L102_R000018851	Remove Suit Info		
L102_R000018867	Remove Suit Info		
L102_R000018868	Remove Suit Info		
L102_R000018873	Remove Suit Info		
L102_R000019033	Remove Suit Info		
L102_R000019038	Remove Suit Info		
L102_R000019162	Remove Suit Info		
L102_R000019316	Remove Suit Info		
L102_R000019317	No Data Change	24-0835T	2/25/2025
L102_R000019332	Remove Suit Info		
L102_R000019339	Remove Suit Info		
L102_R000019377	Remove Suit Info		
L102_R000019391	Remove Suit Info		
L102_R000019487	Remove Suit Info		
L102_R000019519	Remove Suit Info		
L102_R000019644	Remove Suit Info		
L102_R000019671	Remove Suit Info		
L102_R000019675	Remove Suit Info		
L102_R000019740	Remove Suit Info		
L102_R000019850	Remove Suit Info		
L102_R000019989	Remove Suit Info		
L102_R000020199	No Data Change	24-0869T	
L102_R000020227	Remove Suit Info		
L102_R000020260	Remove Suit Info		
L102_R000020276	Remove Suit Info		
L102_R000020324	Remove Suit Info		
L102_R000020397	Remove Suit Info		
L102_R000020449	Remove Suit Info		
L102_R000020485	No Data Change	20-0823T	
L102_R000020521	No Data Change	18-0446T	3/15/2019
L102_R000020665	Remove Suit Info		
L102_R000020740	Remove Suit Info		
L102_R000020827	Remove Suit Info		
L102_R000020932	Remove Suit Info		
L102_R000021040	Remove Suit Info		
L102_R000021044	Remove Suit Info		
L102_R000021143	Remove Suit Info		
L102_R000021173	Remove Suit Info		
L102_R000021174	Remove Suit Info		
L102_R000021200	Remove Suit Info		
L102_R000021221	No Data Change	24-0910T	
L102_R000021372	Remove Suit Info		
L102_R000021438	Remove Suit Info		
L102_R000021447	Remove Suit Info		
L102_R000021481	No Data Change	21-0873T	9/20/2022
L102_R000021595	Remove Suit Info		
L102_R000021869	Remove Suit Info		
L102_R000021901	Remove Suit Info		
L102_R000021918	Remove Suit Info		
L102_R000021936	Remove Suit Info		
L102_R000022024	No Data Change	21-0557T	
L102_R000022025	No Data Change	21-0557T	
L102_R000022042	Remove Suit Info		
L102_R000022135	Remove Suit Info		
L102_R000022138	Remove Suit Info		
L102_R000022141	Remove Suit Info		
L102_R000022393	Remove Suit Info		
L102_R000022522	Remove Suit Info		
L102_R000022556	Remove Suit Info		
L102_R000022620	No Data Change	24-0832T	5/14/2025
L102_R000022625	Remove Suit Info		
L102_R000022632	Remove Suit Info		
L102_R000022688	Remove Suit Info		
L102_R000022706	Remove Suit Info		
L102_R000022741	Remove Suit Info		
L102_R000022750	No Data Change	24-0593T	1/6/2025
L102_R000022811	Remove Suit Info		
L102_R000023026	Remove Suit Info		
L102_R000023093	No Data Change	19-1215T	8/17/2021
L102_R000023108	Remove Suit Info		
L102_R000023151	Remove Suit Info		
L102_R000023198	No Data Change	25-0035T	
L102_R000023261	Remove Suit Info		
L102_R000023301	Remove Suit Info		
L102_R000023331	Remove Suit Info		
L102_R000023337	Remove Suit Info		
L102_R000023371	Remove Suit Info		
L102_R000023438	No Data Change	25-0091T	
L102_R000023690	Remove Suit Info		
L102_R000023719	Remove Suit Info		
L102_R000023737	Remove Suit Info		
L102_R000023759	Remove Suit Info		
L102_R000023787	Remove Suit Info		
L102_R000023788	Remove Suit Info		
L102_R000023793	No Data Change	25-0050T	
L102_R000023854	Remove Suit Info		
L102_R000023945	Remove Suit Info		
L102_R000024005	Remove Suit Info		
L102_R000024037	Remove Suit Info		
L102_R000024193	Remove Suit Info		
L102_R000024222	No Data Change	24-0861T	
L102_R000024234	Remove Suit Info		
L102_R000024378	Remove Suit Info		
L102_R000024393	Remove Suit Info		
L102_R000024405	Remove Suit Info		
L102_R000024496	Remove Suit Info		
L102_R000024580	Remove Suit Info		
L102_R000024917	Remove Suit Info		
L102_R000024945	Remove Suit Info		
L102_R000024980	Remove Suit Info		
L102_R000025085	Remove Suit Info		
L102_R000025146	Remove Suit Info		
L102_R000025174	Remove Suit Info		
L102_R000025193	Remove Suit Info		
L102_R000025459	Remove Suit Info		
L102_R000025481	Remove Suit Info		
L102_R000025563	No Data Change	19-1312T	10/25/2021
L102_R000025564	No Data Change	19-1312T	10/25/2021
L102_R000025608	Remove Suit Info		
L102_R000025610	Remove Suit Info		
L102_R000025691	Remove Suit Info		
L102_R000025773	Remove Suit Info		
L102_R000025782	Remove Suit Info		
L102_R000025783	Remove Suit Info		
L102_R000026021	Remove Suit Info		
L102_R000026027	Remove Suit Info		
L102_R000026188	Remove Suit Info		
L102_R000026275	Remove Suit Info		
L102_R000026318	Remove Suit Info		
L102_R000026362	Remove Suit Info		
L102_R000026550	Remove Suit Info		
L102_R000026572	Remove Suit Info		
L102_R000026614	Remove Suit Info		
L102_R000026633	Remove Suit Info		
L102_R000026794	Remove Suit Info		
L102_R000026923	Remove Suit Info		
L102_R000026933	Remove Suit Info		
L102_R000027026	Remove Suit Info		
L102_R000027045	Remove Suit Info		
L102_R000027113	Remove Suit Info		
L102_R000027116	Remove Suit Info		
L102_R000027117	Remove Suit Info		
L102_R000027145	Remove Suit Info		
L102_R000027146	Remove Suit Info		
L102_R000027177	No Data Change	23-0450T	6/12/2024
L102_R000027178	No Data Change	23-0450T	6/12/2024
L102_R000027216	No Data Change	25-0233T	
L102_R000027230	Remove Suit Info		
L102_R000027231	Remove Suit Info		
L102_R000027246	Remove Suit Info		
L102_R000027284	Remove Suit Info		
L102_R000027366	Remove Suit Info		
L102_R000027435	No Data Change	25-0045T	5/14/2025
L102_R000027584	Remove Suit Info		
L102_R000027589	Remove Suit Info		
L102_R000027594	Remove Suit Info		
L102_R000027608	Remove Suit Info		
L102_R000027729	Remove Suit Info		
L102_R000027834	Remove Suit Info		
L102_R000027960	Remove Suit Info		
L102_R000027961	Remove Suit Info		
L102_R000027988	Remove Suit Info		
L102_R000028065	Remove Suit Info		
L102_R000028069	Remove Suit Info		
L102_R000028143	Remove Suit Info		
L102_R000028158	Remove Suit Info		
L102_R000028159	Remove Suit Info		
L102_R000028160	Remove Suit Info		
L102_R000028161	Remove Suit Info		
L102_R000028269	Remove Suit Info		
L102_R000028345	No Data Change	24-0776T	2/25/2025
L102_R000028419	Remove Suit Info		
L102_R000028427	Remove Suit Info		
L102_R000028438	Remove Suit Info		
L102_R000028467	Remove Suit Info		
L102_R000028579	Remove Suit Info		
L102_R000028644	No Data Change	24-0910T	
L102_R000028673	Remove Suit Info		
L102_R000028692	Remove Suit Info		
L102_R000028852	Remove Suit Info		
L102_R000028853	Remove Suit Info		
L102_R000028892	Remove Suit Info		
L102_R000028938	Remove Suit Info		
L102_R000029026	Remove Suit Info		
L102_R000029098	Remove Suit Info		
L102_R000029189	Remove Suit Info		
L102_R000029309	No Data Change	24-0835T	2/25/2025
L102_R000029352	Remove Suit Info		
L102_R000029406	No Data Change	24-0616T	2/25/2025
L102_R000029435	Remove Suit Info		
L102_R000029445	Remove Suit Info		
L102_R000029453	Remove Suit Info		
L102_R000029465	Remove Suit Info		
L102_R000029565	Remove Suit Info		
L102_R000029802	No Data Change	15-0020T	8/25/2015
L102_R000029921	Remove Suit Info		
L102_R000030038	Remove Suit Info		
L102_R000030090	Remove Suit Info		
L102_R000030109	No Data Change	23-0026T	
L102_R000030217	Remove Suit Info		
L102_R000030261	Remove Suit Info		
L102_R000030262	Remove Suit Info		
L102_R000030351	Remove Suit Info		
L102_R000030473	Remove Suit Info		
L102_R000030483	Remove Suit Info		
L102_R000030485	Remove Suit Info		
L102_R000030524	Remove Suit Info		
L102_R000030538	Remove Suit Info		
L102_R000030556	Remove Suit Info		
L102_R000030557	Remove Suit Info		
L102_R000030609	Remove Suit Info		
L102_R000030683	Remove Suit Info		
L102_R000030703	Remove Suit Info		
L102_R000030788	No Data Change	23-0026T	
L102_R000030789	No Data Change	23-0026T	
L102_R000030790	No Data Change	23-0026T	
L102_R000030791	No Data Change	23-0026T	
L102_R000030881	Remove Suit Info		
L102_R000031012	Remove Suit Info		
L102_R000031029	Remove Suit Info		
L102_R000031189	Remove Suit Info		
L102_R000031239	Remove Suit Info		
L102_R000031351	Remove Suit Info		
L102_R000031462	Remove Suit Info		
L102_R000031487	Remove Suit Info		
L102_R000031494	Remove Suit Info		
L102_R000031503	Remove Suit Info		
L102_R000031505	Remove Suit Info		
L102_R000031568	Remove Suit Info		
L102_R000031592	Remove Suit Info		
L102_R000031611	Remove Suit Info		
L102_R000031891	Remove Suit Info		
L102_R000032011	No Data Change	24-0861T	
L102_R000032013	No Data Change	24-0861T	
L102_R000032253	Remove Suit Info		
L102_R000032303	Remove Suit Info		
L102_R000032341	Remove Suit Info		
L102_R000032369	Remove Suit Info		
L102_R000032373	Remove Suit Info		
L102_R000032445	Remove Suit Info		
L102_R000032730	Remove Suit Info		
L102_R000032739	Remove Suit Info		
L102_R000032740	Remove Suit Info		
L102_R000032774	Remove Suit Info		
L102_R000032857	Remove Suit Info		
L102_R000032858	Remove Suit Info		
L102_R000032872	Remove Suit Info		
L102_R000032909	Remove Suit Info		
L102_R000032910	Remove Suit Info		
L102_R000032912	Remove Suit Info		
L102_R000032919	Remove Suit Info		
L102_R000032920	Remove Suit Info		
L102_R000032921	Remove Suit Info		
L102_R000032947	Remove Suit Info		
L102_R000032963	No Data Change	23-1012T	5/14/2025
L102_R000033054	No Data Change	23-1166T	4/23/2024
L102_R000033141	Remove Suit Info		
L102_R000033223	Remove Suit Info		
L102_R000033224	Remove Suit Info		
L102_R000033231	Remove Suit Info		
L102_R000033270	Remove Suit Info		
L102_R000033299	Remove Suit Info		
L102_R000033483	Remove Suit Info		
L102_R000033484	Remove Suit Info		
L102_R000033485	Remove Suit Info		
L102_R000033498	Remove Suit Info		
L102_R000033545	No Data Change	24-0835T	2/25/2025
L102_R000033619	No Data Change	22-0260T	
L102_R000033655	Remove Suit Info		
L102_R000033677	Remove Suit Info		
L102_R000033713	No Data Change	19-1159T	
L102_R000033765	No Data Change	24-0256T	
L102_R000034279	Remove Suit Info		
L102_R000034282	Remove Suit Info		
L102_R000034329	Remove Suit Info		
L102_R000034405	Remove Suit Info		
L102_R000034486	Remove Suit Info		
L102_R000034494	Remove Suit Info		
L102_R000034584	Remove Suit Info		
L102_R000034613	Remove Suit Info		
L102_R000034614	Remove Suit Info		
L102_R000034783	Remove Suit Info		
L102_R000034795	Remove Suit Info		
L102_R000034797	Remove Suit Info		
L102_R000034798	Remove Suit Info		
L102_R000034799	Remove Suit Info		
L102_R000034800	Remove Suit Info		
L102_R000034801	Remove Suit Info		
L102_R000034804	Remove Suit Info		
L102_R000034805	Remove Suit Info		
L102_R000034806	Remove Suit Info		
L102_R000034807	Remove Suit Info		
L102_R000034808	Remove Suit Info		
L102_R000034809	Remove Suit Info		
L102_R000034810	Remove Suit Info		
L102_R000034812	Remove Suit Info		
L102_R000034814	Remove Suit Info		
L102_R000034815	Remove Suit Info		
L102_R000034817	Remove Suit Info		
L102_R000034818	Remove Suit Info		
L102_R000034819	Remove Suit Info		
L102_R000034821	Remove Suit Info		
L102_R000034822	Remove Suit Info		
L102_R000034823	Remove Suit Info		
L102_R000034911	Remove Suit Info		
L102_R000034924	Remove Suit Info		
L102_R000034976	Remove Suit Info		
L102_R000035039	Remove Suit Info		
L102_R000035056	Remove Suit Info		
L102_R000035065	Remove Suit Info		
L102_R000035119	Remove Suit Info		
L102_R000035120	Remove Suit Info		
L102_R000035239	Remove Suit Info		
L102_R000035352	Remove Suit Info		
L102_R000035412	Remove Suit Info		
L102_R000035413	Remove Suit Info		
L102_R000035624	Remove Suit Info		
L102_R000035677	No Data Change	24-0616T	2/25/2025
L102_R000035780	No Data Change	23-0905T	
L102_R000035827	Remove Suit Info		
L102_R000035888	Remove Suit Info		
L102_R000035933	Remove Suit Info		
L102_R000036072	Remove Suit Info		
L102_R000036074	Remove Suit Info		
L102_R000036109	Remove Suit Info		
L102_R000036124	No Data Change	23-0450T	6/12/2024
L102_R000036174	Remove Suit Info		
L102_R000036204	Remove Suit Info		
L102_R000036220	Remove Suit Info		
L102_R000036490	Remove Suit Info		
L102_R000036526	Remove Suit Info		
L102_R000036640	No Data Change	23-0138T	
L102_R000036679	Remove Suit Info		
L102_R000036710	Remove Suit Info		
L102_R000036757	Remove Suit Info		
L102_R000036760	Remove Suit Info		
L102_R000036775	Remove Suit Info		
L102_R000036776	Remove Suit Info		
L102_R000036777	Remove Suit Info		
L102_R000036794	Remove Suit Info		
L102_R000036880	Remove Suit Info		
L102_R000036945	No Data Change	24-0835T	2/25/2025
L102_R000036963	Remove Suit Info		
L102_R000037017	No Data Change	13-0138T	12/18/2015
L102_R000037021	Remove Suit Info		
L102_R000037053	Remove Suit Info		
L102_R000037097	Remove Suit Info		
L102_R000037098	Remove Suit Info		
L102_R000037101	Remove Suit Info		
L102_R000037118	Remove Suit Info		
L102_R000037136	Remove Suit Info		
L102_R000037189	Remove Suit Info		
L102_R000037301	Remove Suit Info		
L102_R000037366	Remove Suit Info		
L102_R000037545	No Data Change	23-0151T	
L102_R000037570	Remove Suit Info		
L102_R000037596	No Data Change	25-0023T	
L102_R000037678	Remove Suit Info		
L102_R000037679	Remove Suit Info		
L102_R000037737	Remove Suit Info		
L102_R000037796	Remove Suit Info		
L102_R000037862	Remove Suit Info		
L102_R000037881	Remove Suit Info		
L102_R000037885	Remove Suit Info		
L102_R000037992	No Data Change	23-1143T	
L102_R000038095	Remove Suit Info		
L102_R000038112	Remove Suit Info		
L102_R000038146	No Data Change	23-0125T	11/13/2024
L102_R000038255	Remove Suit Info		
L102_R000038293	Remove Suit Info		
L102_R000038364	Remove Suit Info		
L102_R000038388	No Data Change	24-0599T	
L102_R000038430	Remove Suit Info		
L102_R000038941	Remove Suit Info		
L102_R000038942	Remove Suit Info		
L102_R000038950	Remove Suit Info		
L102_R000039436	Remove Suit Info		
L102_R000039552	Remove Suit Info		
L102_R000039558	Remove Suit Info		
L102_R000039559	Remove Suit Info		
L102_R000039579	No Data Change	23-1158T	
L102_R000039697	Remove Suit Info		
L102_R000039717	Remove Suit Info		
L102_R000039771	Remove Suit Info		
L102_R000039834	Remove Suit Info		
L102_R000039853	Remove Suit Info		
L102_R000039953	Remove Suit Info		
L102_R000040164	Remove Suit Info		
L102_R000040198	Remove Suit Info		
L102_R000040203	Remove Suit Info		
L102_R000040219	Remove Suit Info		
L102_R000040311	Remove Suit Info		
L102_R000040367	Remove Suit Info		
L102_R000040613	No Data Change	23-0518T	
L102_R000040690	Remove Suit Info		
L102_R000040752	Remove Suit Info		
L102_R000040797	Remove Suit Info		
L102_R000040811	Remove Suit Info		
L102_R000040851	No Data Change	25-0083T	
L102_R000040921	Remove Suit Info		
L102_R000041184	Remove Suit Info		
L102_R000041955	Remove Suit Info		
L102_R000043684	Remove Suit Info		
L102_R000043718	Remove Suit Info		
L102_R000043736	Remove Suit Info		
L102_R000043738	Remove Suit Info		
L102_R000044179	Remove Suit Info		
L102_R000044417	Remove Suit Info		
L102_R000044561	Remove Suit Info		
L102_R000045425	Remove Suit Info		
L102_R000045458	Remove Suit Info		
L102_R000045508	Remove Suit Info		
L102_R000045547	Remove Suit Info		
L102_R000045585	Remove Suit Info		
L102_R000045593	Remove Suit Info		
L102_R000045645	Remove Suit Info		
L102_R000045649	No Data Change	23-0450T	6/12/2024
L102_R000045688	No Data Change	21-0953T	
L102_R000045876	Remove Suit Info		
L102_R000045991	No Data Change	23-1180T	
L102_R000046413	Remove Suit Info		
L102_R000046437	Remove Suit Info		
L102_R000046558	Remove Suit Info		
L102_R000046564	Remove Suit Info		
L102_R000046594	Remove Suit Info		
L102_R000046600	Remove Suit Info		
L102_R000046684	Remove Suit Info		
L102_R000046699	Remove Suit Info		
L102_R000046705	Remove Suit Info		
L102_R000046707	Remove Suit Info		
L102_R000046710	Remove Suit Info		
L102_R000047005	Remove Suit Info		
L102_R000047260	Remove Suit Info		
L102_R000047271	Remove Suit Info		
L102_R000047291	No Data Change	23-0450T	6/12/2024
L102_R000047299	Remove Suit Info		
L102_R000047311	Remove Suit Info		
L102_R000047349	Remove Suit Info		
L102_R000047446	Remove Suit Info		
L102_R000047474	No Data Change	23-0899T	4/10/2024
L102_R000047581	Remove Suit Info		
L102_R000047970	No Data Change	23-1025T	
L102_R000047993	Remove Suit Info		
L102_R000048187	Remove Suit Info		
L102_R000048188	Remove Suit Info		
L102_R000048189	Remove Suit Info		
L102_R000048380	No Data Change	24-0843T	
L102_R000048483	Remove Suit Info		
L102_R000048499	Remove Suit Info		
L102_R000048573	No Data Change	25-0050T	
L102_R000048880	Remove Suit Info		
L102_R000049496	Remove Suit Info		
L102_R000049537	Remove Suit Info		
L102_R000049585	Remove Suit Info		
L102_R000049600	Remove Suit Info		
L102_R000049626	Remove Suit Info		
L102_R000049674	Remove Suit Info		
L102_R000049716	Remove Suit Info		
L102_R000049943	Remove Suit Info		
L102_R000050174	Remove Suit Info		
L102_R000050217	Remove Suit Info		
L102_R000050874	Remove Suit Info		
L102_R000050881	Remove Suit Info		
L102_R000050886	Remove Suit Info		
L102_R000050891	Remove Suit Info		
L102_R000050896	Remove Suit Info		
L102_R000050901	Remove Suit Info		
L102_R000050940	Remove Suit Info		
L102_R000050943	Remove Suit Info		
L102_R000050944	No Data Change	23-1161T	6/12/2024
L102_R000051113	Remove Suit Info		
L102_R000051134	Remove Suit Info		
L102_R000051200	Remove Suit Info		
L102_R000051682	No Data Change	14-0338-T	
L102_R000051687	Remove Suit Info		
L102_R000051688	Remove Suit Info		
L102_R000051715	Remove Suit Info		
L102_R000051721	Remove Suit Info		
L102_R000051786	Remove Suit Info		
L102_R000051870	No Data Change	23-1269T	
L102_R000051888	Remove Suit Info		
L102_R000051922	Remove Suit Info		
L102_R000052015	No Data Change	23-1012T	5/14/2025
L102_R000052062	No Data Change	20-0711T	1/31/2022
L102_R000052202	No Data Change	24-0725T	
L102_R000052207	Remove Suit Info		
L102_R000052509	Remove Suit Info		
L102_R000052641	Remove Suit Info		
L102_R000052696	Remove Suit Info		
L102_R000052929	Remove Suit Info		
L102_R000052978	Remove Suit Info		
L102_R000053948	Remove Suit Info		
L102_R000053995	Remove Suit Info		
L102_R000054314	Remove Suit Info		
L102_R000054459	Remove Suit Info		
L102_R000054723	Remove Suit Info		
L102_R000054939	Remove Suit Info		
L102_R000056382	Remove Suit Info		
L102_R000058613	Remove Suit Info		
L102_R000058795	Remove Suit Info		
L102_R000059380	Remove Suit Info		
L102_R000059588	Remove Suit Info		
L102_R000060072	Remove Suit Info		
L102_R000060579	No Data Change	23-0278T	2/16/2024
L102_R000060805	Remove Suit Info		
L102_R000061073	Remove Suit Info		
L102_R000061284	Remove Suit Info		
L102_R000061377	Remove Suit Info		
L102_R000061707	No Data Change	19-0919T	8/18/2020
L102_R000061716	Remove Suit Info		
L102_R000061830	Remove Suit Info		
L102_R000062111	Remove Suit Info		
L102_R000062328	Remove Suit Info		
L102_R000062329	Remove Suit Info		
L102_R000062552	Remove Suit Info		
L102_R000062553	Remove Suit Info		
L102_R000062555	Remove Suit Info		
L102_R000062560	Remove Suit Info		
L102_R000062810	Remove Suit Info		
L102_R000063096	Remove Suit Info		
L102_R000063217	Remove Suit Info		
L102_R000063330	Remove Suit Info		
L102_R000063993	Remove Suit Info		
L102_R000063994	No Data Change	21-0571T	11/28/2022
L102_R000064016	Remove Suit Info		
L102_R000064018	Remove Suit Info		
L102_R000064074	Remove Suit Info		
L102_R000064350	Remove Suit Info		
L102_R000064352	Remove Suit Info		
L102_R000064590	Remove Suit Info		
L102_R000064643	Remove Suit Info		
L102_R000065703	Remove Suit Info		
L102_R000065728	Remove Suit Info		
L102_R000065729	Remove Suit Info		
L102_R000065918	Remove Suit Info		
L102_R000065946	Remove Suit Info		
L102_R000066018	Remove Suit Info		
L102_R000066105	Remove Suit Info		
L102_R000066158	Remove Suit Info		
L102_R000066192	No Data Change	23-0362T	8/20/2024
L102_R000066205	Remove Suit Info		
L102_R000066292	Remove Suit Info		
L102_R000066391	Remove Suit Info		
L102_R000066392	Remove Suit Info		
L102_R000066393	Remove Suit Info		
L102_R000066398	Remove Suit Info		
L102_R000066405	Remove Suit Info		
L102_R000066433	No Data Change	23-1012T	5/14/2025
L102_R000066798	Remove Suit Info		
L102_R000066841	No Data Change	23-0845T	4/10/2024
L102_R000067023	Remove Suit Info		
L102_R000067087	Remove Suit Info		
L102_R000067510	Remove Suit Info		
L102_R000067513	Remove Suit Info		
L102_R000067959	No Data Change	25-0014T	5/14/2025
L102_R000067981	Remove Suit Info		
L102_R000067986	Remove Suit Info		
L102_R000068737	Remove Suit Info		
L102_R000069096	Remove Suit Info		
L102_R000069751	No Data Change	20-1126T	11/22/2021
L102_R000069763	Remove Suit Info		
L102_R000069768	Remove Suit Info		
L102_R000069776	Remove Suit Info		
L102_R000069837	Remove Suit Info		
L102_R000069840	Remove Suit Info		
L102_R000069928	Remove Suit Info		
L102_R000069953	Remove Suit Info		
L102_R000070061	Remove Suit Info		
L102_R000070260	Remove Suit Info		
L102_R000070272	Remove Suit Info		
L102_R000070304	Remove Suit Info		
L102_R000070598	Remove Suit Info		
L102_R000070718	Remove Suit Info		
L102_R000070761	Remove Suit Info		
L102_R000070937	Remove Suit Info		
L102_R000071229	Remove Suit Info		
L102_R000071520	Remove Suit Info		
L102_R000071757	Remove Suit Info		
L102_R000072185	Remove Suit Info		
L102_R000072509	Remove Suit Info		
L102_R000072807	Remove Suit Info		
L102_R000073006	Remove Suit Info		
L102_R000073132	Remove Suit Info		
L102_R000073151	Remove Suit Info		
L102_R000073225	Remove Suit Info		
L102_R000073238	Remove Suit Info		
L102_R000073366	No Data Change	24-0871T	
L102_R000073376	Remove Suit Info		
L102_R000073571	Remove Suit Info		
L102_R000073579	Remove Suit Info		
L102_R000073581	Remove Suit Info		
L102_R000073589	Remove Suit Info		
L102_R000073788	Remove Suit Info		
L102_R000073992	Remove Suit Info		
L102_R000074117	Remove Suit Info		
L102_R000074171	Remove Suit Info		
L102_R000074185	Remove Suit Info		
L102_R000074219	No Data Change	23-1064T	4/23/2024
L102_R000074896	Remove Suit Info		
L102_R000074978	Remove Suit Info		
L102_R000075218	No Data Change	22-0618T	10/2/2024
L102_R000075250	Remove Suit Info		
L102_R000075267	Remove Suit Info		
L102_R000075269	Remove Suit Info		
L102_R000075300	Remove Suit Info		
L102_R000075361	Remove Suit Info		
L102_R000075459	Remove Suit Info		
L102_R000075491	Remove Suit Info		
L102_R000075619	Remove Suit Info		
L102_R000075895	Remove Suit Info		
L102_R000075899	Remove Suit Info		
L102_R000076279	Remove Suit Info		
L102_R000076338	Remove Suit Info		
L102_R000076340	Remove Suit Info		
L102_R008955895	Remove Suit Info		
L102_R008955954	Remove Suit Info		
L102_R008956794	Remove Suit Info		
L102_R008956806	Remove Suit Info		
L102_R008956931	Remove Suit Info		
L102_R008956959	Remove Suit Info		
L102_R008956971	Remove Suit Info		
L102_R008956986	Remove Suit Info		
L102_R008956987	Remove Suit Info		
L102_R008957116	Remove Suit Info		
L102_R008957927	Remove Suit Info		
L102_R008958064	Remove Suit Info		
L102_R009920075	Remove Suit Info		
L102_R009920116	Remove Suit Info		
L102_R009920142	Remove Suit Info		
L102_R009920214	Remove Suit Info		
L102_R009920233	Remove Suit Info		
L102_R009920257	Remove Suit Info		
L102_R009920308	Remove Suit Info		
L102_R009920738	No Data Change	23-0845T	4/10/2024
L102_R009920826	Remove Suit Info		
L102_R010084109	Remove Suit Info		
L102_R010084118	Remove Suit Info		
L102_R010085179	Remove Suit Info		
L102_R010085511	Remove Suit Info		
L102_R010085777	Remove Suit Info		
L102_R010085797	Remove Suit Info		
L102_R010086125	Remove Suit Info		
L102_R010086147	Remove Suit Info		
L102_R010086236	Remove Suit Info		
L102_R010086428	Remove Suit Info		
L102_R010086868	Remove Suit Info		
L102_R010087246	Remove Suit Info		
L102_R010087902	Remove Suit Info		
L102_R010087952	Remove Suit Info		
L102_R010088431	Remove Suit Info		
L102_R010088432	Remove Suit Info		
L102_R010088433	Remove Suit Info		
L102_R010088565	Remove Suit Info		
L102_R010088634	Remove Suit Info		
L102_R010088731	Remove Suit Info		
L102_R010088733	Remove Suit Info		
L102_R010088811	Remove Suit Info		
L102_R010089100	No Data Change	20-0858T	
L102_R010089210	Remove Suit Info		
L102_R010089212	Remove Suit Info		
L102_R010090029	No Data Change	20-0858T	
L102_R010090040	Remove Suit Info		
L102_R010090061	Remove Suit Info		
L102_R010090062	Remove Suit Info		
L102_R010090083	Remove Suit Info		
L102_R010090301	Remove Suit Info		
L102_R010090423	Remove Suit Info		
L102_R010090556	Remove Suit Info		
L102_R010090628	Remove Suit Info		
L102_R010090830	Remove Suit Info		
L102_R010090905	No Data Change	19-1089T	8/29/2022
L102_R010091000	Remove Suit Info		
L102_R010091163	Remove Suit Info		
L102_R010091546	Remove Suit Info		
L102_R010091586	No Data Change	25-0014T	5/14/2025
L102_R010091629	Remove Suit Info		
L102_R010091800	Remove Suit Info		
L102_R010091901	Remove Suit Info		
L102_R010091930	Remove Suit Info		
L102_R010091956	Remove Suit Info		
L102_R010092050	Remove Suit Info		
L102_R010092552	Remove Suit Info		
L102_R010092569	Remove Suit Info		
L102_R010092651	Remove Suit Info		
L102_R010092782	No Data Change	25-0233T	
L102_R010093310	Remove Suit Info		
L102_R010093533	Remove Suit Info		
L102_R010093632	Remove Suit Info		
L102_R010093716	No Data Change	24-0832T	5/14/2025
L102_R010093718	Remove Suit Info		
L102_R010093821	Remove Suit Info		
L102_R010093869	No Data Change	23-0129T	
L102_R010094277	Remove Suit Info		
L102_R010094355	Remove Suit Info		
L102_R010094356	Remove Suit Info		
L102_R010094357	Remove Suit Info		
L102_R010094358	Remove Suit Info		
L102_R010094359	Remove Suit Info		
L102_R010094360	Remove Suit Info		
L102_R010094361	Remove Suit Info		
L102_R010094362	Remove Suit Info		
L102_R010094363	Remove Suit Info		
L102_R010094369	Remove Suit Info		
L102_R010094370	Remove Suit Info		
L102_R010094371	Remove Suit Info		
L102_R010094405	Remove Suit Info		
L102_R010094437	Remove Suit Info		
L102_R010094459	Remove Suit Info		
L102_R010094551	Remove Suit Info		
L102_R010094552	Remove Suit Info		
L102_R010094705	Remove Suit Info		
L102_R010094807	Remove Suit Info		
L102_R010095206	Remove Suit Info		
L102_R010095648	Remove Suit Info		
L102_R010096023	Remove Suit Info		
L102_R010096031	Remove Suit Info		
L102_R010096157	Remove Suit Info		
L102_R010096186	Remove Suit Info		
L102_R010096188	Remove Suit Info		
L102_R010096193	Remove Suit Info		
L102_R010097146	Remove Suit Info		
L102_R010098380	Remove Suit Info		
L102_R010098542	Remove Suit Info		
L102_R010098745	No Data Change	25-0047T	
L102AD_N000507642	Remove Suit Info		
L102AD_N000526859	Remove Suit Info		
L102AD_N000527060	No Data Change	25-0065T	
L102AD_N000535727	Remove Suit Info		
L102AD_N000535992	Remove Suit Info		
L102AD_N000536803	Remove Suit Info		
L102AD_N000624469	Remove Suit Info		
L102AD_N000631901	Remove Suit Info		
L102AD_N000817940	Remove Suit Info		
L102AD_N000829248	Remove Suit Info		
L102AD_N000829253	Remove Suit Info		
L102AD_N000917315	No Data Change	13-0099-T	4/17/2015
L102AD_N000917520	No Data Change	13-0099-T	4/17/2015
L102AD_N000917522	Remove Suit Info		
L102AD_N000942889	No Data Change	13-0099-T	4/17/2015
L102AD_N000946048	Remove Suit Info		
L102AD_N000946753	Remove Suit Info		
L102AD_N000950116	Remove Suit Info		
L102AD_N001004044	Remove Suit Info		
L102AD_N002021531	Remove Suit Info		
L102AD_N002029155	Remove Suit Info		
L102AD_N002029156	Remove Suit Info		
L102AD_N002030620	Remove Suit Info		
L102AD_N002030621	Remove Suit Info		
L102AD_N002035031	Remove Suit Info		
L102AD_N002037991	Remove Suit Info		
L102AD_N002038526	Remove Suit Info		
L102AD_N002040492	Remove Suit Info		
L102AD_N002044472	Remove Suit Info		
L102AD_N002045305	Remove Suit Info		
L102AD_N002045619	Remove Suit Info		
L102AD_N009202172	Remove Suit Info		
L102AD_N009224091	Remove Suit Info		
L102AD_N009224092	Remove Suit Info		
L102AD_N009238082	Remove Suit Info		
L102AD_N009310961	Remove Suit Info		
L102AD_N009437929	Remove Suit Info		
L102AD_N009635968	Remove Suit Info		
L102AD_N009720259	Remove Suit Info		
L102AD_N009726879	Remove Suit Info		
L102AD_N009914920	Remove Suit Info		
L102AD_N009935789	Remove Suit Info		
L102AD_N009937361	Remove Suit Info		
L102AD_N009937362	Remove Suit Info		
L102AD_N009937363	Remove Suit Info		
L102AD_N009953348	Remove Suit Info		
L102AD_N009982150	Remove Suit Info		
L102AD_N010012150	Remove Suit Info		
L102AD_N010020775	Remove Suit Info		
L102AD_N010028895	Remove Suit Info		
L102AD_N010050099	Remove Suit Info		
L102AD_N010056735	No Data Change	25-0065T	
L102AD_N010056931	Remove Suit Info		
L102AD_N010058471	Remove Suit Info		
L102AD_N010058472	Remove Suit Info		
L102AD_N010058473	Remove Suit Info		
L102AD_N010084467	Remove Suit Info		
L102AD_N010110129	Remove Suit Info		
L102AD_N010226952	Remove Suit Info		
L102AD_N010290776	Remove Suit Info		
L102AD_N010323385	Remove Suit Info		
L102AD_N010325918	Remove Suit Info		
L102AD_N010326908	Remove Suit Info		
L102AD_N010328011	Remove Suit Info		
L102AD_N010328012	Remove Suit Info		
L102AD_N010328015	Remove Suit Info		
L102AD_N010328016	Remove Suit Info		
L102AD_N010329013	No Data Change	13-0099-T	4/17/2015
L102AD_N010330155	Remove Suit Info		
L102AD_N010331208	Remove Suit Info		
L102AD_N010331287	Remove Suit Info		
L102AD_N010334835	Remove Suit Info		
L102AD_N010335002	Remove Suit Info		
L102AD_N010335020	Remove Suit Info		
L102AD_N010337409	Remove Suit Info		
L102AD_N010339086	Remove Suit Info		
L102AD_N010339087	Remove Suit Info		
L102AD_N010339088	Remove Suit Info		
L102AD_N010339092	Remove Suit Info		
L102AD_N010339094	Remove Suit Info		
L102AD_N010339475	Remove Suit Info		
L102AD_N010339476	Remove Suit Info		
L102AD_N010341518	Remove Suit Info		
L102AD_N010345431	Remove Suit Info		
L102AD_N010345432	Remove Suit Info		
L102AD_N010347541	Remove Suit Info		
L102AD_N010347542	Remove Suit Info		
L102AD_N010350019	Remove Suit Info		
L102AD_N010351949	Remove Suit Info		
L102AD_N010351953	Remove Suit Info		
L102AD_N010353321	Remove Suit Info		
L102AD_N010353322	Remove Suit Info		
L102AD_N010354991	Remove Suit Info		
L102AD_N010360316	Remove Suit Info		
L102AD_N010360424	No Data Change	25-0065T	
L102AD_N010364258	Remove Suit Info		
L102AD_N010364320	Remove Suit Info		
L102AD_N010364359	Remove Suit Info		
L102AD_N010366817	Remove Suit Info		
L102AD_N010367003	Remove Suit Info		
L102AD_N010367618	No Data Change	24-0246T	
L102AD_N010367663	Remove Suit Info		
L102AD_N010368407	Remove Suit Info		
L102AD_N010371348	Remove Suit Info		
L102AD_N010371794	Remove Suit Info		
L102AD_N010373928	Remove Suit Info		
L102AD_N010374189	Remove Suit Info		
L102AD_N010374270	Remove Suit Info		
L102AD_N010376056	Remove Suit Info		
L102AD_N010376087	Remove Suit Info		
L102AD_N010376246	Remove Suit Info		
L102AD_N010376247	Remove Suit Info		
L102AD_N010376309	Remove Suit Info		
L102AD_N010376394	Remove Suit Info		
L102AD_N010376437	Remove Suit Info		
L102AD_N010376571	Remove Suit Info		
L102AD_N010376575	Remove Suit Info		
L102AD_N010376744	Remove Suit Info		
L102AD_N010378377	Remove Suit Info		
L102AD_N010378378	Remove Suit Info		
L102AD_N010378379	Remove Suit Info		
L102AD_N010379892	Remove Suit Info		
L102AD_N010380062	Remove Suit Info		
L102AD_N010382011	Remove Suit Info		
L102AD_N010382069	Remove Suit Info		
L102AD_N010382083	Remove Suit Info		
L102AD_N010383563	Remove Suit Info		
L102AD_N010388366	Remove Suit Info		
L102AD_N010388762	Remove Suit Info		
L102AD_N010389883	Remove Suit Info		
L102AD_N010389901	No Data Change	13-0099-T	4/17/2015
L102AD_N010389902	No Data Change	13-0099-T	4/17/2015
L102AD_N010393811	No Data Change	13-0099-T	4/17/2015
L102AD_N010393813	Remove Suit Info		
L102AD_N010396516	Remove Suit Info		
L102AD_N010398967	Remove Suit Info		
L102AD_N010399013	Remove Suit Info		
L102AD_N010399140	Remove Suit Info		
L102AD_N010400103	Remove Suit Info		
L102AD_N010404864	Remove Suit Info		
L102AD_N010405927	Remove Suit Info		
L102AD_N010407452	No Data Change	13-0099-T	4/17/2015
L102AD_N010407453	No Data Change	13-0099-T	4/17/2015
L102AD_N010408158	Remove Suit Info		
L102AD_N010408705	Remove Suit Info		
L102AD_N010411351	Remove Suit Info		
L102AD_N010412322	Remove Suit Info		
L102AD_N010412324	Remove Suit Info		
L102AD_N010412325	Remove Suit Info		
L102AD_N010417587	Remove Suit Info		
L102AD_N010417588	Remove Suit Info		
L102AD_N010418752	No Data Change	17-1071T	
L102AD_N010418753	No Data Change	17-1071T	
L102AD_N010419733	Remove Suit Info		
L102AD_N010420534	Remove Suit Info		
L102AD_N010421402	Remove Suit Info		
L102AD_N010425410	Remove Suit Info		
L102AD_N010427733	Remove Suit Info		
L102AD_N010427793	Remove Suit Info		
L102AD_N010427988	Remove Suit Info		
L102AD_N010427989	Remove Suit Info		
L102AD_N010427990	Remove Suit Info		
L102AD_N010427991	Remove Suit Info		
L102AD_N010427992	Remove Suit Info		
L102AD_N010427993	Remove Suit Info		
L102AD_N010427994	Remove Suit Info		
L102AD_N010427995	Remove Suit Info		
L102AD_N010428478	Remove Suit Info		
L102AD_N010428480	Remove Suit Info		
L102AD_N010428481	Remove Suit Info		
L102AD_N010429299	Remove Suit Info		
L102AD_N010431118	Remove Suit Info		
L102AD_N010435171	Remove Suit Info		
L102AD_N010435242	Remove Suit Info		
L102AD_N010435701	Remove Suit Info		
L102AD_N010440850	No Data Change	13-0099-T	4/17/2015
L102AD_N010442114	Remove Suit Info		
L102AD_N010442117	Remove Suit Info		
L102AD_N010442120	Remove Suit Info		
L102AD_N010443610	No Data Change	20-1224T	
L102AD_N010446172	Remove Suit Info		
L102AD_N010450985	Remove Suit Info		
L102AD_N010451027	Remove Suit Info		
L102AD_N010452313	Remove Suit Info		
L102AD_N010454095	Remove Suit Info		
L102AD_N010454172	Remove Suit Info		
L102AD_N010454746	Remove Suit Info		
L102AD_N010455433	Remove Suit Info		
L102AD_N010455434	Remove Suit Info		
L102AD_N010455509	Remove Suit Info		
L102AD_N010456203	Remove Suit Info		
L102AD_N010456204	Remove Suit Info		
L102AD_N010456205	Remove Suit Info		
L102AD_N010456206	Remove Suit Info		
L102AD_N010456207	Remove Suit Info		
L102AD_N010457366	Remove Suit Info		
L102AD_N010459732	Remove Suit Info		
L102AD_N010459915	Remove Suit Info		
L102AD_N010459942	No Data Change	13-0099-T	4/17/2015
L102AD_N010460005	Remove Suit Info		
L102AD_N010464004	Remove Suit Info		
L102AD_N010466757	Remove Suit Info		
L102AD_N010466758	Remove Suit Info		
L102AD_N010468144	Remove Suit Info		
L102AD_N010469220	Remove Suit Info		
L102AD_N010471946	No Data Change	13-0099-T	4/17/2015
L102AD_N010476035	Remove Suit Info		
L102AD_N010476608	Remove Suit Info		
L102AD_N010477020	Remove Suit Info		
L102AD_N010477021	Remove Suit Info		
L102AD_N010477060	Remove Suit Info		
L102AD_N010477061	Remove Suit Info		
L102AD_N010477062	Remove Suit Info		
L102AD_N010477063	Remove Suit Info		
L102AD_N010477064	Remove Suit Info		
L102AD_N010479187	Remove Suit Info		
L102AD_N010479768	Remove Suit Info		
L102AD_N010482926	Remove Suit Info		
L102AD_N010484236	Remove Suit Info		
L102AD_N010484237	Remove Suit Info		
L102AD_N010484379	Remove Suit Info		
L102AD_N010485479	Remove Suit Info		
L102AD_N010493806	Remove Suit Info		
L102AD_N010494036	Remove Suit Info		
L102AD_N010494449	Remove Suit Info		
L102AD_N010494679	Remove Suit Info		
L102AD_N010495722	Remove Suit Info		
L102AD_N010507260	Remove Suit Info		
L102AD_N010508676	Remove Suit Info		
L102AD_N010509014	Remove Suit Info		
L102AD_N010509787	Remove Suit Info		
L102AD_N010510994	Remove Suit Info		
L102AD_N010514074	No Data Change	25-0065T	
L102AD_N010514128	Remove Suit Info		
L102AD_N010518335	No Data Change	17-1071T	
L102AD_N010522357	Remove Suit Info		
L102AD_N010526897	Remove Suit Info		
L102AD_N010526908	Remove Suit Info		
L102AD_N010526919	Remove Suit Info		
L102AD_N010526930	Remove Suit Info		
L102AD_N010527047	Remove Suit Info		
L102AD_N010528721	Remove Suit Info		
L102AD_N010529067	Remove Suit Info		
L102AD_N010532951	Remove Suit Info		
L102AD_N010533049	Remove Suit Info		
L102AD_N010533057	Remove Suit Info		
L102AD_N010533732	Remove Suit Info		
L102AD_N010533742	Remove Suit Info		
L102AD_N010533801	Remove Suit Info		
L102AD_N010534231	Remove Suit Info		
L102AD_N010536900	Use Previous Values	25-0330T	
L102AD_N010536908	Use Previous Values	25-0331T	
L102AD_N010537842	Remove Suit Info		
L102AD_N010537881	Remove Suit Info		
L102AD_N010537908	Remove Suit Info		
L102AD_N010538604	No Data Change	18-0855T	
L102AD_N010541602	Remove Suit Info		
L102AD_N010545287	Remove Suit Info		
L102AD_N010545336	Remove Suit Info		
L102AD_N010547486	Remove Suit Info		
L102AD_N010547497	Remove Suit Info		
L102AD_N010548189	Remove Suit Info		
L102AD_N010548229	Remove Suit Info		
L102AD_N010548356	Remove Suit Info		
L102AD_N010551968	Remove Suit Info		
L102AD_N010552073	Remove Suit Info		
L102AD_N010552916	Remove Suit Info		
L102AD_N010554056	No Data Change	24-1014T	
L102AD_N010554565	No Data Change	17-1071T	
L102AD_N010560985	Remove Suit Info		
L102AD_N010563448	Remove Suit Info		
L102AD_N010563822	Remove Suit Info		
L102AD_N010563850	Remove Suit Info		
L102AD_N010564849	Remove Suit Info		
L102AD_N010568838	Remove Suit Info		
L102AD_N010571741	No Data Change	20-1224T	
L102AD_N010572073	Remove Suit Info		
L102AD_N010573084	Remove Suit Info		
L102AD_N010573131	Remove Suit Info		
L102AD_N010580863	Remove Suit Info		
L102AD_N010583025	Remove Suit Info		
L102AD_N010583044	Remove Suit Info		
L102AD_N010583074	Remove Suit Info		
L102AD_N010585719	Remove Suit Info		
L102AD_N010588755	Remove Suit Info		
L102AD_N010592336	Remove Suit Info		
L102AD_N010602462	No Data Change	24-1014T	
L102AD_N010603364	Remove Suit Info		
L102AD_N010604697	Remove Suit Info		
L102AD_N010604749	Remove Suit Info		
L102AD_N010605331	Remove Suit Info		
L102AD_N010606477	Remove Suit Info		
L102AD_N010606486	Remove Suit Info		
L102AD_N010609673	Remove Suit Info		
L102AD_N010610792	Remove Suit Info		
L102AD_N010611445	No Data Change	24-1014T	
L102AD_N010611541	Remove Suit Info		
L102AD_N010612168	Remove Suit Info		
L102AD_N010613413	Remove Suit Info		
L102AD_N010613485	No Data Change	24-1014T	
L102AD_N010615641	No Data Change	23-0129T	
L102AD_N010615781	Remove Suit Info		
L102AD_N010615784	Remove Suit Info		
L102AD_N010615787	Remove Suit Info		
L102AD_N010616068	Remove Suit Info		
L102AD_N010616219	Remove Suit Info		
L102AD_N010617103	No Data Change	23-0129T	
L102AD_N010617400	Remove Suit Info		
L102AD_N010617546	Remove Suit Info		
L102AD_N010617932	Remove Suit Info		
L102AD_N010618234	Remove Suit Info		
L102AD_N010618509	Remove Suit Info		
L102AD_N010619992	Remove Suit Info		
L102AD_N010625052	Remove Suit Info		
L102AD_N010625053	Remove Suit Info		
L102AD_N010625059	Remove Suit Info		
L102AD_N010625060	Remove Suit Info		
L102AD_N010625085	Remove Suit Info		
L102AD_N010625086	Remove Suit Info		
L102AD_N010625274	Remove Suit Info		
L102AD_N010625343	Remove Suit Info		
L102AD_N010625451	Remove Suit Info		
L102AD_N010625575	Remove Suit Info		
L102AD_N010625813	Remove Suit Info		
L102AD_N010625912	Remove Suit Info		
L102AD_N010625961	Remove Suit Info		
L102AD_N010626060	Remove Suit Info		
L102AD_N010626109	Remove Suit Info		
L102AD_N010626208	Remove Suit Info		
L102AD_N010627862	Remove Suit Info		
L102AD_N010627883	Remove Suit Info		
L102AD_N010627887	Remove Suit Info		
L102AD_N010627888	Remove Suit Info		
L102AD_N010627911	Remove Suit Info		
L102AD_N010627912	Remove Suit Info		
L102AD_N010627966	Remove Suit Info		
L102AD_N010627979	Remove Suit Info		
L102AD_N010627980	Remove Suit Info		
L102AD_N010630766	Remove Suit Info		
L102AD_N010630767	Remove Suit Info		
L102AD_N010639076	Remove Suit Info		
L102AD_N010640919	Remove Suit Info		
L102AD_N010642227	No Data Change	25-0141T	
L102AD_N010644509	Remove Suit Info		
L102AD_N010645021	No Data Change	25-0141T	
L102AD_N010645060	Remove Suit Info		
L102AD_N010645858	No Data Change	25-0141T	
L102AD_N010647267	Remove Suit Info		
L102AD_N010647899	Remove Suit Info		
L102AD_N010650724	Remove Suit Info		
L102AD_N010651059	Remove Suit Info		
L102AD_N010651595	Remove Suit Info		
L102AD_N010652515	Remove Suit Info		
L102AD_N010652521	Remove Suit Info		
L102AD_N010654911	Remove Suit Info		
L102AD_N010655161	Use Previous Values	25-0330T	
L102AD_N010655165	Use Previous Values	25-0331T	
L102AD_N010655943	Remove Suit Info		
L102AD_N010656215	Remove Suit Info		
L102AD_N010657071	Remove Suit Info		
L102AD_N010660816	Remove Suit Info		
L102AD_N010660817	Remove Suit Info		
L102AD_N010661846	Remove Suit Info		
L102AD_N010661856	Remove Suit Info		
L102AD_N010661984	Remove Suit Info		
L102AD_N010669926	No Data Change	25-0141T	
L102AD_N010675636	Remove Suit Info		
L102AD_N010676024	Remove Suit Info		
L102AD_N010679929	Remove Suit Info		
L102AD_N010682983	Remove Suit Info		
L102AD_N010688875	Remove Suit Info		
L102AD_N010691671	No Data Change	25-0141T	
L102AD_N010694413	Remove Suit Info		
L102AD_N010694720	Remove Suit Info		
L102AD_N010697269	Remove Suit Info		
L102AD_N010697455	Remove Suit Info		
L102AD_N010697598	Remove Suit Info		
L102AD_N010697895	Remove Suit Info		
L102AD_N010700393	Remove Suit Info		
L102AD_N010700903	Remove Suit Info		
L102AD_N010701101	Remove Suit Info		
L102AD_N010702237	Remove Suit Info		
L102AD_N010702503	No Data Change	25-0141T	
L102AD_N010704413	No Data Change	25-0141T	
L102AD_N010704848	No Data Change	24-1014T	
L102AD_N010705371	No Data Change	24-1014T	
L102AD_N010705686	Remove Suit Info		
L102AD_N010705904	Remove Suit Info		
L102AD_N010706161	Remove Suit Info		
L102AD_N010706302	Remove Suit Info		
L102AD_N010706437	No Data Change	25-0141T	
L102AD_N010706646	Remove Suit Info		
L102AD_N010706693	Remove Suit Info		
L102AD_N010706694	Remove Suit Info		
L102AD_N010706780	Remove Suit Info		
L102AD_N010706781	Remove Suit Info		
L102AD_N010706799	Use Previous Values	25-0330T	
L102AD_N010706800	Use Previous Values	25-0331T	
L102AD_N010706824	Use Previous Values	25-0330T	
L102AD_N010706825	Use Previous Values	25-0331T	
L102AD_N010706830	Use Previous Values	25-0330T	
L102AD_N010706831	Use Previous Values	25-0331T	
L102AD_N010706846	Remove Suit Info		
L102AD_N010706951	Remove Suit Info		
L102AD_N010706984	Remove Suit Info		
L102AD_N010707065	Remove Suit Info		
L102AD_N010708151	Remove Suit Info		
L102AD_N010710902	Remove Suit Info		
L102AD_N010711080	Remove Suit Info		
L102AD_N010711170	Remove Suit Info		
L102AD_N010712992	Use Previous Values	25-0330T	
L102AD_N010713546	Remove Suit Info		
L102AD_N010719690	Use Previous Values	25-0330T	
L102AD_N010719691	Use Previous Values	25-0331T	
L102AD_N010725628	Remove Suit Info		
L102AD_N010728493	Remove Suit Info		
L102AD_N010728833	Remove Suit Info		
L102AD_N010730832	No Data Change	25-0141T	
L102AD_N010731157	Remove Suit Info		
L102AD_N010731531	Remove Suit Info		
L102AD_N010741426	No Data Change	25-0330T	
L102AD_N010745714	No Data Change	25-0330T	
L102AD_N010746890	No Data Change	25-0330T	
L102AD_N010760633	Remove Suit Info		
L102AD_N010762794	Remove Suit Info		
L102AD_N010763234	Remove Suit Info		
L102AD_N010763705	Remove Suit Info		
L102AD_N010763901	Remove Suit Info		
L102AD_N010765558	Remove Suit Info		
L102AD_N010768214	No Data Change	25-0141T	
L102AD_N010768733	No Data Change	25-0141T	
L102AD_N010769722	No Data Change	25-0141T	
L102AD_N010770800	No Data Change	25-0330T	
L102AD_N010771190	No Data Change	25-0330T	
L102AD_N010773333	Remove Suit Info		
L102AD_N010773747	Remove Suit Info		
L102AD_N010774125	Remove Suit Info		
L102AD_N010774457	Remove Suit Info		
L102AD_N010774556	Remove Suit Info		
L102AD_N010774572	No Data Change	24-0581T	
L102AD_N010774596	Remove Suit Info		
L102AD_N010776743	No Data Change	25-0330T	
L102AD_N010776913	No Data Change	25-0330T	
L102AD_N010777084	No Data Change	25-0330T	
L102AD_N010777617	Remove Suit Info		
L102AD_N010778095	Remove Suit Info		
L102AD_N010781149	Remove Suit Info		
L102AD_N010781430	Remove Suit Info		
L102AD_N010781669	Remove Suit Info		
L102AD_N010781920	Remove Suit Info		
L102AD_N010789191	No Data Change	25-0330T	
L102AD_N010789304	No Data Change	25-0330T	
L102AD_N010789417	No Data Change	25-0330T	
L102AD_N010793843	No Data Change	25-0141T	
L102AD_N010798046	Remove Suit Info		
L102AD_N010798616	No Data Change	25-0330T	
L102AD_N010801316	No Data Change	25-0141T	
L102AD_N010801321	No Data Change	25-0141T	
L102AD_N010801329	No Data Change	25-0141T	
L102AD_N010801331	No Data Change	25-0141T	
L102AD_N010801333	No Data Change	25-0141T	
L102AD_N010802304	No Data Change	25-0141T	
L102AD_N010807678	Remove Suit Info		
L102AD_N010809404	Remove Suit Info		
L102AD_P000047190	Remove Suit Info		
L102AD_P000053825	Remove Suit Info		
L102AD_P000055138	No Data Change	18-0866T	12/20/2019
L102AD_P000062767	Remove Suit Info		
L102AD_P000073906	Remove Suit Info		
L102AD_P008956466	Remove Suit Info		
L102AD_P008957455	Remove Suit Info		
L102AD_P010084453	Remove Suit Info		
L102AD_P010087288	Remove Suit Info		
L102AD_P010088276	No Data Change	22-0946T	6/21/2023
L102AD_P010089042	Remove Suit Info		
L102AD_P010089591	Remove Suit Info		
L102AD_P010089835	Remove Suit Info		
L102AD_P010090106	No Data Change	20-0729T	5/21/2021
L102AD_P010090277	No Data Change	24-0092T	
L102AD_P010090278	Remove Suit Info		
L102AD_P010090579	Remove Suit Info		
L102AD_P010091131	No Data Change	22-0015T	5/31/2022
L102AD_P010093115	Remove Suit Info		
L102AD_R000000010	Remove Suit Info		
L102AD_R000000142	No Data Change	24-0928T	
L102AD_R000000180	Remove Suit Info		
L102AD_R000000232	Remove Suit Info		
L102AD_R000000326	Remove Suit Info		
L102AD_R000000388	Remove Suit Info		
L102AD_R000000531	Remove Suit Info		
L102AD_R000000535	Remove Suit Info		
L102AD_R000000559	Remove Suit Info		
L102AD_R000000615	Remove Suit Info		
L102AD_R000000763	Remove Suit Info		
L102AD_R000000772	Remove Suit Info		
L102AD_R000000773	Remove Suit Info		
L102AD_R000000804	Remove Suit Info		
L102AD_R000000967	Remove Suit Info		
L102AD_R000000998	Remove Suit Info		
L102AD_R000000999	Remove Suit Info		
L102AD_R000001000	Remove Suit Info		
L102AD_R000001001	Remove Suit Info		
L102AD_R000001002	Remove Suit Info		
L102AD_R000001003	Remove Suit Info		
L102AD_R000001004	Remove Suit Info		
L102AD_R000001021	Remove Suit Info		
L102AD_R000001144	Remove Suit Info		
L102AD_R000001192	Remove Suit Info		
L102AD_R000001325	Remove Suit Info		
L102AD_R000001549	Remove Suit Info		
L102AD_R000001550	Remove Suit Info		
L102AD_R000001551	Remove Suit Info		
L102AD_R000001552	Remove Suit Info		
L102AD_R000001579	Remove Suit Info		
L102AD_R000001631	Remove Suit Info		
L102AD_R000001737	Remove Suit Info		
L102AD_R000001743	Remove Suit Info		
L102AD_R000001799	No Data Change	24-0835T	2/25/2025
L102AD_R000001801	Remove Suit Info		
L102AD_R000001922	Remove Suit Info		
L102AD_R000001924	Remove Suit Info		
L102AD_R000001938	Remove Suit Info		
L102AD_R000001958	Remove Suit Info		
L102AD_R000002011	Remove Suit Info		
L102AD_R000002092	Remove Suit Info		
L102AD_R000002097	Remove Suit Info		
L102AD_R000002099	Remove Suit Info		
L102AD_R000002130	Remove Suit Info		
L102AD_R000002155	Remove Suit Info		
L102AD_R000002229	No Data Change	25-0157T	
L102AD_R000002359	Remove Suit Info		
L102AD_R000002534	Remove Suit Info		
L102AD_R000002535	Remove Suit Info		
L102AD_R000002593	Remove Suit Info		
L102AD_R000002847	Remove Suit Info		
L102AD_R000002921	Remove Suit Info		
L102AD_R000002969	Remove Suit Info		
L102AD_R000003051	Remove Suit Info		
L102AD_R000003113	Remove Suit Info		
L102AD_R000003121	Remove Suit Info		
L102AD_R000003139	Remove Suit Info		
L102AD_R000003159	Remove Suit Info		
L102AD_R000003377	Remove Suit Info		
L102AD_R000003388	Remove Suit Info		
L102AD_R000003392	Remove Suit Info		
L102AD_R000003576	Remove Suit Info		
L102AD_R000003680	Remove Suit Info		
L102AD_R000003683	Remove Suit Info		
L102AD_R000003699	Remove Suit Info		
L102AD_R000003777	Remove Suit Info		
L102AD_R000003795	Remove Suit Info		
L102AD_R000003808	Remove Suit Info		
L102AD_R000003811	No Data Change	23-0451T	7/10/2024
L102AD_R000003827	Remove Suit Info		
L102AD_R000003862	Remove Suit Info		
L102AD_R000003910	Remove Suit Info		
L102AD_R000003985	Remove Suit Info		
L102AD_R000004060	Remove Suit Info		
L102AD_R000004064	Remove Suit Info		
L102AD_R000004101	No Data Change	24-0614T	
L102AD_R000004147	Remove Suit Info		
L102AD_R000004288	Remove Suit Info		
L102AD_R000004289	Remove Suit Info		
L102AD_R000004293	Remove Suit Info		
L102AD_R000004324	Remove Suit Info		
L102AD_R000004328	Remove Suit Info		
L102AD_R000004471	Remove Suit Info		
L102AD_R000004544	Remove Suit Info		
L102AD_R000004597	Remove Suit Info		
L102AD_R000004606	Remove Suit Info		
L102AD_R000004607	Remove Suit Info		
L102AD_R000004608	Remove Suit Info		
L102AD_R000004717	Remove Suit Info		
L102AD_R000004777	Remove Suit Info		
L102AD_R000004898	Remove Suit Info		
L102AD_R000004941	Remove Suit Info		
L102AD_R000004997	No Data Change	25-0023T	
L102AD_R000005025	Remove Suit Info		
L102AD_R000005047	Remove Suit Info		
L102AD_R000005122	Remove Suit Info		
L102AD_R000005143	No Data Change	24-0833T	
L102AD_R000005147	Remove Suit Info		
L102AD_R000005181	Remove Suit Info		
L102AD_R000005187	No Data Change	20-0377	
L102AD_R000005203	No Data Change	16-0851	
L102AD_R000005204	No Data Change	25-0017T	
L102AD_R000005219	Remove Suit Info		
L102AD_R000005408	Remove Suit Info		
L102AD_R000005523	Remove Suit Info		
L102AD_R000005533	Remove Suit Info		
L102AD_R000005581	No Data Change	24-0964T	2/25/2025
L102AD_R000005679	Remove Suit Info		
L102AD_R000005706	Remove Suit Info		
L102AD_R000005772	Remove Suit Info		
L102AD_R000005773	Remove Suit Info		
L102AD_R000005978	Remove Suit Info		
L102AD_R000006094	Remove Suit Info		
L102AD_R000006163	Remove Suit Info		
L102AD_R000006164	Remove Suit Info		
L102AD_R000006189	Remove Suit Info		
L102AD_R000006209	Remove Suit Info		
L102AD_R000006526	Remove Suit Info		
L102AD_R000006537	Remove Suit Info		
L102AD_R000006672	Remove Suit Info		
L102AD_R000006677	Remove Suit Info		
L102AD_R000006712	Remove Suit Info		
L102AD_R000006723	Remove Suit Info		
L102AD_R000006727	Remove Suit Info		
L102AD_R000006735	Remove Suit Info		
L102AD_R000006757	Remove Suit Info		
L102AD_R000006759	Remove Suit Info		
L102AD_R000006920	No Data Change	24-0835T	2/25/2025
L102AD_R000006967	Remove Suit Info		
L102AD_R000006998	No Data Change	15-0129T	10/28/2015
L102AD_R000007007	No Data Change	23-0362T	8/20/2024
L102AD_R000007059	Remove Suit Info		
L102AD_R000007101	Remove Suit Info		
L102AD_R000007167	Remove Suit Info		
L102AD_R000007207	Remove Suit Info		
L102AD_R000007259	Remove Suit Info		
L102AD_R000007341	Remove Suit Info		
L102AD_R000007379	Remove Suit Info		
L102AD_R000007399	Remove Suit Info		
L102AD_R000007460	Remove Suit Info		
L102AD_R000007473	Remove Suit Info		
L102AD_R000007514	Remove Suit Info		
L102AD_R000007528	Remove Suit Info		
L102AD_R000007555	Remove Suit Info		
L102AD_R000007618	Remove Suit Info		
L102AD_R000007625	Remove Suit Info		
L102AD_R000007630	Remove Suit Info		
L102AD_R000007665	Remove Suit Info		
L102AD_R000007666	Remove Suit Info		
L102AD_R000007968	Remove Suit Info		
L102AD_R000008025	Remove Suit Info		
L102AD_R000008279	Remove Suit Info		
L102AD_R000008330	Remove Suit Info		
L102AD_R000008437	Remove Suit Info		
L102AD_R000008531	Remove Suit Info		
L102AD_R000008559	Remove Suit Info		
L102AD_R000008591	Remove Suit Info		
L102AD_R000008801	Remove Suit Info		
L102AD_R000008949	Remove Suit Info		
L102AD_R000008950	Remove Suit Info		
L102AD_R000008997	Remove Suit Info		
L102AD_R000009015	Remove Suit Info		
L102AD_R000009191	Remove Suit Info		
L102AD_R000009365	Remove Suit Info		
L102AD_R000009366	Remove Suit Info		
L102AD_R000009426	Remove Suit Info		
L102AD_R000009471	Remove Suit Info		
L102AD_R000009534	Remove Suit Info		
L102AD_R000009654	Remove Suit Info		
L102AD_R000009677	Remove Suit Info		
L102AD_R000009813	Remove Suit Info		
L102AD_R000009814	Remove Suit Info		
L102AD_R000009961	No Data Change	24-0596T	
L102AD_R000009976	Remove Suit Info		
L102AD_R000010045	Remove Suit Info		
L102AD_R000010046	Remove Suit Info		
L102AD_R000010048	Remove Suit Info		
L102AD_R000010049	Remove Suit Info		
L102AD_R000010051	Remove Suit Info		
L102AD_R000010052	Remove Suit Info		
L102AD_R000010157	Remove Suit Info		
L102AD_R000010160	Remove Suit Info		
L102AD_R000010204	Remove Suit Info		
L102AD_R000010240	Remove Suit Info		
L102AD_R000010258	Remove Suit Info		
L102AD_R000010345	No Data Change	24-0848T	
L102AD_R000010429	Remove Suit Info		
L102AD_R000010469	Remove Suit Info		
L102AD_R000010529	Remove Suit Info		
L102AD_R000010661	Remove Suit Info		
L102AD_R000010819	Remove Suit Info		
L102AD_R000010833	Remove Suit Info		
L102AD_R000010861	Remove Suit Info		
L102AD_R000010862	Remove Suit Info		
L102AD_R000010871	Remove Suit Info		
L102AD_R000010874	Remove Suit Info		
L102AD_R000010875	Remove Suit Info		
L102AD_R000010876	Remove Suit Info		
L102AD_R000010877	Remove Suit Info		
L102AD_R000010878	Remove Suit Info		
L102AD_R000010879	Remove Suit Info		
L102AD_R000010884	Remove Suit Info		
L102AD_R000010888	Remove Suit Info		
L102AD_R000011023	Remove Suit Info		
L102AD_R000011257	Remove Suit Info		
L102AD_R000011294	Remove Suit Info		
L102AD_R000011309	Remove Suit Info		
L102AD_R000011332	No Data Change	23-1188T	
L102AD_R000011383	Remove Suit Info		
L102AD_R000011450	Remove Suit Info		
L102AD_R000011453	Remove Suit Info		
L102AD_R000011459	Remove Suit Info		
L102AD_R000011745	Remove Suit Info		
L102AD_R000011811	Remove Suit Info		
L102AD_R000011980	Remove Suit Info		
L102AD_R000011981	Remove Suit Info		
L102AD_R000012245	Remove Suit Info		
L102AD_R000012262	Remove Suit Info		
L102AD_R000012307	Remove Suit Info		
L102AD_R000012321	Remove Suit Info		
L102AD_R000012534	Remove Suit Info		
L102AD_R000012568	Remove Suit Info		
L102AD_R000012885	Remove Suit Info		
L102AD_R000012997	Remove Suit Info		
L102AD_R000013082	Remove Suit Info		
L102AD_R000013221	Remove Suit Info		
L102AD_R000013232	Remove Suit Info		
L102AD_R000013303	Remove Suit Info		
L102AD_R000013327	Remove Suit Info		
L102AD_R000013517	No Data Change	24-0835T	2/25/2025
L102AD_R000013612	Remove Suit Info		
L102AD_R000013693	No Data Change	24-0835T	2/25/2025
L102AD_R000013817	Remove Suit Info		
L102AD_R000013839	Remove Suit Info		
L102AD_R000013927	Remove Suit Info		
L102AD_R000014004	Remove Suit Info		
L102AD_R000014044	No Data Change	18-0658T	5/17/2019
L102AD_R000014308	Remove Suit Info		
L102AD_R000014341	Remove Suit Info		
L102AD_R000014348	Remove Suit Info		
L102AD_R000014349	Remove Suit Info		
L102AD_R000014357	Remove Suit Info		
L102AD_R000014388	Remove Suit Info		
L102AD_R000014557	Remove Suit Info		
L102AD_R000014717	Remove Suit Info		
L102AD_R000014719	Remove Suit Info		
L102AD_R000014769	Remove Suit Info		
L102AD_R000015132	Remove Suit Info		
L102AD_R000015427	Remove Suit Info		
L102AD_R000015661	Remove Suit Info		
L102AD_R000015709	Remove Suit Info		
L102AD_R000015831	Remove Suit Info		
L102AD_R000015864	Remove Suit Info		
L102AD_R000015892	Remove Suit Info		
L102AD_R000015911	Remove Suit Info		
L102AD_R000015923	Remove Suit Info		
L102AD_R000015965	Remove Suit Info		
L102AD_R000015974	Remove Suit Info		
L102AD_R000016036	Remove Suit Info		
L102AD_R000016154	No Data Change	24-0835T	2/25/2025
L102AD_R000016155	Remove Suit Info		
L102AD_R000016256	Remove Suit Info		
L102AD_R000016320	Remove Suit Info		
L102AD_R000016354	Remove Suit Info		
L102AD_R000016484	Remove Suit Info		
L102AD_R000016509	Remove Suit Info		
L102AD_R000016525	Remove Suit Info		
L102AD_R000016533	Remove Suit Info		
L102AD_R000016558	Remove Suit Info		
L102AD_R000016672	Remove Suit Info		
L102AD_R000016710	Remove Suit Info		
L102AD_R000016797	Remove Suit Info		
L102AD_R000016954	Remove Suit Info		
L102AD_R000016964	Remove Suit Info		
L102AD_R000017017	Remove Suit Info		
L102AD_R000017063	No Data Change	24-0906T	3/24/2025
L102AD_R000017074	Remove Suit Info		
L102AD_R000017182	Remove Suit Info		
L102AD_R000017246	Remove Suit Info		
L102AD_R000017300	Remove Suit Info		
L102AD_R000017304	No Data Change	25-0094T	
L102AD_R000017318	No Data Change	21-0940T	6/27/2022
L102AD_R000017357	Remove Suit Info		
L102AD_R000017383	Remove Suit Info		
L102AD_R000017564	Remove Suit Info		
L102AD_R000017565	Remove Suit Info		
L102AD_R000017590	Remove Suit Info		
L102AD_R000017602	Remove Suit Info		
L102AD_R000017739	Remove Suit Info		
L102AD_R000017901	Remove Suit Info		
L102AD_R000017913	Remove Suit Info		
L102AD_R000018067	Remove Suit Info		
L102AD_R000018096	Remove Suit Info		
L102AD_R000018112	Remove Suit Info		
L102AD_R000018131	No Data Change	23-0138T	
L102AD_R000018393	Remove Suit Info		
L102AD_R000018407	Remove Suit Info		
L102AD_R000018416	Remove Suit Info		
L102AD_R000018471	No Data Change	18-0401T	12/20/2019
L102AD_R000018488	Remove Suit Info		
L102AD_R000018544	Remove Suit Info		
L102AD_R000018764	No Data Change	23-0906T	3/19/2024
L102AD_R000018812	Remove Suit Info		
L102AD_R000018848	No Data Change	24-0835T	2/25/2025
L102AD_R000018867	Remove Suit Info		
L102AD_R000018868	Remove Suit Info		
L102AD_R000018873	Remove Suit Info		
L102AD_R000019033	Remove Suit Info		
L102AD_R000019162	Remove Suit Info		
L102AD_R000019316	Remove Suit Info		
L102AD_R000019317	No Data Change	24-0835T	2/25/2025
L102AD_R000019339	Remove Suit Info		
L102AD_R000019351	Remove Suit Info		
L102AD_R000019377	Remove Suit Info		
L102AD_R000019391	Remove Suit Info		
L102AD_R000019487	Remove Suit Info		
L102AD_R000019644	Remove Suit Info		
L102AD_R000019670	Remove Suit Info		
L102AD_R000019671	Remove Suit Info		
L102AD_R000019740	Remove Suit Info		
L102AD_R000019749	Remove Suit Info		
L102AD_R000019806	Remove Suit Info		
L102AD_R000020062	Use Previous Values	21-0938T	4/12/2023
L102AD_R000020199	No Data Change	24-0869T	
L102AD_R000020227	Remove Suit Info		
L102AD_R000020324	Remove Suit Info		
L102AD_R000020449	Remove Suit Info		
L102AD_R000020485	No Data Change	20-0823T	
L102AD_R000020521	No Data Change	18-0446T	3/15/2019
L102AD_R000020665	Remove Suit Info		
L102AD_R000020740	Remove Suit Info		
L102AD_R000020881	Remove Suit Info		
L102AD_R000021040	Remove Suit Info		
L102AD_R000021044	Remove Suit Info		
L102AD_R000021174	Remove Suit Info		
L102AD_R000021200	Remove Suit Info		
L102AD_R000021221	No Data Change	24-0910T	
L102AD_R000021372	Remove Suit Info		
L102AD_R000021438	Remove Suit Info		
L102AD_R000021481	No Data Change	21-0873T	9/20/2022
L102AD_R000021510	Remove Suit Info		
L102AD_R000021511	Remove Suit Info		
L102AD_R000021595	Remove Suit Info		
L102AD_R000021693	Remove Suit Info		
L102AD_R000021869	Remove Suit Info		
L102AD_R000021901	Remove Suit Info		
L102AD_R000021918	Remove Suit Info		
L102AD_R000021936	Remove Suit Info		
L102AD_R000022024	No Data Change	21-0557T	
L102AD_R000022025	No Data Change	21-0557T	
L102AD_R000022135	Remove Suit Info		
L102AD_R000022138	Remove Suit Info		
L102AD_R000022141	Remove Suit Info		
L102AD_R000022393	Remove Suit Info		
L102AD_R000022522	Remove Suit Info		
L102AD_R000022556	Remove Suit Info		
L102AD_R000022620	No Data Change	24-0832T	5/14/2025
L102AD_R000022625	Remove Suit Info		
L102AD_R000022627	Remove Suit Info		
L102AD_R000022632	Remove Suit Info		
L102AD_R000022741	Remove Suit Info		
L102AD_R000022750	No Data Change	24-0593T	1/6/2025
L102AD_R000022811	Remove Suit Info		
L102AD_R000023026	Remove Suit Info		
L102AD_R000023106	Remove Suit Info		
L102AD_R000023107	Remove Suit Info		
L102AD_R000023108	Remove Suit Info		
L102AD_R000023151	Remove Suit Info		
L102AD_R000023198	No Data Change	25-0035T	
L102AD_R000023261	Remove Suit Info		
L102AD_R000023301	Remove Suit Info		
L102AD_R000023357	Remove Suit Info		
L102AD_R000023371	Remove Suit Info		
L102AD_R000023451	Remove Suit Info		
L102AD_R000023690	Remove Suit Info		
L102AD_R000023719	Remove Suit Info		
L102AD_R000023737	Remove Suit Info		
L102AD_R000023759	Remove Suit Info		
L102AD_R000023788	Remove Suit Info		
L102AD_R000023854	Remove Suit Info		
L102AD_R000023945	Remove Suit Info		
L102AD_R000024005	Remove Suit Info		
L102AD_R000024037	Remove Suit Info		
L102AD_R000024193	Remove Suit Info		
L102AD_R000024234	Remove Suit Info		
L102AD_R000024374	Remove Suit Info		
L102AD_R000024378	Remove Suit Info		
L102AD_R000024393	Remove Suit Info		
L102AD_R000024405	Remove Suit Info		
L102AD_R000024496	Remove Suit Info		
L102AD_R000024580	Remove Suit Info		
L102AD_R000024917	Remove Suit Info		
L102AD_R000024980	Remove Suit Info		
L102AD_R000025085	Remove Suit Info		
L102AD_R000025088	Remove Suit Info		
L102AD_R000025146	Remove Suit Info		
L102AD_R000025174	Remove Suit Info		
L102AD_R000025481	Remove Suit Info		
L102AD_R000025563	No Data Change	19-1312T	10/25/2021
L102AD_R000025564	No Data Change	19-1312T	10/25/2021
L102AD_R000025608	Remove Suit Info		
L102AD_R000025610	Remove Suit Info		
L102AD_R000025691	Remove Suit Info		
L102AD_R000025773	Remove Suit Info		
L102AD_R000025783	Remove Suit Info		
L102AD_R000026021	Remove Suit Info		
L102AD_R000026186	Remove Suit Info		
L102AD_R000026188	Remove Suit Info		
L102AD_R000026318	Remove Suit Info		
L102AD_R000026358	Remove Suit Info		
L102AD_R000026363	Remove Suit Info		
L102AD_R000026440	Remove Suit Info		
L102AD_R000026550	Remove Suit Info		
L102AD_R000026572	Remove Suit Info		
L102AD_R000026633	Remove Suit Info		
L102AD_R000026694	Remove Suit Info		
L102AD_R000026803	Remove Suit Info		
L102AD_R000026923	Remove Suit Info		
L102AD_R000026933	Remove Suit Info		
L102AD_R000026963	Remove Suit Info		
L102AD_R000027026	Remove Suit Info		
L102AD_R000027045	Remove Suit Info		
L102AD_R000027113	Remove Suit Info		
L102AD_R000027116	Remove Suit Info		
L102AD_R000027117	Remove Suit Info		
L102AD_R000027145	Remove Suit Info		
L102AD_R000027146	Remove Suit Info		
L102AD_R000027177	No Data Change	23-0450T	6/12/2024
L102AD_R000027178	No Data Change	23-0450T	6/12/2024
L102AD_R000027216	No Data Change	25-0233T	
L102AD_R000027230	Remove Suit Info		
L102AD_R000027231	Remove Suit Info		
L102AD_R000027246	Remove Suit Info		
L102AD_R000027248	Remove Suit Info		
L102AD_R000027584	Remove Suit Info		
L102AD_R000027589	Remove Suit Info		
L102AD_R000027608	Remove Suit Info		
L102AD_R000027729	Remove Suit Info		
L102AD_R000027988	Remove Suit Info		
L102AD_R000028069	Remove Suit Info		
L102AD_R000028117	Remove Suit Info		
L102AD_R000028130	Remove Suit Info		
L102AD_R000028143	Remove Suit Info		
L102AD_R000028159	Remove Suit Info		
L102AD_R000028160	Remove Suit Info		
L102AD_R000028161	Remove Suit Info		
L102AD_R000028269	Remove Suit Info		
L102AD_R000028419	Remove Suit Info		
L102AD_R000028427	Remove Suit Info		
L102AD_R000028467	Remove Suit Info		
L102AD_R000028579	Remove Suit Info		
L102AD_R000028644	No Data Change	24-0910T	
L102AD_R000028692	Remove Suit Info		
L102AD_R000028782	Remove Suit Info		
L102AD_R000028852	Remove Suit Info		
L102AD_R000028853	Remove Suit Info		
L102AD_R000028892	Remove Suit Info		
L102AD_R000028938	Remove Suit Info		
L102AD_R000029026	Remove Suit Info		
L102AD_R000029098	Remove Suit Info		
L102AD_R000029100	No Data Change	24-0997T	
L102AD_R000029189	Remove Suit Info		
L102AD_R000029268	Remove Suit Info		
L102AD_R000029309	No Data Change	24-0835T	2/25/2025
L102AD_R000029352	Remove Suit Info		
L102AD_R000029406	No Data Change	24-0616T	2/25/2025
L102AD_R000029435	Remove Suit Info		
L102AD_R000029445	Remove Suit Info		
L102AD_R000029465	Remove Suit Info		
L102AD_R000029802	No Data Change	15-0020T	8/25/2015
L102AD_R000029921	Remove Suit Info		
L102AD_R000030038	Remove Suit Info		
L102AD_R000030090	Remove Suit Info		
L102AD_R000030192	No Data Change	23-0986T	8/20/2024
L102AD_R000030217	Remove Suit Info		
L102AD_R000030258	Remove Suit Info		
L102AD_R000030261	Remove Suit Info		
L102AD_R000030262	Remove Suit Info		
L102AD_R000030351	Remove Suit Info		
L102AD_R000030473	Remove Suit Info		
L102AD_R000030485	Remove Suit Info		
L102AD_R000030538	Remove Suit Info		
L102AD_R000030556	Remove Suit Info		
L102AD_R000030557	Remove Suit Info		
L102AD_R000030609	Remove Suit Info		
L102AD_R000030670	Remove Suit Info		
L102AD_R000030683	Remove Suit Info		
L102AD_R000030703	Remove Suit Info		
L102AD_R000030789	No Data Change	23-0026T	
L102AD_R000030791	No Data Change	23-0026T	
L102AD_R000031012	Remove Suit Info		
L102AD_R000031190	Remove Suit Info		
L102AD_R000031239	Remove Suit Info		
L102AD_R000031346	Remove Suit Info		
L102AD_R000031351	Remove Suit Info		
L102AD_R000031487	Remove Suit Info		
L102AD_R000031494	Remove Suit Info		
L102AD_R000031505	Remove Suit Info		
L102AD_R000031592	Remove Suit Info		
L102AD_R000031611	Remove Suit Info		
L102AD_R000031853	Remove Suit Info		
L102AD_R000031891	Remove Suit Info		
L102AD_R000031981	Remove Suit Info		
L102AD_R000032011	No Data Change	24-0861T	
L102AD_R000032037	Remove Suit Info		
L102AD_R000032253	Remove Suit Info		
L102AD_R000032303	Remove Suit Info		
L102AD_R000032348	Remove Suit Info		
L102AD_R000032445	Remove Suit Info		
L102AD_R000032730	Remove Suit Info		
L102AD_R000032740	Remove Suit Info		
L102AD_R000032774	Remove Suit Info		
L102AD_R000032809	Remove Suit Info		
L102AD_R000032817	Remove Suit Info		
L102AD_R000032857	Remove Suit Info		
L102AD_R000032858	Remove Suit Info		
L102AD_R000032912	Remove Suit Info		
L102AD_R000032919	Remove Suit Info		
L102AD_R000032947	Remove Suit Info		
L102AD_R000032963	No Data Change	23-1012T	5/14/2025
L102AD_R000033054	No Data Change	23-1166T	4/23/2024
L102AD_R000033141	Remove Suit Info		
L102AD_R000033146	Remove Suit Info		
L102AD_R000033203	Remove Suit Info		
L102AD_R000033223	Remove Suit Info		
L102AD_R000033224	Remove Suit Info		
L102AD_R000033231	Remove Suit Info		
L102AD_R000033270	Remove Suit Info		
L102AD_R000033297	Remove Suit Info		
L102AD_R000033299	No Data Change	16-0155T	9/23/2019
L102AD_R000033484	Remove Suit Info		
L102AD_R000033498	Remove Suit Info		
L102AD_R000033545	No Data Change	24-0835T	2/25/2025
L102AD_R000033655	Remove Suit Info		
L102AD_R000033677	Remove Suit Info		
L102AD_R000033713	No Data Change	19-1159T	
L102AD_R000034279	Remove Suit Info		
L102AD_R000034282	Remove Suit Info		
L102AD_R000034339	Remove Suit Info		
L102AD_R000034347	Remove Suit Info		
L102AD_R000034405	Remove Suit Info		
L102AD_R000034462	Remove Suit Info		
L102AD_R000034486	Remove Suit Info		
L102AD_R000034494	Remove Suit Info		
L102AD_R000034521	Remove Suit Info		
L102AD_R000034556	Remove Suit Info		
L102AD_R000034584	Remove Suit Info		
L102AD_R000034585	Remove Suit Info		
L102AD_R000034614	Remove Suit Info		
L102AD_R000034795	Remove Suit Info		
L102AD_R000034797	Remove Suit Info		
L102AD_R000034798	Remove Suit Info		
L102AD_R000034799	Remove Suit Info		
L102AD_R000034800	Remove Suit Info		
L102AD_R000034801	Remove Suit Info		
L102AD_R000034804	Remove Suit Info		
L102AD_R000034805	Remove Suit Info		
L102AD_R000034806	Remove Suit Info		
L102AD_R000034807	Remove Suit Info		
L102AD_R000034808	Remove Suit Info		
L102AD_R000034809	Remove Suit Info		
L102AD_R000034810	Remove Suit Info		
L102AD_R000034812	Remove Suit Info		
L102AD_R000034814	Remove Suit Info		
L102AD_R000034815	Remove Suit Info		
L102AD_R000034817	Remove Suit Info		
L102AD_R000034818	Remove Suit Info		
L102AD_R000034819	Remove Suit Info		
L102AD_R000034821	Remove Suit Info		
L102AD_R000034822	Remove Suit Info		
L102AD_R000034823	Remove Suit Info		
L102AD_R000034911	Remove Suit Info		
L102AD_R000034924	Remove Suit Info		
L102AD_R000034976	Remove Suit Info		
L102AD_R000035050	Remove Suit Info		
L102AD_R000035053	Remove Suit Info		
L102AD_R000035054	Remove Suit Info		
L102AD_R000035056	Remove Suit Info		
L102AD_R000035065	Remove Suit Info		
L102AD_R000035066	Remove Suit Info		
L102AD_R000035069	Remove Suit Info		
L102AD_R000035070	Remove Suit Info		
L102AD_R000035119	Remove Suit Info		
L102AD_R000035120	Remove Suit Info		
L102AD_R000035146	Remove Suit Info		
L102AD_R000035239	Remove Suit Info		
L102AD_R000035352	Remove Suit Info		
L102AD_R000035412	Remove Suit Info		
L102AD_R000035413	Remove Suit Info		
L102AD_R000035595	Remove Suit Info		
L102AD_R000035624	Remove Suit Info		
L102AD_R000035625	Remove Suit Info		
L102AD_R000035677	No Data Change	24-0616T	2/25/2025
L102AD_R000035742	Remove Suit Info		
L102AD_R000035780	No Data Change	23-0905T	
L102AD_R000035827	Remove Suit Info		
L102AD_R000035888	Remove Suit Info		
L102AD_R000035933	Remove Suit Info		
L102AD_R000036072	Remove Suit Info		
L102AD_R000036074	Remove Suit Info		
L102AD_R000036109	Remove Suit Info		
L102AD_R000036124	No Data Change	23-0450T	6/12/2024
L102AD_R000036172	Remove Suit Info		
L102AD_R000036204	Remove Suit Info		
L102AD_R000036490	Remove Suit Info		
L102AD_R000036526	Remove Suit Info		
L102AD_R000036640	No Data Change	23-0138T	
L102AD_R000036679	Remove Suit Info		
L102AD_R000036710	Remove Suit Info		
L102AD_R000036757	Remove Suit Info		
L102AD_R000036775	Remove Suit Info		
L102AD_R000036776	Remove Suit Info		
L102AD_R000036794	Remove Suit Info		
L102AD_R000036880	Remove Suit Info		
L102AD_R000036945	No Data Change	24-0835T	2/25/2025
L102AD_R000036963	Remove Suit Info		
L102AD_R000036964	Remove Suit Info		
L102AD_R000037021	Remove Suit Info		
L102AD_R000037053	Remove Suit Info		
L102AD_R000037098	Remove Suit Info		
L102AD_R000037101	Remove Suit Info		
L102AD_R000037118	Remove Suit Info		
L102AD_R000037139	Remove Suit Info		
L102AD_R000037189	Remove Suit Info		
L102AD_R000037269	Remove Suit Info		
L102AD_R000037301	Remove Suit Info		
L102AD_R000037545	No Data Change	23-0151T	
L102AD_R000037570	Remove Suit Info		
L102AD_R000037596	No Data Change	25-0023T	
L102AD_R000037678	Remove Suit Info		
L102AD_R000037679	Remove Suit Info		
L102AD_R000037709	Remove Suit Info		
L102AD_R000037737	Remove Suit Info		
L102AD_R000037796	Remove Suit Info		
L102AD_R000037881	Remove Suit Info		
L102AD_R000037885	Remove Suit Info		
L102AD_R000037992	No Data Change	23-1143T	
L102AD_R000038146	No Data Change	23-0125T	11/13/2024
L102AD_R000038293	Remove Suit Info		
L102AD_R000038364	Remove Suit Info		
L102AD_R000038388	No Data Change	24-0599T	
L102AD_R000038430	Remove Suit Info		
L102AD_R000038431	Remove Suit Info		
L102AD_R000038543	Remove Suit Info		
L102AD_R000038941	Remove Suit Info		
L102AD_R000038942	Remove Suit Info		
L102AD_R000038950	Remove Suit Info		
L102AD_R000039436	Remove Suit Info		
L102AD_R000039552	Remove Suit Info		
L102AD_R000039559	Remove Suit Info		
L102AD_R000039697	Remove Suit Info		
L102AD_R000039717	Remove Suit Info		
L102AD_R000039834	Remove Suit Info		
L102AD_R000039853	Remove Suit Info		
L102AD_R000040164	Remove Suit Info		
L102AD_R000040203	Remove Suit Info		
L102AD_R000040219	Remove Suit Info		
L102AD_R000040311	Remove Suit Info		
L102AD_R000040367	Remove Suit Info		
L102AD_R000040460	Remove Suit Info		
L102AD_R000040613	No Data Change	23-0518T	
L102AD_R000040690	Remove Suit Info		
L102AD_R000040811	Remove Suit Info		
L102AD_R000040921	Remove Suit Info		
L102AD_R000041184	Remove Suit Info		
L102AD_R000041518	Remove Suit Info		
L102AD_R000041955	Remove Suit Info		
L102AD_R000043684	Remove Suit Info		
L102AD_R000043691	Remove Suit Info		
L102AD_R000043718	Remove Suit Info		
L102AD_R000043736	Remove Suit Info		
L102AD_R000044074	Remove Suit Info		
L102AD_R000044077	Remove Suit Info		
L102AD_R000044179	Remove Suit Info		
L102AD_R000044417	Remove Suit Info		
L102AD_R000044561	Remove Suit Info		
L102AD_R000045508	Remove Suit Info		
L102AD_R000045585	Remove Suit Info		
L102AD_R000045645	Remove Suit Info		
L102AD_R000045649	No Data Change	23-0450T	6/12/2024
L102AD_R000045688	No Data Change	21-0953T	
L102AD_R000045703	Remove Suit Info		
L102AD_R000045771	Remove Suit Info		
L102AD_R000045876	Remove Suit Info		
L102AD_R000045991	No Data Change	23-1180T	
L102AD_R000046412	Remove Suit Info		
L102AD_R000046413	Remove Suit Info		
L102AD_R000046437	Remove Suit Info		
L102AD_R000046558	Remove Suit Info		
L102AD_R000046564	Remove Suit Info		
L102AD_R000046600	Remove Suit Info		
L102AD_R000046684	Remove Suit Info		
L102AD_R000046699	Remove Suit Info		
L102AD_R000046705	Remove Suit Info		
L102AD_R000046710	Remove Suit Info		
L102AD_R000047005	Remove Suit Info		
L102AD_R000047260	Remove Suit Info		
L102AD_R000047271	Remove Suit Info		
L102AD_R000047291	No Data Change	23-0450T	6/12/2024
L102AD_R000047311	Remove Suit Info		
L102AD_R000047349	Remove Suit Info		
L102AD_R000047446	Remove Suit Info		
L102AD_R000047474	No Data Change	23-0899T	4/10/2024
L102AD_R000047581	Remove Suit Info		
L102AD_R000047970	No Data Change	23-1025T	
L102AD_R000047993	Remove Suit Info		
L102AD_R000048187	Remove Suit Info		
L102AD_R000048188	Remove Suit Info		
L102AD_R000048189	Remove Suit Info		
L102AD_R000048483	Remove Suit Info		
L102AD_R000048499	Remove Suit Info		
L102AD_R000048880	Remove Suit Info		
L102AD_R000049406	Remove Suit Info		
L102AD_R000049491	Remove Suit Info		
L102AD_R000049496	Remove Suit Info		
L102AD_R000049537	Remove Suit Info		
L102AD_R000049585	Remove Suit Info		
L102AD_R000049600	Remove Suit Info		
L102AD_R000049626	Remove Suit Info		
L102AD_R000049674	Remove Suit Info		
L102AD_R000049943	Remove Suit Info		
L102AD_R000050174	Remove Suit Info		
L102AD_R000050881	Remove Suit Info		
L102AD_R000050886	Remove Suit Info		
L102AD_R000050891	Remove Suit Info		
L102AD_R000050896	Remove Suit Info		
L102AD_R000050901	Remove Suit Info		
L102AD_R000050937	Remove Suit Info		
L102AD_R000050940	Remove Suit Info		
L102AD_R000050943	Remove Suit Info		
L102AD_R000050944	No Data Change	23-1161T	6/12/2024
L102AD_R000051113	Remove Suit Info		
L102AD_R000051134	Remove Suit Info		
L102AD_R000051480	Remove Suit Info		
L102AD_R000051682	No Data Change	14-0338-T	
L102AD_R000051687	Remove Suit Info		
L102AD_R000051688	Remove Suit Info		
L102AD_R000051715	Remove Suit Info		
L102AD_R000051721	Remove Suit Info		
L102AD_R000051786	Remove Suit Info		
L102AD_R000051870	No Data Change	23-1269T	
L102AD_R000051888	Remove Suit Info		
L102AD_R000051922	Remove Suit Info		
L102AD_R000052015	No Data Change	23-1012T	5/14/2025
L102AD_R000052062	No Data Change	20-0711T	1/31/2022
L102AD_R000052207	Remove Suit Info		
L102AD_R000052509	Remove Suit Info		
L102AD_R000052641	Remove Suit Info		
L102AD_R000052650	Remove Suit Info		
L102AD_R000052696	Remove Suit Info		
L102AD_R000052929	Remove Suit Info		
L102AD_R000052978	Remove Suit Info		
L102AD_R000052999	Remove Suit Info		
L102AD_R000053948	Remove Suit Info		
L102AD_R000053995	Remove Suit Info		
L102AD_R000054314	Remove Suit Info		
L102AD_R000054459	Remove Suit Info		
L102AD_R000054939	Remove Suit Info		
L102AD_R000056382	Remove Suit Info		
L102AD_R000058613	Remove Suit Info		
L102AD_R000059588	Remove Suit Info		
L102AD_R000060072	Remove Suit Info		
L102AD_R000060524	Remove Suit Info		
L102AD_R000060546	Remove Suit Info		
L102AD_R000060805	Remove Suit Info		
L102AD_R000061707	No Data Change	19-0919T	8/18/2020
L102AD_R000061716	Remove Suit Info		
L102AD_R000061830	Remove Suit Info		
L102AD_R000062111	Remove Suit Info		
L102AD_R000062328	Remove Suit Info		
L102AD_R000062329	Remove Suit Info		
L102AD_R000062552	Remove Suit Info		
L102AD_R000062553	Remove Suit Info		
L102AD_R000062555	Remove Suit Info		
L102AD_R000062560	Remove Suit Info		
L102AD_R000063258	Remove Suit Info		
L102AD_R000063330	Remove Suit Info		
L102AD_R000063862	Remove Suit Info		
L102AD_R000063927	Remove Suit Info		
L102AD_R000063994	Remove Suit Info		
L102AD_R000064016	Remove Suit Info		
L102AD_R000064018	Remove Suit Info		
L102AD_R000064074	Remove Suit Info		
L102AD_R000064590	Remove Suit Info		
L102AD_R000064608	Remove Suit Info		
L102AD_R000064643	Remove Suit Info		
L102AD_R000064644	Remove Suit Info		
L102AD_R000065703	Remove Suit Info		
L102AD_R000065727	Remove Suit Info		
L102AD_R000065729	Remove Suit Info		
L102AD_R000065918	Remove Suit Info		
L102AD_R000065946	Remove Suit Info		
L102AD_R000066105	Remove Suit Info		
L102AD_R000066121	No Data Change	23-1261T	8/21/2024
L102AD_R000066158	Remove Suit Info		
L102AD_R000066192	No Data Change	23-0362T	8/20/2024
L102AD_R000066292	Remove Suit Info		
L102AD_R000066392	Remove Suit Info		
L102AD_R000066405	Remove Suit Info		
L102AD_R000066798	Remove Suit Info		
L102AD_R000066841	No Data Change	23-0845T	4/10/2024
L102AD_R000067023	Remove Suit Info		
L102AD_R000067358	Remove Suit Info		
L102AD_R000067513	Remove Suit Info		
L102AD_R000067986	Remove Suit Info		
L102AD_R000069096	Remove Suit Info		
L102AD_R000069776	Remove Suit Info		
L102AD_R000069837	Remove Suit Info		
L102AD_R000069928	Remove Suit Info		
L102AD_R000069953	Remove Suit Info		
L102AD_R000069967	Remove Suit Info		
L102AD_R000070260	Remove Suit Info		
L102AD_R000070272	Remove Suit Info		
L102AD_R000070598	Remove Suit Info		
L102AD_R000070617	Remove Suit Info		
L102AD_R000071509	Remove Suit Info		
L102AD_R000071520	Remove Suit Info		
L102AD_R000071757	Remove Suit Info		
L102AD_R000072509	Remove Suit Info		
L102AD_R000073006	Remove Suit Info		
L102AD_R000073132	Remove Suit Info		
L102AD_R000073151	Remove Suit Info		
L102AD_R000073225	Remove Suit Info		
L102AD_R000073238	Remove Suit Info		
L102AD_R000073376	Remove Suit Info		
L102AD_R000073571	Remove Suit Info		
L102AD_R000073579	Remove Suit Info		
L102AD_R000073581	Remove Suit Info		
L102AD_R000073589	Remove Suit Info		
L102AD_R000073929	Remove Suit Info		
L102AD_R000073992	Remove Suit Info		
L102AD_R000074002	Remove Suit Info		
L102AD_R000074117	Remove Suit Info		
L102AD_R000074171	Remove Suit Info		
L102AD_R000074219	No Data Change	23-1064T	4/23/2024
L102AD_R000074896	Remove Suit Info		
L102AD_R000075218	No Data Change	22-0618T	10/2/2024
L102AD_R000075246	No Data Change	18-1096T	
L102AD_R000075300	Remove Suit Info		
L102AD_R000075361	Remove Suit Info		
L102AD_R000075459	Remove Suit Info		
L102AD_R000075468	Remove Suit Info		
L102AD_R000075491	Remove Suit Info		
L102AD_R000075619	Remove Suit Info		
L102AD_R000075695	Remove Suit Info		
L102AD_R000075895	Remove Suit Info		
L102AD_R000076338	Remove Suit Info		
L102AD_R000076340	Remove Suit Info		
L102AD_R008955895	Remove Suit Info		
L102AD_R008956105	Remove Suit Info		
L102AD_R008956931	Remove Suit Info		
L102AD_R008956986	Remove Suit Info		
L102AD_R008956987	Remove Suit Info		
L102AD_R008957630	Remove Suit Info		
L102AD_R008957927	Remove Suit Info		
L102AD_R008958064	Remove Suit Info		
L102AD_R009920075	Remove Suit Info		
L102AD_R009920116	Remove Suit Info		
L102AD_R009920233	Remove Suit Info		
L102AD_R009920257	Remove Suit Info		
L102AD_R009920308	Remove Suit Info		
L102AD_R009920342	Remove Suit Info		
L102AD_R009920738	No Data Change	23-0845T	4/10/2024
L102AD_R010084109	Remove Suit Info		
L102AD_R010084118	Remove Suit Info		
L102AD_R010084239	Remove Suit Info		
L102AD_R010085073	Remove Suit Info		
L102AD_R010085179	Remove Suit Info		
L102AD_R010085511	Remove Suit Info		
L102AD_R010085777	Remove Suit Info		
L102AD_R010086147	Remove Suit Info		
L102AD_R010086236	Remove Suit Info		
L102AD_R010086868	Remove Suit Info		
L102AD_R010087246	Remove Suit Info		
L102AD_R010088431	Remove Suit Info		
L102AD_R010088432	Remove Suit Info		
L102AD_R010088433	Remove Suit Info		
L102AD_R010088565	Remove Suit Info		
L102AD_R010088634	Remove Suit Info		
L102AD_R010088731	Remove Suit Info		
L102AD_R010088733	Remove Suit Info		
L102AD_R010088811	Remove Suit Info		
L102AD_R010089210	Remove Suit Info		
L102AD_R010089212	Remove Suit Info		
L102AD_R010089316	Remove Suit Info		
L102AD_R010090083	Remove Suit Info		
L102AD_R010090393	Remove Suit Info		
L102AD_R010090556	Remove Suit Info		
L102AD_R010090628	Remove Suit Info		
L102AD_R010090830	Remove Suit Info		
L102AD_R010090905	No Data Change	19-1089T	8/29/2022
L102AD_R010090985	Remove Suit Info		
L102AD_R010091546	Remove Suit Info		
L102AD_R010091629	Remove Suit Info		
L102AD_R010091800	Remove Suit Info		
L102AD_R010091917	No Data Change	20-0377	
L102AD_R010091956	Remove Suit Info		
L102AD_R010092050	Remove Suit Info		
L102AD_R010092569	Remove Suit Info		
L102AD_R010092651	Remove Suit Info		
L102AD_R010092782	No Data Change	25-0233T	
L102AD_R010093310	Remove Suit Info		
L102AD_R010093533	Remove Suit Info		
L102AD_R010093716	No Data Change	24-0832T	5/14/2025
L102AD_R010094277	Remove Suit Info		
L102AD_R010094369	Remove Suit Info		
L102AD_R010094370	Remove Suit Info		
L102AD_R010094371	Remove Suit Info		
L102AD_R010094405	Remove Suit Info		
L102AD_R010094459	Remove Suit Info		
L102AD_R010094507	Remove Suit Info		
L102AD_R010094551	Remove Suit Info		
L102AD_R010094552	Remove Suit Info		
L102AD_R010094705	Remove Suit Info		
L102AD_R010094807	Remove Suit Info		
L102AD_R010095206	Remove Suit Info		
L102AD_R010095648	Remove Suit Info		
L102AD_R010096031	Remove Suit Info		
L102AD_R010096157	Remove Suit Info		
L102AD_R010096186	Remove Suit Info		
L102AD_R010096188	Remove Suit Info		
L102AD_R010096193	Remove Suit Info		
L102AD_R010097146	Remove Suit Info		
L102AD_R010098380	Remove Suit Info		
L102AD_R010098542	Remove Suit Info		
L105_M101004	Remove Suit Info		
L105_M102424	Remove Suit Info		
L105_M102499	Remove Suit Info		
L105_M102674	Remove Suit Info		
L105_M102919	Remove Suit Info		
L105_M105366	Remove Suit Info		
L105_M111973	No Data Change	21-2983	
L105_M114673	Remove Suit Info		
L105_M117219	Remove Suit Info		
L105_M117356	Remove Suit Info		
L105_M117569	Remove Suit Info		
L105_M117585	Remove Suit Info		
L105_M117636	Remove Suit Info		
L105_M117659	Remove Suit Info		
L105_M117747	Remove Suit Info		
L105_M117819	Remove Suit Info		
L105_M118199	Remove Suit Info		
L105_M118640	Remove Suit Info		
L105_M118862	Remove Suit Info		
L105_M13886	Remove Suit Info		
L105_M53488	Remove Suit Info		
L105_M53812	Remove Suit Info		
L105_M61103	No Data Change	24-1746	
L105_M72480	Remove Suit Info		
L105_M88799	No Data Change	20-1623	6/23/2022
L105_M94034	No Data Change	18-1380	10/28/2021
L105_M95473	Remove Suit Info		
L105_M99089	Remove Suit Info		
L105_P106535	Remove Suit Info		
L105_P115212	Remove Suit Info		
L105_P115323	Remove Suit Info		
L105_P115328	Remove Suit Info		
L105_P115330	Remove Suit Info		
L105_P117200	Remove Suit Info		
L105_P117712	Remove Suit Info		
L105_P117713	Remove Suit Info		
L105_P117716	Remove Suit Info		
L105_P119013	No Data Change	22-1466	6/6/2023
L105_P119126	Remove Suit Info		
L105_P119243	Remove Suit Info		
L105_P119376	Remove Suit Info		
L105_P121140	Remove Suit Info		
L105_P121889	No Data Change	24-2490	
L105_P121946	Remove Suit Info		
L105_P121990	Remove Suit Info		
L105_P122166	Remove Suit Info		
L105_P122168	Remove Suit Info		
L105_P127374	Remove Suit Info		
L105_P59195	Remove Suit Info		
L105_P61337	Remove Suit Info		
L105_P91007	Remove Suit Info		
L105_P95675	Remove Suit Info		
L105_P99468	Remove Suit Info		
L105_R100165	Remove Suit Info		
L105_R100490	Remove Suit Info		
L105_R100505	No Data Change	21-2338	2/17/2022
L105_R100809	Remove Suit Info		
L105_R101609	Remove Suit Info		
L105_R102004	Remove Suit Info		
L105_R102168	Remove Suit Info		
L105_R102931	No Data Change	15-0460	6/20/2018
L105_R103026	Remove Suit Info		
L105_R103096	Remove Suit Info		
L105_R103249	Remove Suit Info		
L105_R103822	No Data Change	15-1779	
L105_R104774	Remove Suit Info		
L105_R104959	Remove Suit Info		
L105_R104986	No Data Change	24-1639	3/12/2025
L105_R106509	Remove Suit Info		
L105_R10743	No Data Change	16-0864	
L105_R110465	Remove Suit Info		
L105_R111263	Remove Suit Info		
L105_R11150	No Data Change	25-0684-DCE	
L105_R11289	Remove Suit Info		
L105_R11307	Remove Suit Info		
L105_R11319	Remove Suit Info		
L105_R113221	Remove Suit Info		
L105_R113686	Remove Suit Info		
L105_R114192	Remove Suit Info		
L105_R11495	Remove Suit Info		
L105_R11534	No Data Change	16-1577	
L105_R11567	Remove Suit Info		
L105_R11591	Remove Suit Info		
L105_R116601	Remove Suit Info		
L105_R117293	No Data Change	25-0700-DCE	
L105_R117327	Remove Suit Info		
L105_R11779	Remove Suit Info		
L105_R118337	Remove Suit Info		
L105_R119343	Remove Suit Info		
L105_R119349	Remove Suit Info		
L105_R119668	No Data Change	23-1018	
L105_R12069	No Data Change	24-0964	3/12/2025
L105_R120901	Remove Suit Info		
L105_R120959	Remove Suit Info		
L105_R121850	No Data Change	21-0202	
L105_R122302	Remove Suit Info		
L105_R122303	No Data Change	19-2892	
L105_R122916	Remove Suit Info		
L105_R123054	Use Previous Values	23-2669	
L105_R123552	Remove Suit Info		
L105_R123569	Remove Suit Info		
L105_R123571	Remove Suit Info		
L105_R123644	Remove Suit Info		
L105_R124319	Remove Suit Info		
L105_R124517	Remove Suit Info		
L105_R127349	Remove Suit Info		
L105_R12783	Remove Suit Info		
L105_R12824	Remove Suit Info		
L105_R129261	Remove Suit Info		
L105_R12946	Remove Suit Info		
L105_R129961	Remove Suit Info		
L105_R130428	Remove Suit Info		
L105_R131419	Remove Suit Info		
L105_R132035	Remove Suit Info		
L105_R132452	No Data Change	22-1538	
L105_R132504	Remove Suit Info		
L105_R132790	Remove Suit Info		
L105_R133014	Remove Suit Info		
L105_R133276	Remove Suit Info		
L105_R134304	Remove Suit Info		
L105_R134317	No Data Change	22-0675	10/26/2022
L105_R134510	Previous Cause/Update Judgment	24-3059-DCD	4/23/2025
L105_R134769	Remove Suit Info		
L105_R136253	No Data Change	22-2434	
L105_R136395	Remove Judgment Date	25-0575-DCE	
L105_R137811	Remove Suit Info		
L105_R13801	Remove Suit Info		
L105_R13802	Remove Suit Info		
L105_R138382	No Data Change	23-0782	
L105_R13954	Remove Suit Info		
L105_R140477	Remove Suit Info		
L105_R141157	No Data Change	23-0782	
L105_R141891	Remove Suit Info		
L105_R143327	No Data Change	25-0708-DCD	
L105_R143343	Remove Suit Info		
L105_R144380	Remove Suit Info		
L105_R144395	No Data Change	25-0708-DCD	
L105_R144668	Remove Suit Info		
L105_R145737	Remove Suit Info		
L105_R14653	Remove Suit Info		
L105_R14678	Remove Suit Info		
L105_R147311	Remove Suit Info		
L105_R14763	No Data Change	21-0202	
L105_R14764	No Data Change	21-0202	
L105_R147861	No Data Change	24-2773	
L105_R148315	Remove Suit Info		
L105_R14861	No Data Change	21-2899	3/23/2023
L105_R14892	No Data Change	21-0940	
L105_R149923	Remove Suit Info		
L105_R151040	Remove Suit Info		
L105_R15128	Remove Suit Info		
L105_R15138	Remove Suit Info		
L105_R154875	Remove Suit Info		
L105_R15892	Remove Suit Info		
L105_R15893	Remove Suit Info		
L105_R15902	Remove Suit Info		
L105_R15959	Remove Suit Info		
L105_R15963	Remove Judgment Date	22-2664	
L105_R15979	Remove Suit Info		
L105_R160016	Remove Suit Info		
L105_R16054	Remove Suit Info		
L105_R16206	Remove Suit Info		
L105_R16515	Remove Suit Info		
L105_R16991	No Data Change	25-0455-DCD	
L105_R16993	Remove Suit Info		
L105_R17029	Remove Suit Info		
L105_R172912	Remove Suit Info		
L105_R172913	Remove Suit Info		
L105_R17346	Remove Suit Info		
L105_R17618	Remove Suit Info		
L105_R176652	Remove Suit Info		
L105_R17790	Remove Suit Info		
L105_R18813	Remove Suit Info		
L105_R19074	Remove Suit Info		
L105_R19377	No Data Change	24-2443	
L105_R20404	Remove Suit Info		
L105_R22076	Remove Suit Info		
L105_R22238	Remove Suit Info		
L105_R22239	Remove Suit Info		
L105_R22240	Remove Suit Info		
L105_R22967	No Data Change	24-0987	
L105_R23770	Remove Suit Info		
L105_R24319	Remove Suit Info		
L105_R24323	Remove Suit Info		
L105_R24357	Remove Suit Info		
L105_R24781	Remove Suit Info		
L105_R25536	Remove Suit Info		
L105_R25545	Remove Suit Info		
L105_R25644	Remove Suit Info		
L105_R26246	Remove Suit Info		
L105_R26321	No Data Change	23-2098	
L105_R26353	Previous Cause/Update Judgment	24-3059-DCD	4/23/2025
L105_R26448	Remove Suit Info		
L105_R26463	No Data Change	24-3061-DCE	
L105_R28185	Remove Suit Info		
L105_R28217	No Data Change	22-0679	5/23/2024
L105_R28930	No Data Change	25-0703-DCF	
L105_R28934	Remove Suit Info		
L105_R28956	No Data Change	21-2359	
L105_R29014	No Data Change	23-2094	
L105_R29029	No Data Change	20-1096	
L105_R29030	No Data Change	20-1096	
L105_R29035	Remove Suit Info		
L105_R29107	Remove Suit Info		
L105_R29108	Remove Suit Info		
L105_R29151	Remove Suit Info		
L105_R29152	Remove Suit Info		
L105_R29171	Remove Suit Info		
L105_R29221	Remove Suit Info		
L105_R29260	Remove Suit Info		
L105_R29293	Remove Suit Info		
L105_R29399	Remove Suit Info		
L105_R29468	No Data Change	25-0697-DCD	
L105_R29517	Remove Suit Info		
L105_R29561	No Data Change	25-0690-DCF	
L105_R29569	Remove Suit Info		
L105_R29583	Remove Suit Info		
L105_R30593	Remove Suit Info		
L105_R30647	Remove Suit Info		
L105_R30937	No Data Change	23-2341	
L105_R31265	Remove Suit Info		
L105_R31612	Remove Suit Info		
L105_R31672	Remove Suit Info		
L105_R31718	Remove Suit Info		
L105_R31723	Remove Suit Info		
L105_R31742	Remove Suit Info		
L105_R31771	Remove Suit Info		
L105_R31794	No Data Change	20-2611	
L105_R31806	Remove Suit Info		
L105_R31829	No Data Change	20-1360	9/27/2023
L105_R31897	Remove Suit Info		
L105_R31944	Remove Suit Info		
L105_R32027	Remove Suit Info		
L105_R32028	Remove Suit Info		
L105_R32218	Remove Suit Info		
L105_R32309	Remove Suit Info		
L105_R32873	Remove Suit Info		
L105_R32995	Remove Suit Info		
L105_R33016	Remove Suit Info		
L105_R33021	No Data Change	20-1168	
L105_R33076	Remove Suit Info		
L105_R33092	Remove Suit Info		
L105_R33507	No Data Change	18-0259	8/25/2021
L105_R33641	No Data Change	23-2101	
L105_R33642	Remove Suit Info		
L105_R33717	Remove Suit Info		
L105_R34759	Remove Suit Info		
L105_R35108	Remove Suit Info		
L105_R35117	Remove Suit Info		
L105_R35134	No Data Change	24-3338-DCF	
L105_R35322	Remove Suit Info		
L105_R35355	Remove Suit Info		
L105_R35972	No Data Change	21-0202	
L105_R36410	Remove Suit Info		
L105_R36429	Remove Suit Info		
L105_R36489	No Data Change	24-2288	
L105_R36490	No Data Change	24-2288	
L105_R36491	No Data Change	20-1291	4/19/2022
L105_R36579	Remove Suit Info		
L105_R36596	Remove Suit Info		
L105_R36626	Remove Suit Info		
L105_R36823	No Data Change	24-1668	3/12/2025
L105_R37161	Remove Suit Info		
L105_R37163	Remove Suit Info		
L105_R38167	Remove Suit Info		
L105_R38171	Remove Suit Info		
L105_R38176	Remove Suit Info		
L105_R38258	Remove Suit Info		
L105_R38263	Remove Suit Info		
L105_R38303	Remove Suit Info		
L105_R38364	Remove Suit Info		
L105_R38402	No Data Change	24-3056-DCC	3/12/2025
L105_R38416	Remove Suit Info		
L105_R38453	Remove Suit Info		
L105_R38686	Remove Suit Info		
L105_R38688	Remove Suit Info		
L105_R39181	Remove Suit Info		
L105_R39213	Remove Suit Info		
L105_R39229	Remove Suit Info		
L105_R39347	Remove Suit Info		
L105_R39404	Remove Suit Info		
L105_R40227	No Data Change	25-0348-DCE	
L105_R40283	No Data Change	24-3058-DCD	
L105_R40297	No Data Change	21-2354	7/3/2023
L105_R40301	Remove Suit Info		
L105_R40452	No Data Change	22-2662	
L105_R40472	No Data Change	16-1019	
L105_R40487	No Data Change	18-0260	4/11/2018
L105_R40488	Remove Suit Info		
L105_R40491	No Data Change	24-3053-DCF	
L105_R40609	Remove Suit Info		
L105_R40802	No Data Change	24-2771	
L105_R40828	No Data Change	15-2229	
L105_R41502	Remove Suit Info		
L105_R42568	Remove Suit Info		
L105_R42579	Remove Suit Info		
L105_R42617	Remove Suit Info		
L105_R42633	No Data Change	23-0099	
L105_R42635	Remove Suit Info		
L105_R42640	Remove Suit Info		
L105_R42854	Remove Suit Info		
L105_R43039	Remove Suit Info		
L105_R44059	No Data Change	24-3482-DCD	
L105_R44083	Remove Suit Info		
L105_R44084	Remove Suit Info		
L105_R44150	No Data Change	22-2672	
L105_R44152	No Data Change	24-1647	
L105_R44186	Remove Suit Info		
L105_R44240	Remove Suit Info		
L105_R44247	Remove Suit Info		
L105_R44250	Remove Suit Info		
L105_R44285	Remove Suit Info		
L105_R44360	Remove Suit Info		
L105_R45374	Remove Suit Info		
L105_R45443	No Data Change	22-1539	
L105_R45588	Remove Suit Info		
L105_R45622	Remove Suit Info		
L105_R46359	Remove Suit Info		
L105_R46404	No Data Change	22-0689	
L105_R46412	Remove Suit Info		
L105_R46414	Remove Suit Info		
L105_R46450	Remove Suit Info		
L105_R46493	No Data Change	23-2089	
L105_R47009	No Data Change	23-1157	8/23/2023
L105_R47020	Remove Suit Info		
L105_R47064	Remove Suit Info		
L105_R47075	Remove Suit Info		
L105_R47125	Remove Suit Info		
L105_R47138	Remove Suit Info		
L105_R47144	No Data Change	21-2339	
L105_R47410	Remove Suit Info		
L105_R49489	Remove Suit Info		
L105_R50392	No Data Change	23-0913	
L105_R50554	Remove Suit Info		
L105_R50845	Remove Suit Info		
L105_R51414	No Data Change	24-2774	
L105_R51723	Remove Suit Info		
L105_R52573	Remove Suit Info		
L105_R60732	Remove Suit Info		
L105_R60909	Remove Suit Info		
L105_R60912	Remove Suit Info		
L105_R62363	No Data Change	24-3054-DCA	
L105_R62449	No Data Change	19-1948	7/16/2021
L105_R62667	Remove Suit Info		
L105_R62891	Remove Suit Info		
L105_R62971	Remove Suit Info		
L105_R62975	Remove Suit Info		
L105_R62982	Remove Suit Info		
L105_R70344	Remove Suit Info		
L105_R71094	Remove Suit Info		
L105_R71494	Remove Suit Info		
L105_R71542	Remove Suit Info		
L105_R71727	Remove Suit Info		
L105_R72157	Remove Suit Info		
L105_R72158	No Data Change	25-0699-DCF	
L105_R72159	No Data Change	25-0699-DCF	
L105_R72170	Remove Suit Info		
L105_R72176	Remove Suit Info		
L105_R72189	Remove Suit Info		
L105_R72194	Remove Suit Info		
L105_R72200	Remove Suit Info		
L105_R72208	Remove Suit Info		
L105_R72214	No Data Change	25-0599-DCA	
L105_R72393	No Data Change	25-0576-DCF	
L105_R72394	Remove Suit Info		
L105_R85876	Remove Suit Info		
L105_R86363	Remove Suit Info		
L105_R86685	Remove Suit Info		
L105_R86871	Remove Suit Info		
L105_R87726	Remove Suit Info		
L105_R88069	Remove Suit Info		
L105_R88348	No Data Change	22-0518	6/6/2023
L105_R88444	Remove Suit Info		
L105_R88908	Remove Suit Info		
L105_R88909	Remove Suit Info		
L105_R89087	Remove Suit Info		
L105_R90422	No Data Change	22-1942	10/10/2024
L105_R91226	No Data Change	21-0203	
L105_R92676	Remove Suit Info		
L105_R92711	No Data Change	20-1169	
L105_R92713	Remove Suit Info		
L105_R92865	Remove Suit Info		
L105_R93506	Remove Suit Info		
L105_R94202	No Data Change	22-1947	
L105_R94838	Remove Suit Info		
L105_R94858	No Data Change	22-1947	
L105_R94950	No Data Change	24-3056-DCC	3/12/2025
L105_R95116	No Data Change	21-2338	2/17/2022
L105_R96032	Remove Suit Info		
L105_R97004	Remove Suit Info		
L105_R97297	Remove Suit Info		
L105_R97347	No Data Change	24-2286	
L105_R97358	Remove Suit Info		
L105_R97659	Remove Suit Info		
L105_R97742	Remove Suit Info		
L105_R97757	Remove Suit Info		
L105_R97762	Remove Suit Info		
L105_R97794	Remove Suit Info		
L105_R97801	Remove Suit Info		
L105_R98040	No Data Change	25-0697-DCD	
L105_R98137	Remove Suit Info		
L105_R98543	Remove Suit Info		
L105_R98552	Remove Suit Info		
L105_R98559	No Data Change	25-0700-DCE	
L105_R98886	No Data Change	22-1469	
L105_R98961	Remove Suit Info		
L105_R99874	Remove Suit Info		
L105_R99950	Remove Suit Info		
L105_R99958	Remove Suit Info		
L176S1_000000010856	No Data Change	TX22-04234	9/19/2024
L176S1_000000011280	Remove Suit Info		
L176S1_000000011308	Remove Suit Info		
L176S1_000000011331	Remove Suit Info		
L176S1_000000011337	Remove Suit Info		
L176S1_000000011338	Remove Suit Info		
L176S1_000000011372	Remove Suit Info		
L176S1_000000011472	Remove Suit Info		
L176S1_000000011543	Remove Suit Info		
L176S1_000000012532	Remove Suit Info		
L176S1_000000012555	Remove Suit Info		
L176S1_000000013085	Remove Suit Info		
L176S1_000000013383	Remove Suit Info		
L176S1_000000013444	Remove Suit Info		
L176S1_000000013514	Remove Suit Info		
L176S1_000000014146	Remove Suit Info		
L176S1_000000014153	No Data Change	TX24-04406	
L176S1_000000014169	Remove Suit Info		
L176S1_000000014179	Remove Suit Info		
L176S1_000000014335	No Data Change	TX22-04225	
L176S1_000000014804	Remove Suit Info		
L176S1_000000015006	No Data Change	TX21-04085	
L176S1_000000015007	Remove Suit Info		
L176S1_000000015011	Remove Suit Info		
L176S1_000000015159	Remove Suit Info		
L176S1_000000015211	No Data Change	TX24-04383	
L176S1_000000015447	Remove Suit Info		
L176S1_000000016017	Remove Suit Info		
L176S1_000000016060	No Data Change	TX24-04406	
L176S1_000000016466	Remove Suit Info		
L176S1_000000016751	Remove Suit Info		
L176S1_000000017104	Remove Suit Info		
L176S1_000000017182	Remove Suit Info		
L176S1_000000017320	Remove Suit Info		
L176S1_000000017321	Remove Suit Info		
L176S1_000000017322	Remove Suit Info		
L176S1_000000017598	Remove Suit Info		
L176S1_000000018217	Remove Suit Info		
L176S1_000000018335	Remove Suit Info		
L176S1_000000018971	Remove Suit Info		
L176S1_000000018972	Remove Suit Info		
L176S1_000000019131	Remove Suit Info		
L176S1_000000019150	Remove Suit Info		
L176S1_000000019165	Remove Suit Info		
L176S1_000000019774	Remove Suit Info		
L176S1_000000019882	Remove Suit Info		
L176S1_000000021092	Remove Suit Info		
L176S1_000000021112	Remove Suit Info		
L176S1_000000021126	No Data Change	TX24-04339	
L176S1_000000021151	Remove Suit Info		
L176S1_000000021227	Remove Suit Info		
L176S1_000000021297	No Data Change	TX24-04408	
L176S1_000000021314	Remove Suit Info		
L176S1_000000021360	Remove Suit Info		
L176S1_000000021397	Remove Suit Info		
L176S1_000000021412	Remove Suit Info		
L176S1_000000021716	Remove Suit Info		
L176S1_000000021953	No Data Change	T1403549	
L176S1_000000022060	Remove Suit Info		
L176S1_000000022165	Remove Suit Info		
L176S1_000000023117	Remove Suit Info		
L176S1_000000023167	Remove Suit Info		
L176S1_000000023214	Remove Suit Info		
L176S1_000000023217	Remove Suit Info		
L176S1_000000023289	Remove Suit Info		
L176S1_000000023308	Remove Suit Info		
L176S1_000000023327	Remove Suit Info		
L176S1_000000023352	Remove Suit Info		
L176S1_000000023399	Remove Suit Info		
L176S1_000000023411	Remove Suit Info		
L176S1_000000023441	Use Previous Values	TX24-04344	
L176S1_000000023461	Remove Suit Info		
L176S1_000000023915	Remove Suit Info		
L176S1_000000024515	Remove Suit Info		
L176S1_000000025249	Remove Suit Info		
L176S1_000000025828	Remove Suit Info		
L176S1_000000025998	Remove Suit Info		
L176S1_000000026092	Remove Suit Info		
L176S1_000000026870	Remove Suit Info		
L176S1_000000026871	Remove Suit Info		
L176S1_000000026872	Remove Suit Info		
L176S1_000000027014	Remove Suit Info		
L176S1_000000027015	Remove Suit Info		
L176S1_000000027153	Remove Suit Info		
L176S1_000000043789	Remove Suit Info		
L176S1_000000044234	Remove Suit Info		
L176S1_000000045304	Remove Suit Info		
L176S1_000000045655	Remove Suit Info		
L176S1_000000045710	No Data Change	3703-T	12/15/2016
L176S1_000000046467	Remove Suit Info		
L176S1_000000046775	Remove Suit Info		
L176S1_000000046776	No Data Change	TX22-04226	
L176S1_000000046802	No Data Change	TX25-04418	
L176S1_000000046906	No Data Change	T1703857	2/15/2018
L176S1_000000047042	Remove Suit Info		
L176S1_000000047227	Remove Suit Info		
L176S1_000000047252	No Data Change	T1803919	1/29/2021
L176S1_000000047318	Remove Suit Info		
L176S1_000000047518	No Data Change	TX24-04386	
L176S1_000000048052	No Data Change	TX24-04331	
L176S1_000000048433	Remove Suit Info		
L176S1_000000048667	Remove Suit Info		
L176S1_000000063211	Remove Suit Info		
L176S1_000000063233	Remove Suit Info		
L176S1_000000063242	No Data Change	TX21-04171	8/17/2023
L176S1_000000063529	Remove Suit Info		
L176S1_000000063640	Remove Suit Info		
L176S1_000000063733	No Data Change	TX21-04190	2/16/2023
L176S1_000000063806	No Data Change	TX21-04075	10/6/2022
L176S1_000000063810	No Data Change	TX20-04018	3/20/2025
L176S1_000000063824	Remove Suit Info		
L176S1_000000063920	Remove Suit Info		
L176S1_000000063926	Remove Suit Info		
L176S1_000000063936	Remove Suit Info		
L176S1_000000063989	Remove Suit Info		
L176S1_000000064116	Remove Suit Info		
L176S1_000000064162	Remove Suit Info		
L176S1_000000067390	No Data Change	TX25-04418	
L176S1_000000069125	Remove Suit Info		
L176S1_000000100064	Remove Suit Info		
L176S1_000000100453	Remove Suit Info		
L176S1_000000100454	Remove Suit Info		
L176S1_000000104161	Remove Suit Info		
L176S1_000000104210	Remove Suit Info		
L176S1_000000104299	Remove Suit Info		
L176S1_000000104309	Remove Suit Info		
L176S1_000000104372	Remove Suit Info		
L176S1_000000106023	Remove Suit Info		
L176S1_000000108310	Remove Suit Info		
L246_M385286	Remove Suit Info		
L246_M385375	No Data Change	24-0192-T395	5/12/2025
L246_M395975	Remove Suit Info		
L246_M396184	Remove Suit Info		
L246_M408575	Remove Suit Info		
L246_M408634	Remove Suit Info		
L246_M420214	No Data Change	22-0539-T480	6/1/2023
L246_M435242	Remove Suit Info		
L246_M435487	Remove Suit Info		
L246_M435498	Remove Suit Info		
L246_M435557	Remove Suit Info		
L246_M435562	Remove Suit Info		
L246_M435822	No Data Change	25-0075-T480	
L246_M435901	Remove Suit Info		
L246_M435904	Remove Suit Info		
L246_M435977	Remove Suit Info		
L246_M435996	No Data Change	24-0138-T425	7/9/2024
L246_M436003	Remove Suit Info		
L246_M436020	Remove Suit Info		
L246_M436102	Remove Suit Info		
L246_M436175	Remove Suit Info		
L246_M436201	Remove Suit Info		
L246_M436217	Remove Suit Info		
L246_P084237	Remove Suit Info		
L246_P084746	No Data Change	23-0125-T368	8/28/2023
L246_P084774	No Data Change	20-0566-T425	3/25/2021
L246_P309885	Remove Suit Info		
L246_P317011	Remove Suit Info		
L246_P318516	Remove Suit Info		
L246_P323067	Remove Suit Info		
L246_P345462	No Data Change	20-0568-T368	7/7/2022
L246_P348969	No Data Change	24-0674-T425	3/13/2025
L246_P382376	Remove Suit Info		
L246_P384576	Remove Suit Info		
L246_P394565	Remove Suit Info		
L246_P397431	Remove Suit Info		
L246_P397433	Remove Suit Info		
L246_P397435	Remove Suit Info		
L246_P397653	Remove Suit Info		
L246_P403459	Remove Suit Info		
L246_P403548	No Data Change	24-0529-T480	1/22/2025
L246_P405192	Remove Suit Info		
L246_P405197	Remove Suit Info		
L246_P405210	Remove Suit Info		
L246_P420804	Remove Suit Info		
L246_P421421	Remove Suit Info		
L246_P421422	Remove Suit Info		
L246_P422847	Remove Suit Info		
L246_P429711	Remove Suit Info		
L246_P435633	Remove Suit Info		
L246_P437065	Remove Suit Info		
L246_P437069	Remove Suit Info		
L246_P450035	Remove Suit Info		
L246_P450283	Remove Suit Info		
L246_P454149	Remove Suit Info		
L246_P459326	No Data Change	24-0246-T26	11/20/2024
L246_P459327	Remove Suit Info		
L246_P459366	Remove Suit Info		
L246_P459526	No Data Change	17-0795-T425	5/4/2018
L246_P460052	No Data Change	25-0107-T480	
L246_P460243	No Data Change	23-0723-T425	
L246_P460514	Remove Suit Info		
L246_P460516	Remove Suit Info		
L246_P460960	No Data Change	18-0205-T26	10/30/2018
L246_P461476	Remove Suit Info		
L246_P462399	Remove Suit Info		
L246_P462525	Remove Suit Info		
L246_P462898	Remove Suit Info		
L246_P463235	Remove Suit Info		
L246_P463293	Remove Suit Info		
L246_P463309	Remove Suit Info		
L246_P464901	Remove Suit Info		
L246_P465046	Remove Suit Info		
L246_P465171	No Data Change	18-0698-T368	11/25/2019
L246_P465176	Remove Suit Info		
L246_P465481	No Data Change	23-0228-T395	9/14/2023
L246_P465499	Use Previous Values	24-0181-T480	
L246_P465596	Remove Suit Info		
L246_P465680	No Data Change	21-0227-T368	10/14/2021
L246_P467020	Remove Suit Info		
L246_P467030	Remove Suit Info		
L246_P467204	Remove Suit Info		
L246_P467206	Remove Suit Info		
L246_P467227	No Data Change	25-0219-T480	
L246_P467525	Remove Suit Info		
L246_P467707	Remove Suit Info		
L246_P467904	Remove Suit Info		
L246_P468206	Remove Suit Info		
L246_P469003	No Data Change	20-0173-T395	9/18/2020
L246_P469388	Remove Suit Info		
L246_P469392	Remove Suit Info		
L246_P469453	Remove Suit Info		
L246_P469602	Remove Suit Info		
L246_P469726	Remove Suit Info		
L246_P469776	Remove Suit Info		
L246_P469786	Remove Suit Info		
L246_P469965	No Data Change	20-0047-T26	7/14/2020
L246_P470382	No Data Change	15-0267-T277	10/21/2015
L246_P470470	No Data Change	17-0664-T26	2/21/2018
L246_P470561	No Data Change	20-0173-T395	9/18/2020
L246_P470562	No Data Change	20-0173-T395	9/18/2020
L246_P471090	No Data Change	15-0160-T368	10/12/2015
L246_P471601	No Data Change	24-0534-T26	4/28/2025
L246_P471761	No Data Change	24-0269-T480	10/28/2024
L246_P471970	No Data Change	19-0015-T425	10/2/2019
L246_P471980	No Data Change	15-0210-T277	10/21/2015
L246_P472047	Remove Suit Info		
L246_P472125	Remove Suit Info		
L246_P472173	Remove Suit Info		
L246_P472179	Remove Suit Info		
L246_P472203	No Data Change	14-0652-T368	7/6/2015
L246_P472296	Remove Suit Info		
L246_P472360	Remove Suit Info		
L246_P472530	Remove Suit Info		
L246_P472534	No Data Change	20-0208-T368	1/26/2021
L246_P472550	No Data Change	19-0731-T425	11/9/2020
L246_P472639	Remove Suit Info		
L246_P472733	Remove Suit Info		
L246_P473249	No Data Change	20-0173-T395	9/18/2020
L246_P473250	No Data Change	20-0173-T395	9/18/2020
L246_P473738	Remove Suit Info		
L246_P473898	No Data Change	19-0719-T425	8/20/2020
L246_P473964	Remove Suit Info		
L246_P474008	No Data Change	16-0468-T368	4/10/2017
L246_P474429	No Data Change	20-0182-T425	8/20/2020
L246_P474622	No Data Change	18-0652-T425	3/18/2019
L246_P475283	Remove Suit Info		
L246_P475408	Use Previous Values	17-0756-T26	4/4/2018
L246_P476625	Remove Suit Info		
L246_P477032	Remove Suit Info		
L246_P477150	No Data Change	22-0072-T425	7/27/2022
L246_P477466	No Data Change	22-0047-T395	5/19/2022
L246_P477614	Remove Suit Info		
L246_P477656	Remove Suit Info		
L246_P477877	Remove Suit Info		
L246_P477931	Remove Suit Info		
L246_P477977	No Data Change	17-0258-T395	10/13/2017
L246_P478071	Remove Suit Info		
L246_P478090	Remove Suit Info		
L246_P478300	No Data Change	23-0196-T395	9/14/2023
L246_P478351	No Data Change	18-0178-T368	9/17/2018
L246_P478367	Remove Suit Info		
L246_P478402	No Data Change	24-0668-T368	3/3/2025
L246_P478510	No Data Change	22-0573-T26	2/23/2023
L246_P478530	No Data Change	17-0264-T26	8/29/2017
L246_P479206	No Data Change	23-0072-T425	4/3/2023
L246_P479264	Update Judgment Date	22-0092-T425	7/6/2022
L246_P479277	Remove Suit Info		
L246_P479349	Remove Suit Info		
L246_P479414	Remove Suit Info		
L246_P479574	Remove Suit Info		
L246_P479577	No Data Change	24-0513-T480	
L246_P479695	Remove Suit Info		
L246_P479867	No Data Change	22-0127-T395	9/21/2022
L246_P479886	No Data Change	20-0672-T368	6/17/2021
L246_P479907	Remove Suit Info		
L246_P480337	Remove Suit Info		
L246_P480340	Remove Suit Info		
L246_P480808	Remove Suit Info		
L246_P481002	Remove Suit Info		
L246_P481062	Remove Suit Info		
L246_P481276	No Data Change	22-0054-T368	7/7/2022
L246_P481386	Remove Suit Info		
L246_P481472	Remove Suit Info		
L246_P481607	No Data Change	19-0248-T26	2/19/2020
L246_P481652	No Data Change	24-0112-T395	8/27/2024
L246_P481682	Remove Suit Info		
L246_P481722	Remove Suit Info		
L246_P481724	No Data Change	18-0296-T425	10/15/2018
L246_P481731	Remove Suit Info		
L246_P482287	Remove Suit Info		
L246_P482399	No Data Change	19-0751-T425	3/2/2020
L246_P482476	No Data Change	23-0068-T395	8/23/2023
L246_P482529	Update Judgment Date	22-0023-T368	5/12/2022
L246_P482540	Remove Suit Info		
L246_P483281	Remove Suit Info		
L246_P483362	No Data Change	19-0227-T425	3/2/2020
L246_P483403	Remove Suit Info		
L246_P483450	No Data Change	25-0043-T480	
L246_P483488	No Data Change	20-0015-T26	9/16/2020
L246_P483520	No Data Change	18-0193-T26	9/20/2018
L246_P483601	Remove Suit Info		
L246_P483637	Update Judgment Date	23-0298-T480	8/24/2023
L246_P483915	No Data Change	25-0132-T425	
L246_P484050	Update Judgment Date	17-0244-T26	5/2/2018
L246_P484059	Remove Suit Info		
L246_P484106	Update Judgment Date	17-0365-T368	6/22/2020
L246_P484127	Remove Suit Info		
L246_P484304	Remove Suit Info		
L246_P484346	Remove Suit Info		
L246_P484357	No Data Change	22-0579-T480	1/11/2024
L246_P484406	No Data Change	21-0140-T395	8/10/2021
L246_P484509	Remove Suit Info		
L246_P484513	No Data Change	23-0092-T395	5/15/2023
L246_P484721	Remove Suit Info		
L246_P484878	No Data Change	21-0071-T425	9/20/2021
L246_P484919	Remove Suit Info		
L246_P485094	No Data Change	23-0318-T480	8/28/2024
L246_P485255	No Data Change	25-0060-T425	
L246_P485354	Remove Suit Info		
L246_P485381	Remove Suit Info		
L246_P485715	Remove Suit Info		
L246_P486294	Remove Judgment Date	25-0145-T425	
L246_P486517	Remove Suit Info		
L246_P486595	Update Judgment Date	24-0714-T425	1/8/2025
L246_P486616	Remove Suit Info		
L246_P486622	Remove Suit Info		
L246_P486625	Remove Suit Info		
L246_P486918	Remove Suit Info		
L246_P487062	No Data Change	25-0200-T26	
L246_P487144	Remove Suit Info		
L246_P487148	Update Judgment Date	25-0064-T26	4/28/2025
L246_P487150	Remove Suit Info		
L246_P487187	Remove Suit Info		
L246_P487218	Remove Suit Info		
L246_P487297	Update Judgment Date	21-0157-T26	8/12/2021
L246_P487425	Remove Suit Info		
L246_P487564	Remove Suit Info		
L246_P488558	No Data Change	25-0196-T425	
L246_P488729	No Data Change	24-0530-T425	12/18/2024
L246_P489111	Remove Suit Info		
L246_P489377	Remove Suit Info		
L246_P489546	Remove Suit Info		
L246_P489626	Remove Suit Info		
L246_P489890	Remove Suit Info		
L246_P490008	No Data Change	25-0166-T368	
L246_P490083	Remove Suit Info		
L246_P490292	Remove Suit Info		
L246_P490315	Update Judgment Date	21-0158-T395	8/10/2021
L246_P490426	No Data Change	24-0713-T480	
L246_P490472	Remove Suit Info		
L246_P490476	No Data Change	23-0256-T425	8/18/2023
L246_P490622	Remove Suit Info		
L246_P492132	Update Judgment Date	23-0561-T395	12/4/2023
L246_P492510	Update Judgment Date	21-0142-T26	7/15/2021
L246_P493304	No Data Change	24-0293-T480	8/28/2024
L246_P493308	Update Judgment Date	21-0162-T425	7/26/2021
L246_P493390	Remove Suit Info		
L246_P493434	No Data Change	24-0381-T480	
L246_P493461	Remove Suit Info		
L246_P493471	Remove Suit Info		
L246_P493597	No Data Change	23-0302-T480	10/23/2023
L246_P493630	No Data Change	24-0756-T368	
L246_P493649	Remove Suit Info		
L246_P493694	No Data Change	25-0218-T395	
L246_P495125	Remove Suit Info		
L246_P495411	Remove Suit Info		
L246_P495691	No Data Change	25-0167-T480	
L246_P495753	Remove Suit Info		
L246_P495755	Update Judgment Date	23-0321-T395	9/14/2023
L246_P495852	No Data Change	24-0838-T26	4/28/2025
L246_P495878	Remove Suit Info		
L246_P495996	Update Judgment Date	24-0184-T395	5/29/2024
L246_P496042	No Data Change	24-0369-T480	12/19/2024
L246_P496089	No Data Change	24-0677-T480	1/22/2025
L246_P496189	No Data Change	24-0858-T425	4/2/2025
L246_P496217	Remove Suit Info		
L246_P496239	No Data Change	25-0214-T368	
L246_P496363	Remove Suit Info		
L246_P496378	Remove Suit Info		
L246_P497099	No Data Change	23-0255-T26	8/24/2023
L246_P497888	No Data Change	24-0454-T26	3/5/2025
L246_P498078	No Data Change	25-0085-T395	
L246_P498713	No Data Change	24-0066-T425	7/25/2024
L246_P498723	Remove Suit Info		
L246_P499141	Remove Suit Info		
L246_P499142	Remove Suit Info		
L246_P499169	No Data Change	25-0192-T26	
L246_P499249	Update Judgment Date	23-0329-T395	8/23/2023
L246_P499315	No Data Change	25-0028-T425	4/2/2025
L246_P499485	No Data Change	24-0783-T425	
L246_P499520	Remove Suit Info		
L246_P499671	Remove Suit Info		
L246_P500011	No Data Change	25-0229-T395	
L246_P500082	Remove Suit Info		
L246_P501576	Remove Suit Info		
L246_P501737	No Data Change	24-0469-T480	2/24/2025
L246_P503142	No Data Change	24-0445-T480	11/6/2024
L246_P503406	Remove Suit Info		
L246_P503447	Remove Suit Info		
L246_P504098	Remove Suit Info		
L246_P504194	Remove Suit Info		
L246_P504887	No Data Change	25-0196-T425	
L246_P505433	Remove Suit Info		
L246_P505439	Remove Suit Info		
L246_P505996	No Data Change	24-0833-T480	4/3/2025
L246_P506297	No Data Change	25-0218-T395	
L246_P507038	Remove Suit Info		
L246_P507109	Remove Suit Info		
L246_P509216	Remove Suit Info		
L246_R002122	No Data Change	25-0185-T425	
L246_R002162	Remove Suit Info		
L246_R005752	Remove Suit Info		
L246_R005812	No Data Change	24-0809-T480	4/3/2025
L246_R006251	No Data Change	24-0193-T480	
L246_R006275	Remove Suit Info		
L246_R007180	Remove Suit Info		
L246_R007257	Remove Suit Info		
L246_R007278	Remove Suit Info		
L246_R007279	Remove Suit Info		
L246_R007281	Remove Suit Info		
L246_R007287	Remove Suit Info		
L246_R007294	Remove Suit Info		
L246_R007565	No Data Change	25-0035-T480	
L246_R007604	Remove Suit Info		
L246_R007626	Remove Suit Info		
L246_R007686	Remove Suit Info		
L246_R007695	Remove Suit Info		
L246_R007729	Remove Suit Info		
L246_R007739	Remove Suit Info		
L246_R007743	No Data Change	24-0266-T425	10/24/2024
L246_R007749	Remove Suit Info		
L246_R007752	Remove Suit Info		
L246_R007777	Remove Suit Info		
L246_R007784	No Data Change	24-0338-T425	12/18/2024
L246_R007933	Remove Suit Info		
L246_R007951	Remove Suit Info		
L246_R007954	No Data Change	24-0512-T395	
L246_R007975	Remove Suit Info		
L246_R007982	Remove Suit Info		
L246_R008004	Remove Suit Info		
L246_R008007	Remove Suit Info		
L246_R008051	Remove Suit Info		
L246_R008056	Remove Suit Info		
L246_R008058	Remove Suit Info		
L246_R008059	Remove Suit Info		
L246_R008071	Remove Suit Info		
L246_R008620	Remove Suit Info		
L246_R008661	No Data Change	24-0387-T395	
L246_R008693	Remove Suit Info		
L246_R009954	Remove Suit Info		
L246_R010127	No Data Change	24-0753-T480	
L246_R010319	Remove Suit Info		
L246_R010639	Remove Suit Info		
L246_R010890	Remove Suit Info		
L246_R010936	Remove Suit Info		
L246_R010984	Remove Suit Info		
L246_R011052	Remove Suit Info		
L246_R011678	Remove Suit Info		
L246_R011696	No Data Change	24-0015-T425	10/24/2024
L246_R011703	Remove Suit Info		
L246_R011725	Remove Suit Info		
L246_R012045	Remove Suit Info		
L246_R012116	Remove Suit Info		
L246_R012225	Remove Suit Info		
L246_R012379	Remove Suit Info		
L246_R012464	Remove Suit Info		
L246_R012467	Remove Suit Info		
L246_R012731	No Data Change	25-0180-T425	
L246_R012898	Remove Suit Info		
L246_R012911	Remove Suit Info		
L246_R012929	Remove Suit Info		
L246_R013189	No Data Change	25-0087-T480	
L246_R013193	Remove Suit Info		
L246_R013343	Remove Suit Info		
L246_R013630	Remove Suit Info		
L246_R013656	Remove Suit Info		
L246_R013658	Remove Suit Info		
L246_R013861	Remove Suit Info		
L246_R013889	Remove Suit Info		
L246_R014207	No Data Change	25-0186-T395	
L246_R014219	No Data Change	25-0187-T480	
L246_R014224	No Data Change	23-0528-T425	12/19/2023
L246_R014231	No Data Change	25-0157-T395	
L246_R014234	No Data Change	15-0523-T368	4/4/2016
L246_R014235	No Data Change	25-0157-T395	
L246_R014265	Remove Suit Info		
L246_R014273	Remove Suit Info		
L246_R014394	Remove Suit Info		
L246_R014893	Remove Suit Info		
L246_R015125	Remove Suit Info		
L246_R015147	Remove Suit Info		
L246_R015176	Remove Suit Info		
L246_R015202	No Data Change	25-0017-T425	
L246_R015281	Remove Suit Info		
L246_R015284	Remove Suit Info		
L246_R015303	Remove Suit Info		
L246_R015378	Remove Suit Info		
L246_R015412	No Data Change	25-0008-T26	4/28/2025
L246_R015417	Remove Suit Info		
L246_R015422	Remove Suit Info		
L246_R015430	No Data Change	24-0700-T368	
L246_R015431	No Data Change	24-0700-T368	
L246_R015432	No Data Change	24-0700-T368	
L246_R015453	Remove Suit Info		
L246_R015536	Remove Suit Info		
L246_R015555	Remove Suit Info		
L246_R015576	Remove Suit Info		
L246_R015580	No Data Change	25-0193-T425	
L246_R015601	No Data Change	25-0157-T395	
L246_R015602	No Data Change	25-0157-T395	
L246_R015605	Remove Suit Info		
L246_R015693	Remove Suit Info		
L246_R015694	Remove Suit Info		
L246_R015715	Remove Suit Info		
L246_R015728	No Data Change	24-0634-T425	
L246_R015729	No Data Change	24-0634-T425	
L246_R015758	Remove Suit Info		
L246_R015767	Remove Suit Info		
L246_R015796	No Data Change	25-0008-T26	4/28/2025
L246_R015797	Remove Suit Info		
L246_R015852	Remove Suit Info		
L246_R016357	Update Judgment Date	20-0530-T425	7/25/2024
L246_R016368	Remove Suit Info		
L246_R016374	Remove Suit Info		
L246_R016376	Remove Suit Info		
L246_R016491	Remove Suit Info		
L246_R016509	Remove Suit Info		
L246_R016533	Remove Suit Info		
L246_R016585	Remove Suit Info		
L246_R016599	No Data Change	25-0099-T480	
L246_R016603	Remove Suit Info		
L246_R016628	Remove Suit Info		
L246_R016787	Remove Suit Info		
L246_R016919	Remove Suit Info		
L246_R017021	Remove Suit Info		
L246_R017129	Remove Suit Info		
L246_R017200	No Data Change	24-0705-T480	4/3/2025
L246_R017339	Remove Suit Info		
L246_R017380	Remove Suit Info		
L246_R017386	No Data Change	25-0157-T395	
L246_R017715	Remove Suit Info		
L246_R018220	Remove Suit Info		
L246_R018247	Remove Suit Info		
L246_R018251	Remove Suit Info		
L246_R018338	Remove Suit Info		
L246_R018371	No Data Change	17-0713-T368	4/9/2018
L246_R018382	Remove Suit Info		
L246_R018420	Remove Suit Info		
L246_R018429	Remove Suit Info		
L246_R018452	No Data Change	25-0004-T425	
L246_R018549	Remove Suit Info		
L246_R018981	Remove Suit Info		
L246_R018984	Remove Suit Info		
L246_R018999	Remove Suit Info		
L246_R019040	Remove Suit Info		
L246_R019305	Remove Suit Info		
L246_R019386	Remove Suit Info		
L246_R019598	Remove Suit Info		
L246_R019821	Remove Suit Info		
L246_R019841	No Data Change	23-0729-T395	
L246_R019842	Remove Suit Info		
L246_R020821	Remove Suit Info		
L246_R021010	Remove Suit Info		
L246_R021243	Remove Suit Info		
L246_R021322	Remove Suit Info		
L246_R021394	No Data Change	24-0173-T480	
L246_R021498	Remove Suit Info		
L246_R021961	No Data Change	24-0514-T425	3/13/2025
L246_R021968	No Data Change	24-0664-T395	
L246_R022419	Remove Suit Info		
L246_R022514	Remove Suit Info		
L246_R022546	Remove Suit Info		
L246_R022791	Remove Suit Info		
L246_R023021	Remove Suit Info		
L246_R023024	Remove Suit Info		
L246_R023285	Remove Suit Info		
L246_R023310	Remove Suit Info		
L246_R023412	No Data Change	25-0088-T26	
L246_R023819	Remove Suit Info		
L246_R023915	Remove Suit Info		
L246_R023924	Remove Suit Info		
L246_R024174	Remove Suit Info		
L246_R024339	Remove Suit Info		
L246_R024418	No Data Change	25-0194-T395	
L246_R024469	Remove Suit Info		
L246_R024536	Remove Suit Info		
L246_R024565	Remove Suit Info		
L246_R033651	Remove Suit Info		
L246_R034018	Remove Suit Info		
L246_R034104	Remove Suit Info		
L246_R034210	Remove Suit Info		
L246_R034735	Remove Suit Info		
L246_R034819	No Data Change	23-0598-T480	
L246_R035511	Remove Suit Info		
L246_R035541	Remove Suit Info		
L246_R035577	Remove Suit Info		
L246_R036118	Remove Suit Info		
L246_R036215	Remove Suit Info		
L246_R036216	Remove Suit Info		
L246_R036218	Remove Suit Info		
L246_R036219	Remove Suit Info		
L246_R036220	Remove Suit Info		
L246_R036221	Remove Suit Info		
L246_R036378	Remove Suit Info		
L246_R036642	Remove Suit Info		
L246_R036846	Remove Suit Info		
L246_R037601	Remove Suit Info		
L246_R037839	Remove Suit Info		
L246_R037869	Remove Suit Info		
L246_R038204	Remove Suit Info		
L246_R041441	Remove Suit Info		
L246_R041596	No Data Change	19-0670-T395	2/21/2020
L246_R042005	Remove Suit Info		
L246_R042158	Remove Suit Info		
L246_R042282	No Data Change	24-0506-T425	12/18/2024
L246_R042785	Remove Suit Info		
L246_R043340	No Data Change	24-0657-T480	2/24/2025
L246_R043381	Remove Suit Info		
L246_R043537	Remove Suit Info		
L246_R043545	No Data Change	25-0117-T395	
L246_R043548	Remove Suit Info		
L246_R044176	Remove Suit Info		
L246_R044799	Remove Suit Info		
L246_R044815	Remove Suit Info		
L246_R044817	Remove Suit Info		
L246_R045998	Remove Suit Info		
L246_R046125	No Data Change	24-0632-T395	3/26/2025
L246_R047627	Remove Suit Info		
L246_R047673	Remove Suit Info		
L246_R047711	Remove Suit Info		
L246_R047727	Remove Suit Info		
L246_R047752	No Data Change	21-0528-T395	3/8/2022
L246_R047821	Remove Suit Info		
L246_R049617	Remove Suit Info		
L246_R051452	Remove Suit Info		
L246_R051590	Remove Suit Info		
L246_R054985	Remove Suit Info		
L246_R055657	Remove Suit Info		
L246_R056430	Remove Suit Info		
L246_R058945	Remove Suit Info		
L246_R060304	Remove Suit Info		
L246_R060505	Remove Suit Info		
L246_R060577	Remove Suit Info		
L246_R060794	Remove Suit Info		
L246_R062593	Remove Suit Info		
L246_R063252	Remove Suit Info		
L246_R063887	Remove Suit Info		
L246_R064440	Remove Suit Info		
L246_R064902	Remove Suit Info		
L246_R065222	Remove Suit Info		
L246_R065359	Remove Suit Info		
L246_R065815	Remove Suit Info		
L246_R066736	Remove Suit Info		
L246_R066865	Remove Suit Info		
L246_R067048	Remove Suit Info		
L246_R067387	Remove Suit Info		
L246_R068887	Remove Suit Info		
L246_R071415	Remove Suit Info		
L246_R071519	Remove Suit Info		
L246_R074274	Remove Suit Info		
L246_R074982	No Data Change	24-0316-T368	1/9/2025
L246_R075091	Remove Suit Info		
L246_R075395	Remove Suit Info		
L246_R075565	Remove Suit Info		
L246_R075584	No Data Change	25-0168-T26	
L246_R076212	Remove Suit Info		
L246_R078181	Remove Suit Info		
L246_R080518	No Data Change	24-0610-T425	1/8/2025
L246_R080925	Remove Suit Info		
L246_R082316	Remove Suit Info		
L246_R082602	Remove Suit Info		
L246_R082700	Remove Suit Info		
L246_R082893	Remove Suit Info		
L246_R085914	Remove Suit Info		
L246_R086914	Remove Suit Info		
L246_R091240	Remove Suit Info		
L246_R092072	No Data Change	25-0162-T395	
L246_R092606	Remove Suit Info		
L246_R094051	Remove Suit Info		
L246_R094304	Remove Suit Info		
L246_R095934	Remove Suit Info		
L246_R096831	No Data Change	13-0138-T368	10/7/2013
L246_R097072	Remove Suit Info		
L246_R097618	No Data Change	24-0165-T480	8/28/2024
L246_R097663	No Data Change	22-0399-T395	
L246_R097773	Remove Suit Info		
L246_R097833	Remove Suit Info		
L246_R098761	Remove Suit Info		
L246_R099245	No Data Change	24-0254-T26	3/5/2025
L246_R099478	Remove Suit Info		
L246_R099479	Remove Suit Info		
L246_R099517	Remove Suit Info		
L246_R108750	Remove Suit Info		
L246_R300122	No Data Change	25-0007-T480	
L246_R301451	Remove Suit Info		
L246_R301925	No Data Change	24-0692-T368	
L246_R305462	Remove Suit Info		
L246_R305984	Remove Suit Info		
L246_R309099	Remove Suit Info		
L246_R310687	Remove Suit Info		
L246_R311277	No Data Change	25-0008-T26	4/28/2025
L246_R311451	Remove Suit Info		
L246_R313929	Remove Suit Info		
L246_R314098	Remove Suit Info		
L246_R315243	Remove Suit Info		
L246_R319178	Remove Suit Info		
L246_R319763	Remove Suit Info		
L246_R321601	Remove Suit Info		
L246_R321602	No Data Change	25-0044-T425	
L246_R324066	Remove Suit Info		
L246_R324373	Remove Suit Info		
L246_R325052	No Data Change	23-0703-T26	3/5/2025
L246_R325490	Remove Suit Info		
L246_R325491	Remove Suit Info		
L246_R327623	Remove Suit Info		
L246_R331567	Remove Suit Info		
L246_R331906	Remove Suit Info		
L246_R333859	Remove Suit Info		
L246_R336381	Remove Suit Info		
L246_R336592	Remove Suit Info		
L246_R338650	Remove Suit Info		
L246_R339536	Remove Suit Info		
L246_R339538	Remove Suit Info		
L246_R339564	Remove Suit Info		
L246_R339566	Remove Suit Info		
L246_R339572	Remove Suit Info		
L246_R340626	Remove Suit Info		
L246_R340714	Remove Suit Info		
L246_R340720	Remove Suit Info		
L246_R344512	Remove Suit Info		
L246_R346334	Remove Suit Info		
L246_R346335	Remove Suit Info		
L246_R346921	No Data Change	24-0765-T480	2/24/2025
L246_R356796	Remove Suit Info		
L246_R356797	Remove Suit Info		
L246_R359906	Remove Suit Info		
L246_R360342	Remove Suit Info		
L246_R360682	Remove Suit Info		
L246_R361334	No Data Change	25-0009-T425	
L246_R362475	Remove Suit Info		
L246_R363898	Remove Suit Info		
L246_R365438	No Data Change	24-0860-T368	
L246_R365759	Remove Suit Info		
L246_R367657	No Data Change	21-0155-T395	2/24/2022
L246_R367662	Remove Suit Info		
L246_R367685	Remove Suit Info		
L246_R368396	Remove Suit Info		
L246_R368411	Remove Suit Info		
L246_R368414	No Data Change	25-0045-T395	
L246_R368423	No Data Change	24-0749-T480	
L246_R368429	Remove Suit Info		
L246_R368444	No Data Change	24-0744-T395	3/26/2025
L246_R371174	Remove Suit Info		
L246_R372574	No Data Change	24-0315-T395	
L246_R373837	Remove Suit Info		
L246_R375595	Remove Suit Info		
L246_R378832	Remove Suit Info		
L246_R379998	Remove Suit Info		
L246_R381193	Remove Suit Info		
L246_R382991	Remove Suit Info		
L246_R383025	Remove Suit Info		
L246_R384874	Remove Suit Info		
L246_R387809	Remove Suit Info		
L246_R388044	No Data Change	14-0752-T368	3/26/2015
L246_R388727	No Data Change	24-0747-T395	
L246_R388997	No Data Change	25-0038-T368	
L246_R389012	No Data Change	25-0021-T395	
L246_R389013	Remove Suit Info		
L246_R389041	Remove Suit Info		
L246_R389042	Remove Suit Info		
L246_R389167	Remove Suit Info		
L246_R389297	Remove Suit Info		
L246_R392242	Remove Suit Info		
L246_R393576	Remove Suit Info		
L246_R393714	Remove Suit Info		
L246_R393962	Remove Suit Info		
L246_R394089	No Data Change	24-0194-T425	
L246_R394851	Remove Suit Info		
L246_R394852	Remove Suit Info		
L246_R394853	Remove Suit Info		
L246_R394854	Remove Suit Info		
L246_R395231	No Data Change	24-0030-T26	
L246_R395265	Remove Suit Info		
L246_R395402	Remove Suit Info		
L246_R395661	Remove Suit Info		
L246_R396219	Remove Suit Info		
L246_R396535	Remove Suit Info		
L246_R400373	Remove Suit Info		
L246_R401500	Use Previous Values	23-0599-T26	1/25/2024
L246_R402068	Remove Suit Info		
L246_R403863	Remove Suit Info		
L246_R404010	Remove Suit Info		
L246_R407448	Remove Suit Info		
L246_R408761	Remove Suit Info		
L246_R410749	No Data Change	24-0336-T395	9/30/2024
L246_R417458	Remove Suit Info		
L246_R419767	No Data Change	24-0668-T368	3/3/2025
L246_R422434	Remove Suit Info		
L246_R423290	No Data Change	24-0582-T26	2/19/2025
L246_R424271	Remove Suit Info		
L246_R425726	No Data Change	15-0595-T368	4/4/2016
L246_R425733	No Data Change	15-0595-T368	4/4/2016
L246_R425809	Remove Suit Info		
L246_R425817	Remove Suit Info		
L246_R426399	Remove Suit Info		
L246_R428058	Remove Suit Info		
L246_R428059	Remove Suit Info		
L246_R430930	Remove Suit Info		
L246_R436845	Remove Suit Info		
L246_R437418	Remove Suit Info		
L246_R440012	No Data Change	25-0011-T480	
L246_R440057	Remove Suit Info		
L246_R440237	Remove Suit Info		
L246_R442666	Remove Suit Info		
L246_R448745	Remove Suit Info		
L246_R448942	Remove Suit Info		
L246_R449450	Remove Suit Info		
L246_R451449	No Data Change	23-0117-T368	9/21/2023
L246_R453359	Remove Suit Info		
L246_R456346	Remove Suit Info		
L246_R457781	Remove Suit Info		
L246_R462309	Remove Suit Info		
L246_R463018	Remove Suit Info		
L246_R464139	No Data Change	24-0026-T425	10/24/2024
L246_R468314	Remove Suit Info		
L246_R468392	Remove Suit Info		
L246_R468393	Remove Suit Info		
L246_R468594	Remove Suit Info		
L246_R468617	Remove Suit Info		
L246_R468810	Remove Suit Info		
L246_R470428	Remove Suit Info		
L246_R472666	No Data Change	22-0435-T395	3/26/2025
L246_R472768	Remove Suit Info		
L246_R473437	Remove Suit Info		
L246_R473505	Remove Suit Info		
L246_R473697	No Data Change	25-0095-T480	
L246_R474526	No Data Change	25-0078-T368	
L246_R474639	Remove Suit Info		
L246_R474758	Remove Suit Info		
L246_R476204	Remove Suit Info		
L246_R476768	No Data Change	15-0337-T368	9/19/2016
L246_R482391	Remove Suit Info		
L246_R482455	No Data Change	23-0413-T368	11/30/2023
L246_R484735	Remove Suit Info		
L246_R485351	Remove Suit Info		
L246_R492130	No Data Change	25-0152-T26	
L246_R493737	No Data Change	25-0007-T480	
L246_R497341	No Data Change	24-0554-T425	
L246_R500306	Remove Suit Info		
L246_R500722	Remove Suit Info		
L246_R500776	Remove Suit Info		
L246_R501789	Remove Suit Info		
L246_R502998	No Data Change	24-0322-T425	
L246_R503264	Remove Suit Info		
L246_R503951	Remove Suit Info		
L246_R504611	Remove Suit Info		
L246_R507003	Remove Suit Info		
L246_R508727	No Data Change	24-0754-T425	
L246_R508734	Remove Suit Info		
L246_R508909	No Data Change	25-0038-T368	
L246_R509215	Remove Suit Info		
L246_R509229	Remove Suit Info		
L246_R509650	No Data Change	24-0794-T425	4/2/2025
L246_R509712	Remove Suit Info		
L246_R510491	Remove Suit Info		
L246_R510634	No Data Change	17-0437-T368	5/31/2018
L246_R513007	Remove Suit Info		
L246_R514212	Remove Suit Info		
L246_R514277	Remove Suit Info		
L246_R515059	Remove Suit Info		
L246_R515418	Remove Suit Info		
L246_R517370	Remove Suit Info		
L246_R519109	Remove Suit Info		
L246_R522976	Remove Suit Info		
L246_R524812	Remove Suit Info		
L246_R526196	No Data Change	25-0187-T480	
L246_R529119	No Data Change	25-0161-T425	
L246_R533935	Remove Suit Info		
L246_R534908	No Data Change	24-0036-T368	5/16/2024
L246_R534961	Remove Suit Info		
L246_R534974	No Data Change	25-0103-T480	
L246_R536784	Remove Suit Info		
L246_R537669	Remove Suit Info		
L246_R538879	Remove Suit Info		
L246_R539297	No Data Change	25-0155-T480	
L246_R539875	Remove Suit Info		
L246_R542778	Remove Suit Info		
L246_R549449	Remove Suit Info		
L246_R549572	Remove Suit Info		
L246_R550629	No Data Change	24-0533-T480	
L246_R551797	Remove Suit Info		
L246_R551869	No Data Change	24-0533-T480	
L246_R553014	Remove Suit Info		
L246_R553081	Remove Suit Info		
L246_R557879	Remove Suit Info		
L246_R560834	No Data Change	24-0750-T26	
L246_R564040	Remove Suit Info		
L246_R565304	Remove Suit Info		
L246_R566277	Remove Suit Info		
L246_R571630	Remove Suit Info		
L246_R573038	No Data Change	24-0506-T425	12/18/2024
L246_R574078	Remove Suit Info		
L246_R574084	Remove Suit Info		
L246_R577415	Remove Suit Info		
L246_R578295	Remove Suit Info		
L246_R579897	Remove Suit Info		
L246_R584857	Remove Suit Info		
L246_R593130	No Data Change	24-0767-T425	
L246_R601880	Remove Suit Info		
L246_R602871	Remove Suit Info		
L246_R612022	Remove Suit Info		
L246_R613333	Remove Suit Info		
L246_R619681	Remove Suit Info		
L246_R619682	Remove Suit Info		
L246_R620369	No Data Change	24-0695-T425	4/2/2025
L246_R641882	Remove Suit Info		";
    }
}