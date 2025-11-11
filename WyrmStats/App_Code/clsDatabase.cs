using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.OleDb;
using System.Collections;
using System.Collections.Generic;

public class clsDatabase
{
	public clsDatabase()
	{
		
	}

    public static int ExecuteNonQuery(string sqlCommand, List<OleDbParameter> parameters, string connectionString)
    {
        using (OleDbConnection dbConnection = new OleDbConnection(connectionString))
        {
            OleDbCommand dbCommand = new OleDbCommand(sqlCommand, dbConnection);

            // Add the parameters
            foreach (OleDbParameter parameter in parameters)
            {
                dbCommand.Parameters.Add(parameter);
            }

            // Execute the command
            dbConnection.Open();
            return dbCommand.ExecuteNonQuery();
        }
    }

    public static List<Hashtable> ExecuteQuery(string sqlCommand, List<OleDbParameter> parameters, string connectionString)
    {
        using (OleDbConnection dbConnection = new OleDbConnection(connectionString))
        {
            // Open the connection and create the command
            dbConnection.Open();
            OleDbCommand dbCommand = new OleDbCommand(sqlCommand, dbConnection);

            // Add the parameters
            foreach (OleDbParameter parameter in parameters)
            {
                dbCommand.Parameters.Add(parameter);
            }

            // Create List that will return the results
            List<Hashtable> results = new List<Hashtable>();

            // Create reader object to execute the SQL Command
            OleDbDataReader dbReader = dbCommand.ExecuteReader();

            // Loop through results and add to a HashTable to insert into the results
            while (dbReader.Read())
            {
                Hashtable result = new Hashtable();

                for (int iColumns = 0; iColumns < dbReader.FieldCount; iColumns++)
                {
                    result.Add(dbReader.GetName(iColumns), dbReader[iColumns]);
                }

                results.Add(result);
            }

            return results;
        }
    }
}