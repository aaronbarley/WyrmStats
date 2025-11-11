using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Data.OleDb;
using System.Web.Configuration;

public partial class EditExpenses : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                clearDatesAndBoxes();
                populateCategories();
                refreshList();
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    private void populateCategories()
    {
        // Create parameter for query
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Query for each category
        List<Hashtable> results = clsDatabase.ExecuteQuery("EXEC Expenses.p_Category_Select ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Display the categories
        foreach (Hashtable result in results)
        {
            lstCategory.Items.Add(new ListItem(result["CategoryName"].ToString(), result["CategoryID"].ToString()));
        }
    }

    private void clearDatesAndBoxes()
    {
        txtBeginDate.Text = DateTime.Now.Year.ToString() + "/01/01";
        txtEndDate.Text = DateTime.Now.Year.ToString() + "/12/31";
        lblError.Text = "";
        lblMessage.Text = "";
        txtDateEntry.Text = "";
        txtItemEntry.Text = "";
        txtAmountEntry.Text = "";
        divEditBoxes.Visible = false;
    }

    private bool verifyDates()
    {
        try
        {
            DateTime.Parse(txtBeginDate.Text);
            DateTime.Parse(txtEndDate.Text);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private void refreshList()
    {
        // Check the dates are valid
        if (verifyDates())
        {
            // Clear the current items
            lstExpenses.Items.Clear();

            // Create the parameters
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));
            parameters.Add(new OleDbParameter("?", DateTime.Parse(txtBeginDate.Text)));
            parameters.Add(new OleDbParameter("?", DateTime.Parse(txtEndDate.Text)));

            // Select the expenses
            List<Hashtable> results = clsDatabase.ExecuteQuery("EXEC Expenses.p_Expense_Select ?, ?, ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

            // Display the expenses
            foreach (Hashtable result in results)
            {
                lstExpenses.Items.Add(new ListItem(((DateTime)result["ExpenseDate"]).ToString("yyyy/MM/dd") + " | " + result["ExpenseItem"], ((DateTime)result["ExpenseDate"]).ToString() + "$|$" + result["ExpenseItem"]));
            }
        }
        else
        {
            lblError.Text = "The entered dates were not valid Date items.";
        }
    }

    private void showExpense()
    {
        // Extract the selected item's value
        // 0=date, 1=item
        string[] selectedItem = lstExpenses.SelectedValue.Split(new string[] { "$|$" }, StringSplitOptions.None);

        // Query for its info
        string date = null;
        string item = "";
        int category = 0;
        string amount = "0";

        // Create the parameters
        List<OleDbParameter> parameters = new List<OleDbParameter>();
        parameters.Add(new OleDbParameter("?", DateTime.Parse(selectedItem[0])));
        parameters.Add(new OleDbParameter("?", selectedItem[1]));
        parameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

        // Select the expense
        List<Hashtable> results = clsDatabase.ExecuteQuery("EXEC Expenses.p_Expense_SpecificSelect ?, ?, ?;", parameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

        // Set the values of the expense
        foreach (Hashtable result in results)
        {
            date = ((DateTime)result["ExpenseDate"]).ToString("yyyy/MM/dd");
            item = (string)result["ExpenseItem"];
            category = int.Parse(result["ExpenseCategory"].ToString());
            amount = ((decimal)result["ExpenseAmount"]).ToString("C");
        }

        // Display in panel
        divEditBoxes.Visible = true;
        hidOldDate.Value = date;
        hidOldItem.Value = item;
        txtDateEntry.Text = date;
        txtItemEntry.Text = item;
        lstCategory.SelectedValue = category.ToString();
        txtAmountEntry.Text = amount;
    }

    private void updateExpense()
    {
        // Check decimal is entered well
        decimal amount;
        if (decimal.TryParse(txtAmountEntry.Text, System.Globalization.NumberStyles.Currency, null, out amount))
        {
            // Prepare the parameters
            List<OleDbParameter> expenseParameters = new List<OleDbParameter>();
            expenseParameters.Add(new OleDbParameter("?", DateTime.Parse(txtDateEntry.Text)));
            expenseParameters.Add(new OleDbParameter("?", DateTime.Parse(hidOldDate.Value)));
            expenseParameters.Add(new OleDbParameter("?", txtItemEntry.Text));
            expenseParameters.Add(new OleDbParameter("?", hidOldItem.Value));
            expenseParameters.Add(new OleDbParameter("?", byte.Parse(lstCategory.SelectedValue)));
            expenseParameters.Add(new OleDbParameter("?", amount));
            expenseParameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

            // Update the Expense
            clsDatabase.ExecuteNonQuery("EXEC Expenses.p_Expense_Update ?, ?, ?, ?, ?, ?, ?;", expenseParameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

            // Update row
            //using (WyrmStatsDataContext wyrmDB = new WyrmStatsDataContext())
            //{
            //    wyrmDB.sp_updateExpense(DateTime.Parse(txtDateEntry.Text), DateTime.Parse(hidOldDate.Value), hidOldItem.Value, txtItemEntry.Text, (byte)(lstCategory.SelectedIndex + 1), amount, (string)Session["theDude"]);
            //}

            // Refresh the list
            divEditBoxes.Visible = false;
            refreshList();

            // Inform user of success
            lblMessage.Text = "The expense was updated successfully.";
        }
        else
        {
            // Correct the user
            txtAmountEntry.Focus();
            lblMessage.Text = "Amount was entered incorrectly. Please correct and try again.";
        }
    }

    private void deleteExpense()
    {
        using (WyrmStatsDataContext wyrmDB = new WyrmStatsDataContext())
        {
            // Prepare the parameters
            List<OleDbParameter> expenseParameters = new List<OleDbParameter>();
            expenseParameters.Add(new OleDbParameter("?", DateTime.Parse(txtDateEntry.Text)));
            expenseParameters.Add(new OleDbParameter("?", txtItemEntry.Text));
            expenseParameters.Add(new OleDbParameter("?", (string)Session["theDude"]));

            // Delete the Expense
            clsDatabase.ExecuteNonQuery("EXEC Expenses.p_Expense_Delete ?, ?, ?;", expenseParameters, WebConfigurationManager.AppSettings["WyrmStatsConnectionString"]);

            // Inform user of success and refresh list.
            refreshList();
            divEditBoxes.Visible = false;
            lblMessage.Text = "The expense was successfully deleted.";
        }
    }

    private void clearMessages()
    {
        lblError.Text = "";
        lblMessage.Text = "";
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        try
        {
            clearMessages();

            clearDatesAndBoxes();
            refreshList();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            clearMessages();

            updateExpense();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            clearMessages();

            deleteExpense();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    protected void lstExpenses_SelectedIndexChanged(object sender, EventArgs eventArgs)
    {
        try
        {
            clearMessages();

            showExpense();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        try
        {
            clearMessages();

            divEditBoxes.Visible = false;
            refreshList();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
}