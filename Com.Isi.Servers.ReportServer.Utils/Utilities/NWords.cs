using System;
using System.Data;
using Com.Isi.Servers.ReportServer;

namespace Com.Isi.Servers.ReportServer.Utils
{



    public static class NWords
    {
        #region Labels
        private const string F_1 = "ONE";
        private const string F_2 = "TWO";
        private const string F_3 = "THREE";
        private const string F_4 = "FOUR";
        private const string F_5 = "FIVE";
        private const string F_6 = "SIX";
        private const string F_7 = "SEVEN";
        private const string F_8 = "EIGHT";
        private const string F_9 = "NINE";
        private const string F_10 = "TEN";
        private const string F_11 = "ELEVEN";
        private const string F_12 = "TWELVE";
        private const string F_13 = "THIRTEEN";
        private const string F_14 = "FOURTEEN";
        private const string F_15 = "FIFTEEN";
        private const string F_16 = "SIXTEEN";
        private const string F_17 = "SEVENTEEN";
        private const string F_18 = "EIGHTEEN";
        private const string F_19 = "NINETEEN";
        private const string F_20 = "TWENTY";
        private const string F_30 = "THIRTY";
        private const string F_40 = "FORTY";
        private const string F_50 = "FIFTY";
        private const string F_60 = "SIXTY";
        private const string F_70 = "SEVENTY";
        private const string F_80 = "EIGHTY";
        private const string F_90 = "NINETY";
        private const string F_H = "HUNDRED";
        private const string F_T = "THOUSAND";
        private const string F_M = "MILLION";
        private const string F_B = "BILLION";
        private const string F_R = "TRILLION";
        private const string F_100 = "ONE HUNDRED";
        private const string F_200 = "TWO HUNDRED";
        private const string F_300 = "THREE HUNDRED";
        private const string F_400 = "FOUR HUNDRED";
        private const string F_500 = "FIVE HUNDRED";
        private const string F_600 = "SIX HUNDRED";
        private const string F_700 = "SEVEN HUNDRED";
        private const string F_800 = "EIGHT HUNDRED";
        private const string F_900 = "NINE HUNDRED";
        #endregion



        public static string Get1to9(int N)
        {
            string s = "";
            switch (N)
            {
                case 1:
                    s = F_1;
                    break;
                case 2:
                    s = F_2;
                    break;
                case 3:
                    s = F_3;
                    break;
                case 4:
                    s = F_4;
                    break;
                case 5:
                    s = F_5;
                    break;
                case 6:
                    s = F_6;
                    break;
                case 7:
                    s = F_7;
                    break;
                case 8:
                    s = F_8;
                    break;
                case 9:
                    s = F_9;
                    break;
            }
            return s;
        }

        public static string Get11to19(int N)
        {
            string s = "";
            switch (N)
            {
                case 11:
                    s = F_11;
                    break;
                case 12:
                    s = F_12;
                    break;
                case 13:
                    s = F_13;
                    break;
                case 14:
                    s = F_14;
                    break;
                case 15:
                    s = F_15;
                    break;
                case 16:
                    s = F_16;
                    break;
                case 17:
                    s = F_17;
                    break;
                case 18:
                    s = F_18;
                    break;
                case 19:
                    s = F_19;
                    break;
            }
            return s;
        }

        public static string Get10to90(int N)
        {
            string s = "";
            switch (N)
            {
                case 10:
                    s = F_10;
                    break;
                case 20:
                    s = F_20;
                    break;
                case 30:
                    s = F_30;
                    break;
                case 40:
                    s = F_40;
                    break;
                case 50:
                    s = F_50;
                    break;
                case 60:
                    s = F_60;
                    break;
                case 70:
                    s = F_70;
                    break;
                case 80:
                    s = F_80;
                    break;
                case 90:
                    s = F_90;
                    break;
            }
            return s;
        }

