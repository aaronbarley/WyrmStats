using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Data.OleDb;
using System.Web.Configuration;

public partial class UpdateBudget : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                loadBudget();
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
    }

    private void loadBudget()
    {
        // Select the user's budget
        List<OleDbParameter> budgetParameters = new List<OleDbParameter>();
        budgetParameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        List<Hashtable> results = clsDatabase.ExecuteQuery("EXEC Expenses.p_Budget_Select ?;", budgetParameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Display the user's budget
        foreach (Hashtable result in results)
        {
            txtBudget.Text = ((decimal)result["BudgetBalance"]).ToString("C");
            txtMonthly.Text = ((decimal)result["BudgetGrowth"]).ToString("C");
        }
    }

    private void updateBudget()
    {
        decimal qolValue = 0;
        decimal budgetValue = 0;

        // Validate data first
        try
        {
            qolValue = decimal.Parse(txtBudget.Text, System.Globalization.NumberStyles.Currency);
            budgetValue = decimal.Parse(txtMonthly.Text, System.Globalization.NumberStyles.Currency);
        }
        catch (Exception)
        {
            lblError.Text = "The QOL fund or Monthly Budget was not entered as a number.";
            return;
        }

        // Prepare the parameters
        List<OleDbParameter> expenseParameters = new List<OleDbParameter>();
        expenseParameters.Add(new OleDbParameter("?", (string)Session["theDude"]));
        expenseParameters.Add(new OleDbParameter("?", qolValue));
        expenseParameters.Add(new OleDbParameter("?", budgetValue));

        // Insert thew new Expense
        clsDatabase.ExecuteNonQuery("EXEC Expenses.p_Budget_Update ?, ?, ?;", expenseParameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        lblError.Text = "";

        try
        {
            updateBudget();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        lblError.Text = "";

        try
        {
            loadBudget();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
    }
}