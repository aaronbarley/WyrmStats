using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Data.OleDb;
using System.Web.Configuration;

public partial class CategoryUpdates : System.Web.UI.Page
{
    #region Private Methods

    private void populateCategories()
    {
        // Clear the dropdown
        drpCategories.Items.Clear();

        // Create parameter for query
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Query for each category
        List<Hashtable> results = clsDatabase.ExecuteQuery("EXEC Expenses.p_Category_Select ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Enter blank Category
        drpCategories.Items.Add("");

        // Display the categories
        foreach (Hashtable result in results)
        {
            drpCategories.Items.Add(new ListItem(result["CategoryName"].ToString(), result["CategoryID"].ToString()));
        }
    }

    private void ClearAll()
    {
        lblError.Text = "";
        drpCategories.SelectedIndex = 0;
        txtCategoryName.Text = "";
        chkCategoryIsQOL.Checked = false;
        chkAveragereports.Checked = false;
        chkMonthReports.Checked = false;
        populateCategories();
    }

    private void ClearMessages()
    {
        lblError.Text = "";
    }

    private void SelectCategory()
    {
        // Determine if we have selected a category to update or are inserting
        if (drpCategories.SelectedIndex != 0)
        {
            // Create parameter for query
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));
            parameters.Add(new OleDbParameter("?", drpCategories.SelectedItem.Text));

            // Query for each category
            List<Hashtable> results = clsDatabase.ExecuteQuery("EXEC Expenses.p_Category_Select ?, ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

            // Grab the values and apply to the controls
            txtCategoryName.Text = (string)results[0]["CategoryName"];
            chkCategoryIsQOL.Checked = (bool)results[0]["CategoryIsQOL"];
            chkAveragereports.Checked = (bool)results[0]["AverageReports"];
            chkMonthReports.Checked = (bool)results[0]["MonthReports"];
        }
        else
        {
            // Clear all
            ClearAll();
        }
    }

    private void UpdateCategory()
    {
        // Determine if we have selected a category to update or are inserting
        if (drpCategories.SelectedIndex == 0)
        {
            // Inserting
            // Create parameters
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            parameters.Add(new OleDbParameter("?", txtCategoryName.Text));
            parameters.Add(new OleDbParameter("?", chkCategoryIsQOL.Checked));
            parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));
            parameters.Add(new OleDbParameter("?", chkAveragereports.Checked));
            parameters.Add(new OleDbParameter("?", chkMonthReports.Checked));

            // Execute insert
            clsDatabase.ExecuteNonQuery("EXEC Expenses.p_Category_Insert ?, ?, ?, ?, ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

            // Clear the page
            ClearAll();

            // Inform user of success
            lblError.Text = "The Category was successfully inserted.";
        }
        else
        {
            // Updating
            // Create parameters
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            parameters.Add(new OleDbParameter("?", drpCategories.SelectedValue));
            parameters.Add(new OleDbParameter("?", txtCategoryName.Text));
            parameters.Add(new OleDbParameter("?", chkCategoryIsQOL.Checked));
            parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));
            parameters.Add(new OleDbParameter("?", chkAveragereports.Checked));
            parameters.Add(new OleDbParameter("?", chkMonthReports.Checked));

            // Execute update
            clsDatabase.ExecuteNonQuery("EXEC Expenses.p_Category_Update ?, ?, ?, ?, ?, ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

            // Clear the page
            ClearAll();

            // Inform user of success
            lblError.Text = "The Category was successfully updated.";
        }
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                populateCategories();
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearAll();
    }
    
    protected void drpCategories_SelectedIndexChanged(object sender, EventArgs e)
    {
        ClearMessages();

        try
        {
            SelectCategory();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    protected void btnUpdateCategory_Click(object sender, EventArgs e)
    {
        ClearMessages();

        try
        {
            UpdateCategory();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    #endregion
}