        public static string Get0to99(int N)
        {
            if (N <= 0)
                return "ZERO";
            else if ((N >= 1) && (N <= 9))
                return Get1to9(N);
            else if (N == 10)
                return F_10;
            else if ((N >= 11) && (N <= 19))
                return Get11to19(N);
            else if ((N >= 20) && (N <= 99))
            {
                string a1 = "", a2 = "", s = "";
                int n1 = Convert.ToInt32(N / 10) * 10;
                int n2 = N % 10;
                if (n1 > 0)
                    a1 = Get10to90(n1);
                if (n2 > 0)
                    a2 = Get1to9(n2);
                s = a1;
                if (a2.Length > 0)
                {
                    s = s + " " + a2;
                }
                return s;
            }
            else if ((N >= 100) && (N <= 999))
            {
                string a1 = string.Empty, a2 = string.Empty, a3 = string.Empty, s = string.Empty;
                int n1 = Convert.ToInt32(N / 100) * 100;
                int n2 = Convert.ToInt32(((N % 100) / 10) * 10);
                int n3 = N % 10;

                if (n1 > 0)
                    a1 = Get100to999(n1);
                if (n2 > 0)
                    a2 = Get10to90(n2);
                if (n3 > 0)
                    a3 = Get1to9(n3);

                s = a1;
                if (a2.Length > 0)
                {
                    s = s + " " + a2 + string.Empty + " " + a3;
                }
                return s;
            }
            else
            {
                Utility.EMsg("Number " + N.ToString() + " is out of range (0-90)!");
                return "";
            }
        }

        public static string Get100to999(int N)
        {
            string s = string.Empty;
            switch (N)
            {
                case 100:
                    s = F_100;
                    break;
                case 200:
                    s = F_200;
                    break;
                case 300:
                    s = F_300;
                    break;
                case 400:
                    s = F_400;
                    break;
                case 500:
                    s = F_500;
                    break;
                case 600:
                    s = F_600;
                    break;
                case 700:
                    s = F_700;
                    break;
                case 800:
                    s = F_800;
                    break;
                case 900:
                    s = F_900;
                    break;
                default:
                    break;
            }
            return s;
        }

        public static string Get0to999(int N)
        {
            return Get0to999(N, false);
        }

        public static string Get0to999(int N, bool pShowAnd)
        {
            string a = " ";
            if (pShowAnd) a = " " + "AND" + " ";
            if ((N >= 0) && (N <= 99))
                return Get0to99(N);
            else if ((N >= 100) && (N <= 999))
            {
                string s = Get1to9(Convert.ToInt32(N / 100)) + ' ' + F_H;
                if ((N % 100) > 0)
                    s = s + a + Get0to99(N % 100);
                return s;
            }
            else if ((N >= 1000) && (N <= 9999))
            {
                string s = Get1to9(Convert.ToInt32(N / 1000)) + ' ' + F_T;
                if ((N % 1000) > 0)
                    s = s + a + Get0to99(N % 1000);
                return s;
            }
            else
            {
                //Utility.EMsg("Number " + N.ToString() + " is out of range (0-999)!");
                return "";
            }
        }


        public static string NumberToWords(double N)
        {


            string zCents = "Fills";

            if (N == 0) return "";
            string s, s1 = "", s2 = "", s3 = "", s4 = "", s5 = "", sd = "", st = "", p = "";
            if (N < 0)
            {
                p = "MINUS" + " ";
                N = -N;
            }
            s = N.ToString();
            if ((s.IndexOf(".") != -1))
            {
                sd = s.Substring(s.IndexOf("."));
                sd = Convert.ToString(Convert.ToInt32(Convert.ToDouble(sd) * Convert.ToDouble("1" + Utility.Dup('0', 3))));
            }
            s = Convert.ToInt64(Math.Floor(N)).ToString();
            s = Utility.TextAlign(s, 15, 3, ' ');
            s5 = s.Substring(0, 3);
            s4 = s.Substring(3, 3);
            s3 = s.Substring(6, 3);
            s2 = s.Substring(9, 3);
            s1 = s.Substring(12, 3);

            if ((Utility.notnull(s5)) && (s5 != "000")) st = Get0to999(Convert.ToInt32(s1)) + " " + F_R;
            if ((Utility.notnull(s4)) && (s4 != "000")) st = st + " " + Get0to999(Convert.ToInt32(s4)) + " " + F_B;
            if ((Utility.notnull(s3)) && (s4 != "000")) st = st + " " + Get0to999(Convert.ToInt32(s3)) + " " + F_M;
            if ((Utility.notnull(s2)) && (s2 != "000")) st = st + " " + Get0to999(Convert.ToInt32(s2)) + " " + F_T;
            if ((Utility.notnull(s1)) && (s1 != "000")) st = st + " " + Get0to999(Convert.ToInt32(s1), Utility.isnull(sd)) + " " + "Kuwaiti Dinars ";

            if (Utility.notnull(sd))
            {
                if (Utility.isnull(st))
                    st = Get0to999(Convert.ToInt32(sd)) + " " + zCents;
                else
                    st = st + " " + "AND" + " " + Get0to999(Convert.ToInt32(sd)) + " " + zCents;
            }
            st = p + st + " " + "ONLY";
            return st.Trim();
        }


