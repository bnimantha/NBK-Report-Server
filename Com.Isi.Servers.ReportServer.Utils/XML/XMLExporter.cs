using System;
using System.Collections.Generic;
using System.Text;

using System.Xml.Serialization;
using System.IO;
using System.Collections;

namespace Com.Isi.Servers.ReportServer.Utils
{
    public static class XMLExporter
    {
        public static G_MARKET_GAIN_LOSS  Add_G_MARKET_GAIN_LOSS(G_MARKET_GAIN_LOSS obj, string _product_name, double _average_product_cost, int _balance,
                     string _product_date, string _product_currency, string _product_id, double _total_value, double _mrk_price,
                    double _mrk_value, double _profit_in_curr, double _profit_in_base, double _mrk_value_base, double _wgt, string _cf_prd_name, double _cf_profit)
            {
                obj.product_name = _product_name;
                obj.average_product_cost = _average_product_cost;
                obj.balance = _balance;
                obj.product_date = _product_date;
                obj.product_currency = _product_currency;
                obj.product_id = _product_id;
                obj.total_value = _total_value;
                obj.mrk_price = _mrk_price;
                obj.mrk_value = _mrk_value;
                obj.profit_in_curr = _profit_in_curr;
                obj.profit_in_base = _profit_in_base;
                obj.mrk_value_base = _mrk_value_base;
                obj.wgt = _wgt;
                obj.cf_prd_name = _cf_prd_name;
                obj.cf_profit = _cf_profit;
                return obj;
            }

        public static G_PRODUCT_CURRENCY Add_G_PRODUCT_CURRENCY
                (G_PRODUCT_CURRENCY obj,   string _sector, LIST_G_MARKET_GAIN_LOSS _obj_LIST_G_MARKET_GAIN_LOSS, double _fx_rate,double _sum_profit_base,
                double _sum_profit_curr,double _sum_mkt_value,double _sum_mrt_value_base,double _sum_total_cost, string _sec_desc)
            {
                obj.sector = _sector;
                obj.obj_LIST_G_MARKET_GAIN_LOSS = _obj_LIST_G_MARKET_GAIN_LOSS;
                obj.fx_rate = _fx_rate;
                obj.sum_profit_base = _sum_profit_base;
                obj.sum_profit_curr = _sum_profit_curr;
                obj.sum_mkt_value = _sum_mkt_value;
                obj.sum_mrt_value_base = _sum_mrt_value_base;
                obj.sum_total_cost = _sum_total_cost;
                obj.sec_desc = _sec_desc;
                return obj;
            }


        public static G_MARKET_ID1 Add_G_MARKET_ID1(G_MARKET_ID1 obj, string _market_id, LIST_G_PRODUCT_CURRENCY _obj_LIST_G_PRODUCT_CURRENCY, string _cf_mkt_name, string _cf_sec_acc_no, double _cs_sum_mkt_profit_base
                  ,double _cs_sum_mkt_wgt,double _cs_sum_mkt_value_base,double _cs_mkt_tot_cost,double _cs_mkt_value,double _cs_mkt_gain, string _cf_cash_acc_no,
                     double _cf_cash_bal,double _cf_cash_bal_kwd, double _cf_net_port_val,double _cs_mkt_profit,double _cf_unsettled,double _cf_pl,double _cf_maintained)
            {
               obj.market_id = _market_id;
               obj.obj_LIST_G_PRODUCT_CURRENCY = _obj_LIST_G_PRODUCT_CURRENCY;
               obj.cf_mkt_name = _cf_mkt_name;
               obj.cf_sec_acc_no = _cf_sec_acc_no;
               obj.cs_sum_mkt_profit_base = _cs_sum_mkt_profit_base;
               obj.cs_sum_mkt_wgt = _cs_sum_mkt_wgt;
               obj.cs_sum_mkt_value_base = _cs_sum_mkt_value_base;
               obj.cs_mkt_tot_cost = _cs_mkt_tot_cost;
               obj.cs_mkt_value = _cs_mkt_value;
               obj.cs_mkt_gain = _cs_mkt_gain;
               obj.cf_cash_acc_no = _cf_cash_acc_no;
               obj.cf_cash_bal = _cf_cash_bal;
               obj.cf_cash_bal_kwd = _cf_cash_bal_kwd;
               obj.cf_net_port_val = _cf_net_port_val;
               obj.cs_mkt_profit = _cs_mkt_profit;
               obj.cf_unsettled = _cf_unsettled;
               obj.cf_pl = _cf_pl;
               obj.cf_maintained = _cf_maintained;
               return obj;
                
            }

