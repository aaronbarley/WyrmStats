using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Collections;
using System.Data.OleDb;
using System.Web.Configuration;

public partial class ExpenseViews : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                loadReportOptions();

                if (Request.QueryString["Category"] != null)
                {
                    callReport(Request.QueryString["Category"], Request.QueryString["ReportType"]);
                }
            }
        }
        catch (Exception ex)
        {
            showException(ex.ToString());
        }
    }

    private void loadReportOptions()
    {
        // Create parameter for query
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Query for each category
        List<Hashtable> categories = clsDatabase.ExecuteQuery("EXEC Expenses.p_Category_Select ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Populate each link
        foreach (Hashtable category in categories)
        {
            // Build the links
            // All
            StringBuilder sbNewCategoryLine = new StringBuilder("<a href=\"ExpenseViews.aspx?category=");
            sbNewCategoryLine.Append((string)category["CategoryName"]);
            sbNewCategoryLine.Append("&ReportType=All\">");
            sbNewCategoryLine.Append((string)category["CategoryName"]);
            sbNewCategoryLine.Append("</a>");

            // Average
            if ((bool)category["AverageReports"])
            {
                sbNewCategoryLine.Append(" | <a href=\"ExpenseViews.aspx?category=");
                sbNewCategoryLine.Append((string)category["CategoryName"]);
                sbNewCategoryLine.Append("&ReportType=Average\">");
                sbNewCategoryLine.Append((string)category["CategoryName"]);
                sbNewCategoryLine.Append(" Average</a>");
            }

            // Month Totals
            if ((bool)category["MonthReports"])
            {
                sbNewCategoryLine.Append(" | <a href=\"ExpenseViews.aspx?category=");
                sbNewCategoryLine.Append((string)category["CategoryName"]);
                sbNewCategoryLine.Append("&ReportType=MonthTotals\">");
                sbNewCategoryLine.Append((string)category["CategoryName"]);
                sbNewCategoryLine.Append(" Total</a>");
            }

            // Prep the next line
            sbNewCategoryLine.Append("<br />");

            // Add the new link
            litExpenseCategories.Text += sbNewCategoryLine.ToString();
        }
    }

    private void callReport(string category, string reportType)
    {
        if (reportType == "All")
        {
            displayAllReport(category);
        }
        else if (reportType == "Average")
        {
            displayAverageReport(category);
        }
        else if (reportType == "MonthTotals")
        {
            displayMonthTotalsReport(category);
        }
        else if (reportType == "MonthTotal")
        {
            displayAllMonthTotals();
        }
        else if (reportType == "ExpenseTotal")
        {
            displayExpenseMonthTotals();
        }
        else if (reportType == "QOLTotal")
        {
            displayQOLMonthTotals();
        }
        else if (reportType == "HistoricalPercent")
        {
            displayHistoricalPercents();
        }
        else if (reportType == "MonthlyPercent")
        {
            displayMonthlyPercents();
        }
    }

    private void displayAllReport(string category)
    {
        // Create parameter for query
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", category));
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Query for the Expenses
        List<Hashtable> expenses = clsDatabase.ExecuteQuery("EXEC Expenses.p_Expense_SelectAllFromCategory ?, ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Build the Header
        StringBuilder sbHeader = new StringBuilder("<table><tr><th>Date</th><th>Item</th><th>Category</th><th>Amount</th></tr><tr><th>");
        sbHeader.Append(DateTime.Now.ToString("yyyy/MM/dd"));
        sbHeader.Append("</th><th class=\"Left\">Total</th><th></th><th>");
        
        // Build the output
        StringBuilder sbOutput = new StringBuilder();
        decimal total = 0;

        foreach (Hashtable expense in expenses)
        {
            sbOutput.Append("<tr><td>");
            sbOutput.Append(((DateTime)expense["ExpenseDate"]).ToString("yyyy/MM/dd"));
            sbOutput.Append("</td><td>");
            sbOutput.Append((string)expense["ExpenseItem"]);
            sbOutput.Append("</td><td>");
            sbOutput.Append(category);
            sbOutput.Append("</td><td>");
            sbOutput.Append(((decimal)expense["ExpenseAmount"]).ToString("C"));
            sbOutput.Append("</td></tr>");

            total += (decimal)expense["ExpenseAmount"];
        }
        
        // End the table
        sbOutput.Append("</table>");

        // Finish the header
        sbHeader.Append(total.ToString("C"));
        sbHeader.Append("</th></tr>");

        // Set the output
        litReport.Text = sbHeader.ToString() + sbOutput.ToString();
    }

    private void displayAverageReport(string category)
    {
        // Create parameter for query
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", category));
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Query for the Expenses
        List<Hashtable> expenses = clsDatabase.ExecuteQuery("EXEC Expenses.p_Expense_SelectAvgFromCategory ?, ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Build the Header
        StringBuilder sbHeader = new StringBuilder("<table><tr><th>Date</th><th>Item</th><th>Category</th><th>Amount</th></tr>");

        // Build the output
        StringBuilder sbOutput = new StringBuilder();

        foreach (Hashtable expense in expenses)
        {
            sbOutput.Append("<tr><td>");
            sbOutput.Append((int)expense["Year"]);
            sbOutput.Append("-");
            sbOutput.Append((int)expense["Month"]);
            sbOutput.Append("</td><td>");
            sbOutput.Append(category);
            sbOutput.Append(" Average</td><td>");
            sbOutput.Append(category);
            sbOutput.Append("</td><td>");
            sbOutput.Append(((decimal)expense["AverageExpenseAmount"]).ToString("C"));
            sbOutput.Append("</td></tr>");
        }

        // End the table
        sbOutput.Append("</table>");

        // Set the output
        litReport.Text = sbHeader.ToString() + sbOutput.ToString();
    }

    private void displayMonthTotalsReport(string category)
    {
        // Create parameter for query
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", category));
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Query for the Expenses
        List<Hashtable> expenses = clsDatabase.ExecuteQuery("EXEC Expenses.p_Expense_SelectSumFromCategory ?, ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Build the Header
        StringBuilder sbHeader = new StringBuilder("<table><tr><th>Date</th><th>Item</th><th>Category</th><th>Amount</th></tr><tr><th>");
        sbHeader.Append(DateTime.Now.ToString("yyyy/MM/dd"));
        sbHeader.Append("</th><th class=\"Left\">Total</th><th></th><th>");

        // Build the output
        StringBuilder sbOutput = new StringBuilder();
        decimal total = 0;

        foreach (Hashtable expense in expenses)
        {
            sbOutput.Append("<tr><td>");
            sbOutput.Append((int)expense["Year"]);
            sbOutput.Append("-");
            sbOutput.Append((int)expense["Month"]);
            sbOutput.Append("</td><td>");
            sbOutput.Append(category);
            sbOutput.Append(" Total</td><td>");
            sbOutput.Append(category);
            sbOutput.Append("</td><td>");
            sbOutput.Append(((decimal)expense["SumExpenseAmount"]).ToString("C"));
            sbOutput.Append("</td></tr>");

            total += (decimal)expense["SumExpenseAmount"];
        }

        // End the table
        sbOutput.Append("</table>");

        // Finish the header
        sbHeader.Append(total.ToString("C"));
        sbHeader.Append("</th></tr>");

        // Set the output
        litReport.Text = sbHeader.ToString() + sbOutput.ToString();
    }

    private void displayAllMonthTotals()
    {
        // Create parameter for query
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Query for the Expenses
        List<Hashtable> expenses = clsDatabase.ExecuteQuery("EXEC Expenses.p_Expense_SelectMonthTotals ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Build the Header
        StringBuilder sbHeader = new StringBuilder("<table><tr><th>Date</th><th>Item</th><th>Category</th><th>Amount</th></tr><tr><th>");
        sbHeader.Append(DateTime.Now.ToString("yyyy/MM/dd"));
        sbHeader.Append("</th><th class=\"Left\">Total</th><th></th><th>");

        // Build the output
        StringBuilder sbOutput = new StringBuilder();
        decimal total = 0;

        foreach (Hashtable expense in expenses)
        {
            sbOutput.Append("<tr><td>");
            sbOutput.Append((int)expense["Year"]);
            sbOutput.Append("-");
            sbOutput.Append((int)expense["Month"]);
            sbOutput.Append("</td><td>Month Total</td><td>All</td><td>");
            sbOutput.Append(((decimal)expense["SumExpenseAmount"]).ToString("C"));
            sbOutput.Append("</td></tr>");

            total += (decimal)expense["SumExpenseAmount"];
        }

        // End the table
        sbOutput.Append("</table>");

        // Finish the header
        sbHeader.Append(total.ToString("C"));
        sbHeader.Append("</th></tr>");

        // Set the output
        litReport.Text = sbHeader.ToString() + sbOutput.ToString();
    }

    private void displayExpenseMonthTotals()
    {

        // Create parameter for query
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Query for the Expenses
        List<Hashtable> expenses = clsDatabase.ExecuteQuery("EXEC Expenses.p_Expense_SelectExpenseMonthTotals ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Build the Header
        StringBuilder sbHeader = new StringBuilder("<table><tr><th>Date</th><th>Item</th><th>Category</th><th>Amount</th></tr><tr><th>");
        sbHeader.Append(DateTime.Now.ToString("yyyy/MM/dd"));
        sbHeader.Append("</th><th class=\"Left\">Total</th><th></th><th>");

        // Build the output
        StringBuilder sbOutput = new StringBuilder();
        decimal total = 0;

        foreach (Hashtable expense in expenses)
        {
            sbOutput.Append("<tr><td>");
            sbOutput.Append((int)expense["Year"]);
            sbOutput.Append("-");
            sbOutput.Append((int)expense["Month"]);
            sbOutput.Append("</td><td>Expense Total</td><td>All</td><td>");
            sbOutput.Append(((decimal)expense["SumExpenseAmount"]).ToString("C"));
            sbOutput.Append("</td></tr>");

            total += (decimal)expense["SumExpenseAmount"];
        }

        // End the table
        sbOutput.Append("</table>");

        // Finish the header
        sbHeader.Append(total.ToString("C"));
        sbHeader.Append("</th></tr>");

        // Set the output
        litReport.Text = sbHeader.ToString() + sbOutput.ToString();
    }

    private void displayQOLMonthTotals()
    {

        // Create parameter for query
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Query for the Expenses
        List<Hashtable> expenses = clsDatabase.ExecuteQuery("EXEC Expenses.p_Expense_SelectQOLMonthTotals ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Build the Header
        StringBuilder sbHeader = new StringBuilder("<table><tr><th>Date</th><th>Item</th><th>Category</th><th>Amount</th></tr><tr><th>");
        sbHeader.Append(DateTime.Now.ToString("yyyy/MM/dd"));
        sbHeader.Append("</th><th class=\"Left\">Total</th><th></th><th>");

        // Build the output
        StringBuilder sbOutput = new StringBuilder();
        decimal total = 0;

        foreach (Hashtable expense in expenses)
        {
            sbOutput.Append("<tr><td>");
            sbOutput.Append((int)expense["Year"]);
            sbOutput.Append("-");
            sbOutput.Append((int)expense["Month"]);
            sbOutput.Append("</td><td>QOL Total</td><td>All</td><td>");
            sbOutput.Append(((decimal)expense["SumExpenseAmount"]).ToString("C"));
            sbOutput.Append("</td></tr>");

            total += (decimal)expense["SumExpenseAmount"];
        }

        // End the table
        sbOutput.Append("</table>");

        // Finish the header
        sbHeader.Append(total.ToString("C"));
        sbHeader.Append("</th></tr>");

        // Set the output
        litReport.Text = sbHeader.ToString() + sbOutput.ToString();
    }

    private void displayHistoricalPercents()
    {
        // Create parameter for query
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Query for the Expenses
        List<Hashtable> expenses = clsDatabase.ExecuteQuery("EXEC Expenses.p_Expense_SelectHistoricalPercents ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Build the Header
        StringBuilder sbHeader = new StringBuilder("<table><tr><th>Date</th><th>Item</th><th>Category</th><th>Amount</th></tr><tr><th></th><th class=\"Left\">Total</th><th>");

        // Build the output
        StringBuilder sbOutput = new StringBuilder();
        decimal total = 0;

        foreach (Hashtable expense in expenses)
        {
            sbOutput.Append("<tr><td></td><td>");
            sbOutput.Append((string)expense["CategoryName"]);
            sbOutput.Append("</td><td>");
            sbOutput.Append(((decimal)expense["SumExpenseAmount"]).ToString("C"));
            sbOutput.Append("</td><td>");
            sbOutput.Append(((decimal)expense["ExpensePercent"]).ToString("#0.0%"));
            sbOutput.Append("</td></tr>");

            total += (decimal)expense["SumExpenseAmount"];
        }

        // End the table
        sbOutput.Append("</table>");

        // Finish the header
        sbHeader.Append(total.ToString("C"));
        sbHeader.Append("</th><th></th></tr>");

        // Set the output
        litReport.Text = sbHeader.ToString() + sbOutput.ToString();
    }

    private void displayMonthlyPercents()
    {
        // Create parameter for query
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Query for the Expenses
        List<Hashtable> expenses = clsDatabase.ExecuteQuery("EXEC Expenses.p_Expense_SelectMonthlyPercents ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Build the Header
        StringBuilder sbHeader = new StringBuilder("<table><tr><th>Date</th><th>Item</th><th>Category</th><th>Amount</th></tr><tr><th></th><th class=\"Left\">Total</th><th>");

        // Build the output
        StringBuilder sbOutput = new StringBuilder();
        decimal total = 0;

        foreach (Hashtable expense in expenses)
        {
            sbOutput.Append("<tr><td>");
            sbOutput.Append(expense["Year"].ToString());
            sbOutput.Append("-");
            sbOutput.Append(expense["Month"].ToString());
            sbOutput.Append("</td><td>");
            sbOutput.Append((string)expense["CategoryName"]);
            sbOutput.Append("</td><td>");
            sbOutput.Append(((decimal)expense["SumExpenseAmount"]).ToString("C"));
            sbOutput.Append("</td><td>");
            sbOutput.Append(((decimal)expense["ExpensePercent"]).ToString("#0.0%"));
            sbOutput.Append("</td></tr>");

            total += (decimal)expense["SumExpenseAmount"];
        }

        // End the table
        sbOutput.Append("</table>");

        // Finish the header
        sbHeader.Append(total.ToString("C"));
        sbHeader.Append("</th><th></th></tr>");

        // Set the output
        litReport.Text = sbHeader.ToString() + sbOutput.ToString();
    }

    private void showException(string ex)
    {
        litReport.Text = "An exception has occurred. Refresh the report.<br /><br />" + ex;
    }
}