        public static void SplitWrods(string pStr, int nMaxL1, out string pLine1, out string pLine2)
        {
            string[] ss = pStr.Split(' ');
            pLine1 = "";
            pLine2 = "";
            foreach (string s in ss)
            {
                if (pLine1.Trim().Length <= nMaxL1)
                    pLine1 = pLine1 + " " + s;
                else
                    pLine2 = pLine2 + " " + s;
            }
            pLine1 = pLine1.Trim();
            pLine2 = pLine2.Trim();
        }

        public static string NumberToWords(double N, string pSymbol, string pDesc, string pSubUnit, int pNumDecimalPlaces)
        {

            if (!Utility.isnull(pSymbol))
            {
                string zCurrency = pDesc;
                string zCents = pSubUnit;

                if (zCurrency.Length == 0 || zCents.Length == 0)
                {
                    return string.Empty;
                }
                if (N == 0) return "";
                string s, s1 = "", s2 = "", s3 = "", s4 = "", s5 = "", sd = "", st = "", p = "";
                if (N < 0)
                {
                    p = ("MINUS") + " ";
                    N = -N;
                }


                if ((!(N >= 1 && N < 2)))
                {
                    zCurrency += "S";

                }

                s = N.ToString();
                if ((s.IndexOf(".") != -1))
                {
                    sd = s.Substring(s.IndexOf("."));
                    if (pNumDecimalPlaces < 0)
                        sd = Convert.ToString(Convert.ToInt32(Convert.ToDouble(sd) * Convert.ToDouble("1" + Utility.Dup('0', 3))));
                    else
                        sd = Convert.ToString(Convert.ToInt32(Convert.ToDouble(sd) * Convert.ToDouble("1" + Utility.Dup('0', pNumDecimalPlaces))));
                }
                s = Convert.ToInt64(Math.Floor(N)).ToString();
                s = Utility.TextAlign(s, 15, 3, ' ');
                s5 = s.Substring(0, 3);
                s4 = s.Substring(3, 3);
                s3 = s.Substring(6, 3);
                s2 = s.Substring(9, 3);
                s1 = s.Substring(12, 3);

                if ((Utility.notnull(s5)) && (s5 != "000")) st = Get0to999(Convert.ToInt32(s1)) + " " + (F_R);
                if ((Utility.notnull(s4)) && (s4 != "000")) st = st + " " + Get0to999(Convert.ToInt32(s4)) + " " + (F_B);
                if ((Utility.notnull(s3)) && (s3 != "000")) st = st + " " + Get0to999(Convert.ToInt32(s3)) + " " + (F_M);
                if ((Utility.notnull(s2)) && (s2 != "000")) st = st + " " + Get0to999(Convert.ToInt32(s2)) + " " + (F_T);
                if (Utility.notnull(s1)) st = st + " " + Get0to999(Convert.ToInt32(s1), Utility.isnull(sd)) + " " + zCurrency.ToUpper();

                if (Utility.notnull(sd))
                {

                    if (Convert.ToInt32(sd) != 1)
                    {
                        zCents += "S";
                    }

                    if (Utility.isnull(st))
                        st = Get0to999(Convert.ToInt32(sd)) + " " + zCents;
                    else
                        st = st + " " + ("AND") + " " + Get0to999(Convert.ToInt32(sd)) + " " + zCents;


                    if (N < 1)
                    {
                        return (Get0to999(Convert.ToInt32(sd)) + " " + zCents + " " + ("ONLY"));

                    }
                }
                st = p + st + " " + ("ONLY");

                return st.Trim();
            }
            else
            {
                return NumberToWords(N);
            }
        }

    }
}