        public static G_PRODUCT_ID Add_G_PRODUCT_ID(G_PRODUCT_ID obj,Double _product_id, string _account_no, LIST_G_MARKET_ID1 _obj_LIST_G_MARKET_ID1, string _client_name, string _pobox, string _pfax, string _tel,
                string _city, string _address, string _country , string _cf_net_port_total_val )
        {
            obj.product_id = _product_id;
            obj.account_no = _account_no;
            obj.obj_LIST_G_MARKET_ID1 = _obj_LIST_G_MARKET_ID1;
            obj.pobox = _pobox;
            obj.pfax = _pfax;
            obj.tel = _tel;
            obj.city = _city;
            obj.address = _address;
            obj.country = _country;
            obj.client_name = _client_name;
            obj.cf_net_port_total_val = _cf_net_port_total_val;
            return obj;
        }


        public static bool   Serialize(string path, Root objRoot)
        {
           try 
	        {	        
		    XmlSerializer s = new XmlSerializer(typeof(Root));
            TextWriter w = new StreamWriter(path);
            s.Serialize(w, objRoot);
            w.Close();
            return true;
	        }
	        catch (Exception ex)
	        {
                return false;
	        }
        }


   }

    [XmlRoot("NBK9010740")]
    public class Root
    {
    [XmlElement("LIST_G_PRODUCT_ID")]
    public  LIST_G_PRODUCT_ID obj_LIST_G_PRODUCT_ID;

     public Root()
     { }

    } 
    public class LIST_G_PRODUCT_ID
    {    
         private ArrayList alist;
         public LIST_G_PRODUCT_ID()
         {

             alist = new ArrayList();
         }
         [XmlElement("G_PRODUCT_ID")]
         public G_PRODUCT_ID[] obj_G_PRODUCT_ID
         {

             get
             {
                G_PRODUCT_ID[] items = new G_PRODUCT_ID[alist.Count];
                 alist.CopyTo(items);
                 return items;
             }
             set
             {
                 if (value == null) return;
                 G_PRODUCT_ID[] items = ( G_PRODUCT_ID[])value;
                 alist.Clear();
                 foreach ( G_PRODUCT_ID item in items)
                     alist.Add(item);
             }
         }
            public int Add( G_PRODUCT_ID obj)
            {
                return alist.Add(obj);
            }
        }       
       
    public class G_PRODUCT_ID
    {
        [XmlElement("CLIENT_ID")]
        public double product_id;
        [XmlElement("ACCOUNT_NO")]
        public string account_no;
        [XmlElement("CF_NET_PORT_TOTAL_VAL")]
        public string cf_net_port_total_val;
        [XmlElement("LIST_G_MARKET_ID1")]
        public LIST_G_MARKET_ID1 obj_LIST_G_MARKET_ID1;
        [XmlElement("CLIENT_NAME")]
        public string client_name;
        [XmlElement("P_POBOX")]
        public string pobox;
        [XmlElement("P_FAX")]
        public string pfax;
        [XmlElement("P_TEL")]
        public string tel;
        [XmlElement("P_CITY")]
        public string city;
        [XmlElement("F_FILL_ADDRESS")]
        public string address;
        [XmlElement("P_COUNTRY")]
        public string country;

        public G_PRODUCT_ID()
        { 
        }

    }
    public class LIST_G_MARKET_ID1
    {
         private ArrayList alist;

         public LIST_G_MARKET_ID1()
         {
             alist = new ArrayList();
         }

         [XmlElement("G_MARKET_ID1")]
         public G_MARKET_ID1[] obj_G_MARKET_ID1

         {

             get
             {
                 G_MARKET_ID1[] items = new G_MARKET_ID1[alist.Count];
                 alist.CopyTo(items);
                 return items;
             }
             set
             {
                 if (value == null) return;
                 G_MARKET_ID1[] items = ( G_MARKET_ID1[])value;
                 alist.Clear();
                 foreach ( G_MARKET_ID1 item in items)
                     alist.Add(item);
             }
         }

            public int Add( G_MARKET_ID1 obj)
            {
                return alist.Add(obj);
            }
        }

     public class G_MARKET_ID1
    {

        [XmlElement("MARKET_ID")]
         public    string  market_id;
        [XmlElement("LIST_G_PRODUCT_CURRENCY")]
         public LIST_G_PRODUCT_CURRENCY obj_LIST_G_PRODUCT_CURRENCY;
        [XmlElement("CF_MARKET_NAME")]
         public string cf_mkt_name;
        [XmlElement("CF_SEC_ACC_NO")]
        public string cf_sec_acc_no;
        [XmlElement("CS_SUM_MRK_PROFIT_BASE")]
         public double cs_sum_mkt_profit_base;
        [XmlElement("CS_SUM_MRK_WGT")]
         public double cs_sum_mkt_wgt;
        [XmlElement("CS_SUM_MRK_VALUE_BASE")]
         public double cs_sum_mkt_value_base;
        [XmlElement("CS_MRK_TOT_COST")]
         public double cs_mkt_tot_cost;
        [XmlElement("CS_MRK_VALUE")]
         public double cs_mkt_value;
        [XmlElement("CS_MRK_GAIN")]
         public double cs_mkt_gain;
        [XmlElement("CF_CASH_ACC_NO")]
        public string cf_cash_acc_no;
        [XmlElement("CF_CASH_BAL")]
         public double cf_cash_bal;
        [XmlElement("CF_CASH_BAL_KWD")]
        public double cf_cash_bal_kwd;
        [XmlElement("CF_NET_PORT_VAL")]
         public double cf_net_port_val;
        [XmlElement("CS_MRK_PROFIT")]
         public double cs_mkt_profit;
        [XmlElement("CF_UNSETTLED")]
         public double cf_unsettled;
        [XmlElement("CF_PL")]
         public double cf_pl;
        [XmlElement("CF_MAINTAINED")]
         public double cf_maintained;

