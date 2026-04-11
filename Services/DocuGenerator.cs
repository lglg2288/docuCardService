using docuServiceCards.Models;
using Xceed.Document.NET;
using Xceed.Words.NET;
using Microsoft.AspNetCore.Mvc;

namespace docuServiceCards.Services
{
    public class DocuGenerator
    {
        public async Task<byte[]> GenerateF1(DocuData docuData)
        {
            using var Tdoc = await Task.Run(() => DocX.Load(@"Templates/F1.docx"));

            for (var i = 0; i < 4 && i < docuData.Year.Length; i++)
                Tdoc.ReplaceText($"{{y{i}}}", docuData.Year[i].ToString());

            for (var i = 0; i < 17 && i < docuData.CriminalCaseNumber.Length; i++)
                Tdoc.ReplaceText($"{{ccn{i}}}", docuData.CriminalCaseNumber[i].ToString());

            string mrn = docuData.MessageRegistrationNumber.Length > 5 ?
                docuData.MessageRegistrationNumber.Substring(0, 5) :
                addSpaces(docuData.MessageRegistrationNumber, 5 - docuData.MessageRegistrationNumber.Length, insrtBefore: true);

            for (var i = 0; i < 5 && i < mrn.Length; i++)
                Tdoc.ReplaceText($"{{mrn{i}}}", mrn[4 - i].ToString());




            for (var i = 0; i < 4; i++)
                Tdoc.ReplaceText($"{{ymrd{i}}}", docuData.MessageRegistrationDate.Year.ToString()[i].ToString());

            string mmrd = docuData.MessageRegistrationDate.Month.ToString();
            mmrd = mmrd.Length < 2 ? "0" + mmrd : mmrd;

            for (var i = 0; i < 2; i++)
                Tdoc.ReplaceText($"{{mmrd{i}}}", mmrd[i].ToString());

            string dmrd = docuData.MessageRegistrationDate.Day.ToString();
            dmrd = dmrd.Length < 2 ? "0" + dmrd : dmrd;

            for (var i = 0; i < 2; i++)
                Tdoc.ReplaceText($"{{dmrd{i}}}", dmrd[i].ToString());




            string art = docuData.Article.Length > 3 ?
                docuData.Article.Substring(0, 3) :
                addSpaces(docuData.Article, 3 - docuData.Article.Length, insrtBefore: true);
            for (var i = 0; i < 3; i++)
                Tdoc.ReplaceText($"{{art{i}}}", art[i].ToString());


            string prt = docuData.Part.Length > 3 ?
                docuData.Part.Substring(0, 3) :
                addSpaces(docuData.Part, 3 - docuData.Part.Length, insrtBefore: true);
            for (var i = 0; i < 3; i++)
                Tdoc.ReplaceText($"{{prt{i}}}", prt[i].ToString());


            string point = docuData.Point.Length > 10 ?
                docuData.Point.Substring(0, 10) :
                addSpaces(docuData.Point, 10 - docuData.Point.Length, insrtBefore: true);
            for (var i = 0; i < 10; i++)
                Tdoc.ReplaceText($"{{point{i}}}", point[i].ToString());


            //fill date init fields
            {
                for (var i = 0; i < 4; i++)
                    Tdoc.ReplaceText($"{{diy{i}}}", docuData.DateInit.Value.Year.ToString()[i].ToString());

                string dim = docuData.DateInit.Value.Month.ToString();
                dim = dim.Length < 2 ? "0" + dim : dim;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{dim{i}}}", dim[i].ToString());

                string did = docuData.DateInit.Value.Day.ToString();
                did = did.Length < 2 ? "0" + did : did;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{did{i}}}", did[i].ToString());
            }


            Tdoc.ReplaceText("{category}", docuData.Category.ToString());
            Tdoc.ReplaceText("{dmg}", docuData.DamageTotal.HasValue ? docuData.DamageTotal.Value.ToString() : "-");


