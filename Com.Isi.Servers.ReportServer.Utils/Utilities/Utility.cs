using System;
using System.Data;
using System.Data.OracleClient; 
using System.Windows.Forms;
using System.Drawing;
using System.Globalization;
using System.Net;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Configuration;
using System.Text.RegularExpressions;
using Com.Isi.Client.ClientUtils;

namespace Com.Isi.Servers.ReportServer.Utils
{
	public class Utility
	{
		public static DateTimeFormatInfo df = new DateTimeFormatInfo();
		public static Form APPLICATION_MAIN_FORM = null;

        [Obsolete("Use Converter")]
        public static string _d(DateTimePicker pDTP)
        {
            DateTime d = pDTP.Value;
            return d.Day.ToString() + '-' + df.GetMonthName(d.Month) + '-' + d.Year.ToString();
        }
        [Obsolete("Use Converter")]
		public static string _d(DateTime pD)
		{	
			return pD.Day.ToString()+'-'+ df.GetMonthName(pD.Month)+'-'+pD.Year.ToString();
		}
        [Obsolete("Use Converter")]
		public static string DateStr(DateTime pD)
		{	
			return pD.Day.ToString()+'-'+ df.GetMonthName(pD.Month).Substring(0,3).ToUpper()+'-'+pD.Year.ToString();
		}
        [Obsolete("Use Converter")]
		public static string DateStr(Object pO)
		{
            try
            {
                DateTime pD = Convert.ToDateTime(pO);
                return pD.Day.ToString() + '-' + df.GetMonthName(pD.Month).Substring(0, 3).ToUpper() + '-' + pD.Year.ToString();
            }
            catch(Exception ex)
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} EXCEPTION {1} STACKTRACE {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
                return "";
            }
		}

