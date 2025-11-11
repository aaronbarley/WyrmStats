using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Data.OleDb;
using System.Web.Configuration;

public partial class Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        txtUser.Focus();
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            // Create the parameters
            List<OleDbParameter> parameters = new List<OleDbParameter>();
            parameters.Add(new OleDbParameter("?", txtUser.Text));
            parameters.Add(new OleDbParameter("?", txtPass.Text));

            // Execute the SQL Command
            List<Hashtable> results = clsDatabase.ExecuteQuery("EXEC dbo.p_AuthenticateUser ?, ?;", parameters, WebConfigurationManager.AppSettings["WyrmAuthConnectionString"]);

            // Grab the result
            foreach (Hashtable result in results)
            {
                if ((bool)result["UserFound"])
                {
                    // Set the session variable and bring to the home page
                    Session["theDude"] = txtUser.Text;
                    Response.Redirect("Default.aspx");
                }
                else
                {
                    lblError.Text = "Authentication failed!";
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = "Authentication failed!";
            lblError.Text = ex.Message;
        }
    }
}