            string dir = docuData.Direction.Length > 2 ?
             docuData.Direction.Substring(0, 2) :
             addSpaces(docuData.Direction, 2 - docuData.Direction.Length, insrtBefore: true);
            for (var i = 0; i < 2; i++)
                Tdoc.ReplaceText($"{{dir{i}}}", dir[i].ToString());

            string loc = docuData.CrimeLocation ?? "";
            loc = loc.Length > 6 ? loc.Substring(0, 6) : addSpaces(loc, 6 - loc.Length);
            for (var i = 0; i < 6; i++)
                Tdoc.ReplaceText($"{{loc{i}}}", loc[i].ToString());

            string okato = docuData.CrimeLocationOkato ?? "";
            okato = okato.Length > 11 ? okato.Substring(0, 11) : addSpaces(okato, 11 - okato.Length);
            for (var i = 0; i < 11; i++)
                Tdoc.ReplaceText($"{{okato{i}}}", okato[i].ToString());

            string addChar = docuData.AdditionalCharacteristics ?? "";
            addChar = addChar.Length > 21 ? addChar.Substring(0, 21) : addSpaces(addChar, 21 - addChar.Length);
            for (var i = 0; i < 21; i++)
                Tdoc.ReplaceText($"{{ac{i}}}", addChar[i].ToString());

            string det = docuData.DetectionService ?? "";
            det = det.Length > 8 ? det.Substring(0, 8) : addSpaces(det, 8 - det.Length);
            for (var i = 0; i < 8; i++)
                Tdoc.ReplaceText($"{{det{i}}}", det[i].ToString());

            string ss = docuData.VictimSocialStatus ?? "";
            ss = ss.Length > 4 ? ss.Substring(0, 4) : addSpaces(ss, 4 - ss.Length);
            for (var i = 0; i < 4; i++)
                Tdoc.ReplaceText($"{{ss{i}}}", ss[i].ToString());

            string op = docuData.VictimOfficialPosition ?? "";
            op = op.Length > 6 ? op.Substring(0, 6) : addSpaces(op, 6 - op.Length);
            for (var i = 0; i < 6; i++)
                Tdoc.ReplaceText($"{{op{i}}}", op[i].ToString());

            string cm = docuData.CrimeMethod ?? "";
            cm = cm.Length > 18 ? cm.Substring(0, 18) : addSpaces(cm, 18 - cm.Length);
            for (var i = 0; i < 18; i++)
                Tdoc.ReplaceText($"{{cm{i}}}", cm[i].ToString());

            var memoryStream = new MemoryStream();
            await Task.Run(() => Tdoc.SaveAs(memoryStream));
            memoryStream.Position = 0;

