using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Tests.Core.Service.eFileTexas.MessageHandlers
{
    [TestFixture]
    public class TryFetchEnvelopeFromUsLegalProTests
    {
        [Test][Retry(2)]
        public void Given_file_name_without_separators__should_return_the_id()
        {
            const string input = "YDWQZGPet204427266.pdf";
            var result = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(input);
            result.ShouldBeEqualTo("204427266");
        }

        [Test][Retry(2)]
        public void Given_file_name_with_dot_separators__should_return_the_id()
        {
            const string input = "YDWQZG.Pet.204427266.pdf";
            var result = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(input);
            result.ShouldBeEqualTo("204427266");
        }

        [Test][Retry(2)]
        public void Given_file_name_with_dot_separators_and_cause_number__should_return_the_id()
        {
            const string input = "23-09-24938-CVR.MiscMtn.203155969.pdf";
            var result = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(input);
            result.ShouldBeEqualTo("203155969");
        }

        [Test][Retry(2)]
        public void Given_file_name_with_default_separators__should_return_the_id()
        {
            var input = "YDWQZG"+ ConvertCaseToCivilCaseFiling.DocumentFileNameSeparator + "Pet"+ ConvertCaseToCivilCaseFiling.DocumentFileNameSeparator + "204427266.pdf";
            var result = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(input);
            result.ShouldBeEqualTo("204427266");
        }

        [Test][Retry(2)]
        public void Given_file_name_with_underscore_separators__should_return_the_id()
        {
            const string input = "YDWQZG_Pet_204427266.pdf";
            var result = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(input);
            result.ShouldBeEqualTo("204427266");
        }

        [Test][Retry(2)]
        public void Given_any_existing_document_type_code_and_no_separators__should_return_the_id()
        {
            foreach (var documentTypeCode in DocumentTypeCodes.Split(new []{'\r', '\n'}, StringSplitOptions.RemoveEmptyEntries))
            {
                var input = $"YDWQZG{documentTypeCode}204427266.pdf";
                var result = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(input);
                result.ShouldBeEqualTo("204427266", "failed with document type code: "+documentTypeCode+" result = "+result);
            }
        }

        private const string DocumentTypeCodes = @"Cit
CBP
CBPub
CCIS
Pet
Intv
106Mot
NOTCCNA
NOTCC
NOTNA
NOT
mtndismiss
PPTWDis
DWOP
MTDCD
nonsuit
PARMTD
PARNS
AJ
ALANS
CTA
JDGCC
JDG
ALORD
ORDALFEE
SOE
JDGTN
DISC
disclosure
TWMAPP
TWMAFF
TWMNOO
TWMORD
TWPAPP
TWPAFF
TWPORD
TWPWAR
TWPNOL
TWPNOS
AEC
CORR
DBTFLG
MTD
NOF
OBJPLEA
SALEOBJ
POC
plan
ANS
sale
TITLE
FILE
OTHER
SchOrd
DisOrdPD
DisOrdCD
1Amd
PDORD
SOSCert
106Aff
106Ord
CBPAff
CBPubAff
SRC
CertLKA
AffMS
GD
ProSe
SaleOrder
ReqService
MtnVac
OrdVac
MtnAdLit
2Amd
3Amd
4Amd
MtnRtn
CLJudg
MtnSumJudg
SumJudg
CLOrder
Misc
MtnDist
OrdDist
MtnDisb
OrdDisb
ExFundDisc
ExFundResp
MtnSAJ
reljudg
OrdRet
MtnCons
OrdCons
ROS
PubAffSale
MiscMtn
MiscOrd
ATT
Att
Writ
LPRls
CitRtnSvd
CitRtnUnsv
PtRls
SOrder
OBJPLAN
Amend";
    }
}