        public static void EMsg(string pMsg)
        {
            DialogResult result = MessageBox.Show(pMsg, "Report Server", MessageBoxButtons.OK,
            MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        }

        public static double _edb(object pS)
        {
            if (pS == null) return 0;
            if (pS.ToString().Trim() == "")
                return 0;
            else
                return Convert.ToDouble(pS.ToString());
        }

        public static string GetMubasherNo(Object pO)
        {
            string pNo = pO.ToString();
            if (pNo == null) return "";
            if (pNo == "") return "";
            if (pNo.Length == 9)
                return pNo.Substring(0, 3) + "-" + pNo.Substring(3, 3) + "-" + pNo.Substring(6, 3);
            else
                return pNo;
        }

        public static int Get_Int(object pO)
        {
            if (pO == null) return -1;
            else if (pO == DBNull.Value) return -1;
            else if (pO.ToString().Equals(""))
                return -1;
            else
                return Convert.ToInt32(pO.ToString());
        }

        public static void FillCombo(DataTable pDT, string pFieldName, ComboBox pC)
        {
            pC.Items.Clear();
            foreach (DataRow dr in pDT.Rows)
            {
                pC.Items.Add(dr[pFieldName].ToString());
            }
        }

        public static void FillCombo(ComboBox pCB, DataTable pDT, string pDisplayMember, string pValueMember)
        {
            try
            {
                DataView dv = new DataView(pDT);
                dv.Sort = pDisplayMember;
                pCB.DataSource = null;
                pCB.Items.Clear();
                if (pDT == null)
                {
                    Utility.EMsg("No Data Table!");
                    return;
                }
                if (pDT.Rows.Count == 0) return;

                ArrayList a = new ArrayList();

                foreach (DataRow r in dv.Table.Rows)
                {
                    a.Add(new _DisplayAndValuePair(r[pDisplayMember].ToString(), r[pValueMember].ToString()));
                }
                pCB.BeginUpdate();
                pCB.DataSource = a;
                pCB.DisplayMember = "DisplayValue";
                pCB.ValueMember = "Index";
                pCB.EndUpdate();
                pCB.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} EXCEPTION {1} STACKTRACE {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
                Utility.EMsg(ex.Message);
                Console.Error.WriteLine("Error: " + ex.Message + "\n" + ex.StackTrace);
            }
        }

        public static string Lead0(int pN, int pWidth)
        {
            return Lead0(pN.ToString(), pWidth);
        }

        public static string Lead0(string pStr, int pWidth)
        {
            if (pStr == null) return "";
            if (pStr.Trim() == "")
                return "";
            else
            {
                string s = pStr;
                if (s.Length > pWidth)
                    return Dup('*', pWidth);
                return Dup('0', pWidth - s.Length) + s;
            }

        }

        public static string Dup(char pC, int pCount)
        {
            string s = "";
            for (int i = 1; i <= pCount; i++)
            {
                s = s + pC;
            }
            return s;
        }
        public static bool notnull(string pS)
        {
            if ((pS == null) || (pS.Trim() == ""))
                return false;
            else
                return true;
        }
        public static bool isnull(string pS)
        {
            if ((pS == null) || (pS.Trim() == ""))
                return true;
            else
                return false;
        }
        public static string TextAlign(string pText, int pWidth, int pAlign, char pFillChr)
        {
            try
            {
                string sl = "", sr = "";
                if (pWidth <= 0) return Dup(pFillChr, pWidth);
                if (isnull(pText)) return Dup(pFillChr, pWidth);
                if (pText.Length > pWidth) return pText.Substring(0, pWidth - 1) + "*";
                if (pText.Length == pWidth) return pText;
                switch (pAlign)
                {
                    case 1:
                        sr = Dup(pFillChr, pWidth - pText.Length);
                        break;
                    case 2:
                        int i, j;
                        i = Convert.ToInt32((pWidth - pText.Length) / 2);
                        j = pText.Length - i;
                        sl = Dup(pFillChr, i);
                        sr = Dup(pFillChr, j);
                        break;
                    case 3:
                        sl = Dup(pFillChr, pWidth - pText.Length);
                        break;
                    default:
                        break;
                }
                return sl + pText + sr;
            }
            catch (Exception ex)
            {

                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} EXCEPTION {1} STACKTRACE {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
                return "?";
            }

        }

        public static string Get_Date(DateTime d)
        {
            string s = "";
            try
            {
                s = string.Format("{0} {1},{2}", df.GetMonthName(d.Month).Substring(0, 3), d.Day.ToString(), d.Year.ToString()); 
                return s;
            }
            catch
            {
                return s;
            }

        }

        public static string ToRptSQLDate(DateTime value)
        {
            try
            {
                return value.ToString(Settings.SYS_DATE_FORMAT, CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} EXCEPTION {1} STACKTRACE {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
                return "?";
            }
        }

        public static string ToRptSQLDate(string value)
        {
            try
            {
                if (value == null || value.ToString() == string.Empty)
                    return DBNull.Value.ToString();
                else
                    return ToRptSQLDate(ToDate(value));
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} EXCEPTION {1} STACKTRACE {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
                return "?";
            }
        }

        public static string ToRptSQLDateString(object value)
        {
            if (value == DBNull.Value || value == null || string.IsNullOrEmpty(value.ToString().Trim()))
                return string.Empty;

            try
            {
                DateTime date = Convert.ToDateTime(value);
                return ToRptSQLDate(ToDateString(date));
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(!Settings.TRACE_LEVEL.Level.Equals(TraceLevel.Off), string.Format("{0} EXCEPTION {1} STACKTRACE {2}", DateTime.Now.ToString(), ex.Message, ex.StackTrace));
                return "?"; 
            }
        }

        public static DateTime ToDate(string value)
        {
            return new DateTime(Convert.ToInt32(value.Substring(6, 4)),
                    Convert.ToInt32(value.Substring(3, 2)),
                    Convert.ToInt32(value.Substring(0, 2)));
        }

        public static string ToDateString(DateTime value)
        {
            return value.ToString(Settings.SYS_DATE_FORMAT, CultureInfo.InvariantCulture);
        }

	}

}