            return memoryStream.ToArray();
        }

        public async Task<byte[]> GenerateF2(DocuData docuData)
        {
            using var Tdoc = await Task.Run(() => DocX.Load(@"Templates/F2.docx"));

            for (var i = 0; i < 4; i++)
                Tdoc.ReplaceText($"{{y{i}}}", docuData.Year[i].ToString());

            for (var i = 0; i < 17 && i < docuData.CriminalCaseNumber.Length; i++)
                Tdoc.ReplaceText($"{{ccn{i}}}", docuData.CriminalCaseNumber[i].ToString());

            //fill date init fields
            {
                for (var i = 0; i < 4; i++)
                    Tdoc.ReplaceText($"{{diy{i}}}", docuData.DateInit.Value.Year.ToString()[i].ToString());

                string dim = docuData.DateInit.Value.Month.ToString();
                dim = dim.Length < 2 ? "0" + dim : dim;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{dim{i}}}", dim[i].ToString());

                string did = docuData.DateInit.Value.Day.ToString();
                did = did.Length < 2 ? "0" + did : did;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{did{i}}}", did[i].ToString());
            }
            //fill date crime fields
            {
                for (var i = 0; i < 4; i++)
                    Tdoc.ReplaceText($"{{dcy{i}}}", docuData.DateCrime.Value.Year.ToString()[i].ToString());

                string dcm = docuData.DateCrime.Value.Month.ToString();
                dcm = dcm.Length < 2 ? "0" + dcm : dcm;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{dcm{i}}}", dcm[i].ToString());

                string dcd = docuData.DateCrime.Value.Day.ToString();
                dcd = dcd.Length < 2 ? "0" + dcd : dcd;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{dcd{i}}}", dcd[i].ToString());
            }


            string art = docuData.Article.Length > 3 ?
                         docuData.Article.Substring(0, 3) :
                         addSpaces(docuData.Article, 3 - docuData.Article.Length, insrtBefore: true);
            for (var i = 0; i < 3; i++)
                Tdoc.ReplaceText($"{{art{i}}}", art[i].ToString());


            string prt = docuData.Part.Length > 3 ?
                         docuData.Part.Substring(0, 3) :
                         addSpaces(docuData.Part, 3 - docuData.Part.Length, insrtBefore: true);
            for (var i = 0; i < 3; i++)
                Tdoc.ReplaceText($"{{prt{i}}}", prt[i].ToString());


            string point = docuData.Point.Length > 10 ?
                           docuData.Point.Substring(0, 10) :
                           addSpaces(docuData.Point, 10 - docuData.Point.Length, insrtBefore: true);
            for (var i = 0; i < 10; i++)
                Tdoc.ReplaceText($"{{point{i}}}", point[i].ToString());


            Tdoc.ReplaceText("{category}", docuData.Category.ToString());


            string dir = docuData.Direction.Length > 2 ?
                         docuData.Direction.Substring(0, 2) :
                         addSpaces(docuData.Direction, 2 - docuData.Direction.Length, insrtBefore: true);
            for (var i = 0; i < 2; i++)
                Tdoc.ReplaceText($"{{dir{i}}}", dir[i].ToString());

            string addChar2 = docuData.AdditionalCharacteristics ?? "";
            addChar2 = addChar2.Length > 21 ? addChar2.Substring(0, 21) : addSpaces(addChar2, 21 - addChar2.Length);
            for (var i = 0; i < 21; i++)
                Tdoc.ReplaceText($"{{ac{i}}}", addChar2[i].ToString());

            string loc2 = docuData.CrimeLocation ?? "";
            loc2 = loc2.Length > 6 ? loc2.Substring(0, 6) : addSpaces(loc2, 6 - loc2.Length);
            for (var i = 0; i < 6; i++)
                Tdoc.ReplaceText($"{{loc{i}}}", loc2[i].ToString());

            string okato5 = docuData.CrimeLocationOkato ?? "";
            okato5 = okato5.Length > 11 ? okato5.Substring(0, 11) : addSpaces(okato5, 11 - okato5.Length);
            for (var i = 0; i < 11; i++)
                Tdoc.ReplaceText($"{{okato{i}}}", okato5[i].ToString());

            string cm2 = docuData.CrimeMethod ?? "";
            cm2 = cm2.Length > 18 ? cm2.Substring(0, 18) : addSpaces(cm2, 18 - cm2.Length);
            for (var i = 0; i < 18; i++)
                Tdoc.ReplaceText($"{{cm{i}}}", cm2[i].ToString());

            string ssc2 = docuData.CriminalSocialStatus ?? "";
            ssc2 = ssc2.Length > 4 ? ssc2.Substring(0, 4) : addSpaces(ssc2, 4 - ssc2.Length);
            for (var i = 0; i < 4; i++)
                Tdoc.ReplaceText($"{{ssc{i}}}", ssc2[i].ToString());

            string opc2 = docuData.CriminalOfficialPosition ?? "";
            opc2 = opc2.Length > 6 ? opc2.Substring(0, 6) : addSpaces(opc2, 6 - opc2.Length);
            for (var i = 0; i < 6; i++)
                Tdoc.ReplaceText($"{{opc{i}}}", opc2[i].ToString());

            string mot2 = docuData.CrimeMotive ?? "";
            mot2 = mot2.Length > 4 ? mot2.Substring(0, 4) : addSpaces(mot2, 4 - mot2.Length);
            for (var i = 0; i < 4; i++)
                Tdoc.ReplaceText($"{{mot{i}}}", mot2[i].ToString());

            var memoryStream = new MemoryStream();
            await Task.Run(() => Tdoc.SaveAs(memoryStream));
            memoryStream.Position = 0;

            return memoryStream.ToArray();
        }

        public async Task<byte[]> GenerateF3(DocuData docuData)
        {
            using var Tdoc = await Task.Run(() => DocX.Load(@"Templates/F3.docx"));

            for (var i = 0; i < 4 && i < docuData.Year.Length; i++)
                Tdoc.ReplaceText($"{{y{i}}}", docuData.Year[i].ToString());

            for (var i = 0; i < 17 && i < docuData.CriminalCaseNumber.Length; i++)
                Tdoc.ReplaceText($"{{ccn{i}}}", docuData.CriminalCaseNumber[i].ToString());

            //fill date init fields
            {
                for (var i = 0; i < 4; i++)
                    Tdoc.ReplaceText($"{{diy{i}}}", docuData.DateInit.Value.Year.ToString()[i].ToString());

                string dim = docuData.DateInit.Value.Month.ToString();
                dim = dim.Length < 2 ? "0" + dim : dim;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{dim{i}}}", dim[i].ToString());

                string did = docuData.DateInit.Value.Day.ToString();
                did = did.Length < 2 ? "0" + did : did;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{did{i}}}", did[i].ToString());
            }


            var memoryStream = new MemoryStream();
            await Task.Run(() => Tdoc.SaveAs(memoryStream));
            memoryStream.Position = 0;

            return memoryStream.ToArray();
        }

        public async Task<byte[]> GenerateF4(DocuData docuData)
        {
            using var Tdoc = await Task.Run(() => DocX.Load(@"Templates/F4.docx"));

            for (var i = 0; i < 4 && i < docuData.Year.Length; i++)
                Tdoc.ReplaceText($"{{y{i}}}", docuData.Year[i].ToString());

            for (var i = 0; i < 17 && i < docuData.CriminalCaseNumber.Length; i++)
                Tdoc.ReplaceText($"{{ccn{i}}}", docuData.CriminalCaseNumber[i].ToString());

            //fill date crime fields
            {
                for (var i = 0; i < 4; i++)
                    Tdoc.ReplaceText($"{{dcy{i}}}", docuData.DateCrime.Value.Year.ToString()[i].ToString());

                string dcm = docuData.DateCrime.Value.Month.ToString();
                dcm = dcm.Length < 2 ? "0" + dcm : dcm;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{dcm{i}}}", dcm[i].ToString());

                string dcd = docuData.DateCrime.Value.Day.ToString();
                dcd = dcd.Length < 2 ? "0" + dcd : dcd;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{dcd{i}}}", dcd[i].ToString());
            }


            string art = docuData.Article.Length > 3 ?
                         docuData.Article.Substring(0, 3) :
                         addSpaces(docuData.Article, 3 - docuData.Article.Length, insrtBefore: true);
            for (var i = 0; i < 3; i++)
                Tdoc.ReplaceText($"{{art{i}}}", art[i].ToString());


            string prt = docuData.Part.Length > 3 ?
                         docuData.Part.Substring(0, 3) :
                         addSpaces(docuData.Part, 3 - docuData.Part.Length, insrtBefore: true);
            for (var i = 0; i < 3; i++)
                Tdoc.ReplaceText($"{{prt{i}}}", prt[i].ToString());


            string point = docuData.Point.Length > 10 ?
                           docuData.Point.Substring(0, 10) :
                           addSpaces(docuData.Point, 10 - docuData.Point.Length, insrtBefore: true);
            for (var i = 0; i < 10; i++)
                Tdoc.ReplaceText($"{{point{i}}}", point[i].ToString());



            string addChar2 = docuData.AdditionalCharacteristics ?? "";
            addChar2 = addChar2.Length > 21 ? addChar2.Substring(0, 21) : addSpaces(addChar2, 21 - addChar2.Length);
            for (var i = 0; i < 21; i++)
                Tdoc.ReplaceText($"{{ac{i}}}", addChar2[i].ToString());


            Tdoc.ReplaceText("{dmg}", docuData.DamageTotal.HasValue ? docuData.DamageTotal.Value.ToString() : "-");


            string dir = docuData.Direction.Length > 2 ?
             docuData.Direction.Substring(0, 2) :
             addSpaces(docuData.Direction, 2 - docuData.Direction.Length, insrtBefore: true);
            for (var i = 0; i < 2; i++)
                Tdoc.ReplaceText($"{{dir{i}}}", dir[i].ToString());


            var memoryStream = new MemoryStream();
            await Task.Run(() => Tdoc.SaveAs(memoryStream));
            memoryStream.Position = 0;

            return memoryStream.ToArray();
        }
        public async Task<byte[]> GenerateF5(DocuData docuData)
        {
            using var Tdoc = await Task.Run(() => DocX.Load(@"Templates/F5.docx"));

            for (var i = 0; i < 4 && i < docuData.Year.Length; i++)
                Tdoc.ReplaceText($"{{y{i}}}", docuData.Year[i].ToString());

            for (var i = 0; i < 17 && i < docuData.CriminalCaseNumber.Length; i++)
                Tdoc.ReplaceText($"{{ccn{i}}}", docuData.CriminalCaseNumber[i].ToString());


            string mrn = docuData.MessageRegistrationNumber.Length > 5 ?
                         docuData.MessageRegistrationNumber.Substring(0, 5) :
                         addSpaces(docuData.MessageRegistrationNumber, 5 - docuData.MessageRegistrationNumber.Length, insrtBefore: true);

            for (var i = 0; i < 5 && i < mrn.Length; i++)
                Tdoc.ReplaceText($"{{mrn{i}}}", mrn[4 - i].ToString());



            for (var i = 0; i < 4; i++)
                Tdoc.ReplaceText($"{{ymrd{i}}}", docuData.MessageRegistrationDate.Year.ToString()[i].ToString());

            string mmrd = docuData.MessageRegistrationDate.Month.ToString();
            mmrd = mmrd.Length < 2 ? "0" + mmrd : mmrd;

            for (var i = 0; i < 2; i++)
                Tdoc.ReplaceText($"{{mmrd{i}}}", mmrd[i].ToString());

            string dmrd = docuData.MessageRegistrationDate.Day.ToString();
            dmrd = dmrd.Length < 2 ? "0" + dmrd : dmrd;

            for (var i = 0; i < 2; i++)
                Tdoc.ReplaceText($"{{dmrd{i}}}", dmrd[i].ToString());



            //fill date init fields
            {
                for (var i = 0; i < 4; i++)
                    Tdoc.ReplaceText($"{{diy{i}}}", docuData.DateInit.Value.Year.ToString()[i].ToString());

                string dim = docuData.DateInit.Value.Month.ToString();
                dim = dim.Length < 2 ? "0" + dim : dim;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{dim{i}}}", dim[i].ToString());

                string did = docuData.DateInit.Value.Day.ToString();
                did = did.Length < 2 ? "0" + did : did;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{did{i}}}", did[i].ToString());
            }
            //fill date crime fields
            {
                for (var i = 0; i < 4; i++)
                    Tdoc.ReplaceText($"{{dcy{i}}}", docuData.DateCrime.Value.Year.ToString()[i].ToString());

                string dcm = docuData.DateCrime.Value.Month.ToString();
                dcm = dcm.Length < 2 ? "0" + dcm : dcm;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{dcm{i}}}", dcm[i].ToString());

                string dcd = docuData.DateCrime.Value.Day.ToString();
                dcd = dcd.Length < 2 ? "0" + dcd : dcd;

                for (var i = 0; i < 2; i++)
                    Tdoc.ReplaceText($"{{dcd{i}}}", dcd[i].ToString());
            }


            string art = docuData.Article.Length > 3 ?
                         docuData.Article.Substring(0, 3) :
                         addSpaces(docuData.Article, 3 - docuData.Article.Length, insrtBefore: true);
            for (var i = 0; i < 3; i++)
                Tdoc.ReplaceText($"{{art{i}}}", art[i].ToString());

                
            string prt = docuData.Part.Length > 3 ?
                         docuData.Part.Substring(0, 3) :
                         addSpaces(docuData.Part, 3 - docuData.Part.Length, insrtBefore: true);
            for (var i = 0; i < 3; i++)
                Tdoc.ReplaceText($"{{prt{i}}}", prt[i].ToString());


            string point = docuData.Point.Length > 10 ?
                           docuData.Point.Substring(0, 10) :
                           addSpaces(docuData.Point, 10 - docuData.Point.Length, insrtBefore: true);
            for (var i = 0; i < 10; i++)
                Tdoc.ReplaceText($"{{point{i}}}", point[i].ToString());


            Tdoc.ReplaceText("{dmg}", docuData.DamageTotal.HasValue ? docuData.DamageTotal.Value.ToString() : "-");

            string loc5 = docuData.CrimeLocation ?? "";
            loc5 = loc5.Length > 6 ? loc5.Substring(0, 6) : addSpaces(loc5, 6 - loc5.Length);
            for (var i = 0; i < 6; i++)
                Tdoc.ReplaceText($"{{loc{i}}}", loc5[i].ToString());

            string okato5 = docuData.CrimeLocationOkato ?? "";
            okato5 = okato5.Length > 11 ? okato5.Substring(0, 11) : addSpaces(okato5, 11 - okato5.Length);
            for (var i = 0; i < 11; i++)
                Tdoc.ReplaceText($"{{okato{i}}}", okato5[i].ToString());

            string ss5 = docuData.VictimSocialStatus ?? "";
            ss5 = ss5.Length > 4 ? ss5.Substring(0, 4) : addSpaces(ss5, 4 - ss5.Length);
            for (var i = 0; i < 4; i++)
                Tdoc.ReplaceText($"{{ss{i}}}", ss5[i].ToString());

            string op5 = docuData.VictimOfficialPosition ?? "";
            op5 = op5.Length > 6 ? op5.Substring(0, 6) : addSpaces(op5, 6 - op5.Length);
            for (var i = 0; i < 6; i++)
                Tdoc.ReplaceText($"{{op{i}}}", op5[i].ToString());

            string cm5 = docuData.CrimeMethod ?? "";
            cm5 = cm5.Length > 18 ? cm5.Substring(0, 18) : addSpaces(cm5, 18 - cm5.Length);
            for (var i = 0; i < 18; i++)
                Tdoc.ReplaceText($"{{cm{i}}}", cm5[i].ToString());

            string addChar = docuData.AdditionalCharacteristics ?? "";
            addChar = addChar.Length > 21 ? addChar.Substring(0, 21) : addSpaces(addChar, 21 - addChar.Length);
            for (var i = 0; i < 21; i++)
                Tdoc.ReplaceText($"{{ac{i}}}", addChar[i].ToString());


            var memoryStream = new MemoryStream();
            await Task.Run(() => Tdoc.SaveAs(memoryStream));
            memoryStream.Position = 0;

            return memoryStream.ToArray();
        }

        public async Task<byte[]> GenerateF11(DocuData docuData)
        {
            using var Tdoc = await Task.Run(() => DocX.Load(@"Templates/F1.1.docx"));

            // Год
            for (var i = 0; i < 4 && i < docuData.Year.Length; i++)
                Tdoc.ReplaceText($"{{y{i}}}", docuData.Year[i].ToString());

            // Номер уголовного дела
            for (var i = 0; i < 17 && i < docuData.CriminalCaseNumber.Length; i++)
                Tdoc.ReplaceText($"{{ccn{i}}}", docuData.CriminalCaseNumber[i].ToString());

            // Номер регистрации сообщения (рекв. 35.в)
            string mrn = docuData.MessageRegistrationNumber.Length > 5 ?
                docuData.MessageRegistrationNumber.Substring(0, 5) :
                addSpaces(docuData.MessageRegistrationNumber, 5 - docuData.MessageRegistrationNumber.Length, insrtBefore: true);
            for (var i = 0; i < 5 && i < mrn.Length; i++)
                Tdoc.ReplaceText($"{{mrn{i}}}", mrn[4 - i].ToString());

            // Статья, часть, пункт (рекв. 07)
            string art = docuData.Article?.Length > 3 ?
                docuData.Article.Substring(0, 3) :
                addSpaces(docuData.Article ?? "", 3 - (docuData.Article?.Length ?? 0), insrtBefore: true);
            for (var i = 0; i < 3; i++)
                Tdoc.ReplaceText($"{{art{i}}}", art[i].ToString());

            string prt = docuData.Part?.Length > 3 ?
                docuData.Part.Substring(0, 3) :
                addSpaces(docuData.Part ?? "", 3 - (docuData.Part?.Length ?? 0), insrtBefore: true);
            for (var i = 0; i < 3; i++)
                Tdoc.ReplaceText($"{{prt{i}}}", prt[i].ToString());

            string point = docuData.Point?.Length > 10 ?
                docuData.Point.Substring(0, 10) :
                addSpaces(docuData.Point ?? "", 10 - (docuData.Point?.Length ?? 0), insrtBefore: true);
            for (var i = 0; i < 10; i++)
                Tdoc.ReplaceText($"{{point{i}}}", point[i].ToString());

            // Ущерб (рекв. 28)
            Tdoc.ReplaceText("{dmg}", docuData.DamageTotal.HasValue ? docuData.DamageTotal.Value.ToString() : "-");

            // Служба, выявившая преступление (рекв. 09)
            string det11 = docuData.DetectionService ?? "";
            det11 = det11.Length > 8 ? det11.Substring(0, 8) : addSpaces(det11, 8 - det11.Length);
            for (var i = 0; i < 8; i++)
                Tdoc.ReplaceText($"{{det{i}}}", det11[i].ToString());

            // Соц. и должн. положение преступника (рекв. 23, 24)
            string ssc11 = docuData.CriminalSocialStatus ?? "";
            ssc11 = ssc11.Length > 4 ? ssc11.Substring(0, 4) : addSpaces(ssc11, 4 - ssc11.Length);
            for (var i = 0; i < 4; i++)
                Tdoc.ReplaceText($"{{ssc{i}}}", ssc11[i].ToString());

            string opc11 = docuData.CriminalOfficialPosition ?? "";
            opc11 = opc11.Length > 6 ? opc11.Substring(0, 6) : addSpaces(opc11, 6 - opc11.Length);
            for (var i = 0; i < 6; i++)
                Tdoc.ReplaceText($"{{opc{i}}}", opc11[i].ToString());

            string mot11 = docuData.CrimeMotive ?? "";
            mot11 = mot11.Length > 4 ? mot11.Substring(0, 4) : addSpaces(mot11, 4 - mot11.Length);
            for (var i = 0; i < 4; i++)
                Tdoc.ReplaceText($"{{mot{i}}}", mot11[i].ToString());

            var memoryStream = new MemoryStream();
            await Task.Run(() => Tdoc.SaveAs(memoryStream));
            memoryStream.Position = 0;

            return memoryStream.ToArray();
        }

        private string addSpaces(string str, int amount, bool insrtBefore = false)
        {
            if (insrtBefore)
            {
                for (int i = 0; i < amount; i++)
                    str = " " + str;
            }
            else
            {
                for (int i = 0; i < amount; i++)
                    str += " ";
            }
            return str;
        }
    }
}