         public G_MARKET_ID1()
         {       
         }
    }   
     public class LIST_G_PRODUCT_CURRENCY
        {

          private ArrayList alist;

         public LIST_G_PRODUCT_CURRENCY()
         {

             alist = new ArrayList();
         }


         [XmlElement("G_PRODUCT_CURRENCY")]
         public G_PRODUCT_CURRENCY[] obj_G_PRODUCT_CURRENCY

         {

             get
             {
                 G_PRODUCT_CURRENCY[] items = new G_PRODUCT_CURRENCY[alist.Count];
                 alist.CopyTo(items);
                 return items;
             }
             set
             {
                 if (value == null) return;
                 G_PRODUCT_CURRENCY[] items = ( G_PRODUCT_CURRENCY[])value;
                 alist.Clear();
                 foreach ( G_PRODUCT_CURRENCY item in items)
                     alist.Add(item);
             }
         }

            public int Add( G_PRODUCT_CURRENCY obj)
            {
                return alist.Add(obj);
            }
        }

     public class G_PRODUCT_CURRENCY
        {

            [XmlElement("SECTOR")]
          public   string sector;
         [XmlElement("LIST_G_MARKET_GAIN_LOSS")]
         public LIST_G_MARKET_GAIN_LOSS obj_LIST_G_MARKET_GAIN_LOSS;
            [XmlElement("FX_RATE")]
         public double fx_rate;
            [XmlElement("SUM_PROFET_BASE")]
         public double sum_profit_base;
            [XmlElement("SUM_PROFIT_CURR")]
         public double sum_profit_curr;
            [XmlElement("SUM_MRK_VALUE")]
         public double sum_mkt_value;
            [XmlElement("SM_MRK_VALUE_BASE")]
         public double sum_mrt_value_base;
            [XmlElement("SUM_TOTAL_COST")]
         public double sum_total_cost;
            [XmlElement("SECTOR_DESC")]
         public string sec_desc;

         public G_PRODUCT_CURRENCY()
         {

         }
        }

     public class LIST_G_MARKET_GAIN_LOSS
        {
         private ArrayList alist;

         public LIST_G_MARKET_GAIN_LOSS()
         {
             alist = new ArrayList();
         }

         [XmlElement("G_MARKET_GAIN_LOSS")]
         public G_MARKET_GAIN_LOSS[] obj_G_MARKET_GAIN_LOSS

         {

             get
             {
                 G_MARKET_GAIN_LOSS[] items = new G_MARKET_GAIN_LOSS[alist.Count];
                 alist.CopyTo(items);
                 return items;
             }
             set
             {
                 if (value == null) return;
                 G_MARKET_GAIN_LOSS[] items = (G_MARKET_GAIN_LOSS[])value;
                 alist.Clear();
                 foreach (G_MARKET_GAIN_LOSS item in items)
                     alist.Add(item);
             }
         }

            public int Add(G_MARKET_GAIN_LOSS obj)
            {
                return alist.Add(obj);
            }
        
     }

     public class G_MARKET_GAIN_LOSS
        {
            [XmlElement("PRODUCT_NAME")]
            public string product_name;
            [XmlElement("AVERAGE_PRODUCT_COST")]
            public double average_product_cost;
            [XmlElement("BALANCE")]
            public int balance;
            [XmlElement("PRODUCT_DATE")]
            public string product_date;
            [XmlElement("PRODUCT_CURRENCY")]
            public string product_currency;
            [XmlElement("PRODUCT_ID")]
            public string product_id;
            [XmlElement("TOTAL_VALUE")]
            public double total_value;
            [XmlElement("MRK_PRICE")]
            public double mrk_price;
            [XmlElement("MRK_VALUE")]
            public double mrk_value;
            [XmlElement("PROFET_IN_CURR")]
            public double profit_in_curr;
            [XmlElement("PROFET_IN_BASE")]
            public double profit_in_base;
            [XmlElement("MRK_VALUE_BASE")]
             public double mrk_value_base;
            [XmlElement("WGT")]
             public double wgt;
            [XmlElement("CF_PRD_NAME")]
            public string cf_prd_name;
            [XmlElement("CF_PROFIT")]
            public double cf_profit;

            public G_MARKET_GAIN_LOSS()
            {
            }        

        }

}

