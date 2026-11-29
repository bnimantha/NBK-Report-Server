using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Com.Isi.Servers.ReportServer.Utils;
using System.Diagnostics;
using System.Windows.Forms;

namespace Com.Isi.Servers.ReportServer
{
    class ReportServer_NBK : ReportServer
    {
        public bool marginEnabled = false;
        #region Constructor
        public ReportServer_NBK()
            : base()
        {

        }
        #endregion

        #region cmbInstitution_SelectedIndexChanged_1
        public override void cmbInstitution_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            try
            {
                //ChkReportList.Items.Clear();

                _Config = (Configuration)DynamicInvoker.GetInstance("Configuration", new object[] { cmbInstitution.Text }, true);

                if (_Config != null)
                {
                    trvReportList.Nodes.Clear();

                    AddNodes(_Config.JobList, null);
                }    

                if (cmbInstitution.Items.Count > 0)
                {
                    if (_Institution != Convert.ToInt32(cmbInstitution.SelectedValue.ToString()))
                    {
                        if (cmbInstitution.SelectedIndex != -1)
                        {
                            _Institution = Convert.ToInt32(cmbInstitution.SelectedValue.ToString());
                            Settings.USER_SELECTED_INSTITUTE = _Institution;
                            Settings.USER_SELECTED_INSTITUTE_CODE = cmbInstitution.Text;
                            string marginEnabled = dtInstitutions.Select(string.Format("M05_BRANCH_ID = {0}", _Institution))[0]["m05_is_margin_enabled"].ToString();
                            Settings.USER_SELECTED_INSTITUTE_MARGIN_ENABLED = marginEnabled=="1" ? true : false;
                        }
                    }
                } 

                cmbSignupLocation.Enabled = true;

                //Fill Signup Location Combo
                dbmanager.CreateParameters(0);
                string branchesQuery = string.Format("select * from M53_LOCATIONS_ALL where M53_INSTITUTE_ID={0}", _Institution.ToString());
                DataTable dtBranches = dbmanager.ExecuteDataTable(CommandType.Text, branchesQuery);
                if (dbmanager._ErrorText.Length > 0)
                {
                    LogManager.Log(dbmanager._ErrorText.ToString());
                    dbmanager._ErrorText = new StringBuilder("");
                }
                if (dbmanager._VerboseText.Length > 0)
                {
                    LogManager.Log(dbmanager._VerboseText.ToString(), TraceLevel.Verbose);
                    dbmanager._VerboseText = new StringBuilder("");
                }
                if (dtBranches != null && dtBranches.Rows.Count != 0)
                {
                    if (dtBranches.Rows.Count > 1)
                    {
                        DataRow newRow = dtBranches.NewRow();
                        newRow["m53_location"] = "All";
                        newRow["m53_location_id"] = -1;
                        dtBranches.Rows.Add(newRow);
                    }

                    this.cmbSignupLocation.SelectedIndexChanged -= new System.EventHandler(this.cmbSignupLocation_SelectedIndexChanged);
                    Utility.FillCombo(cmbSignupLocation, dtBranches, "m53_location", "m53_location_id");
                    this.cmbSignupLocation.SelectedIndexChanged += new System.EventHandler(this.cmbSignupLocation_SelectedIndexChanged);

                    if (cmbSignupLocation.Items.Count > 0)
                        cmbSignupLocation.SelectedIndex = cmbSignupLocation.Items.Count - 1;
                }
                else
                {
                    DataTable _dtBranches = new DataTable();
                    _dtBranches.Columns.Add(new DataColumn("m53_location"));
                    _dtBranches.Columns.Add(new DataColumn("m53_location_id"));

                    this.cmbSignupLocation.SelectedIndexChanged -= new System.EventHandler(this.cmbSignupLocation_SelectedIndexChanged);
                    Utility.FillCombo(cmbSignupLocation, _dtBranches, "m53_location", "m53_location_id");
                    this.cmbSignupLocation.SelectedIndexChanged += new System.EventHandler(this.cmbSignupLocation_SelectedIndexChanged);

                    if (cmbSignupLocation.Items.Count > 0)
                        cmbSignupLocation.SelectedIndex = 0;

                }
            }
            catch (Exception ex)
            {
                LogManager.Log(ex, "Exception Occured!");
                listView1.Items.Add("Exception Occured!");
            }

        }
        #endregion
    }
}
