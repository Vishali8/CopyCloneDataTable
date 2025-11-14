using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopyCloneDataTable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string connectionString = "data source = (localdb)\\MSSQLLocalDB; database = StudentDB; integrated security = SSPI";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter dataAdapter = new SqlDataAdapter("SELECT * FROM StudentDetails", connection);
                    DataTable originalDataTable = new DataTable();
                    dataAdapter.Fill(originalDataTable);
                    Console.WriteLine("original data table: ");
                    foreach (DataRow row in originalDataTable.Rows)
                    {
                        Console.WriteLine(row[0] + ", " + row[1] + ", " + row[2]);
                    }
                    DataTable Copydatatable = originalDataTable.Copy();
                    Console.WriteLine("\nCopied data table: ");
                    if (Copydatatable != null)
                    {
                        foreach (DataRow row in Copydatatable.Rows)
                        {
                            Console.WriteLine(row[0] + ", " + row[1] + ", " + row[2]);
                        }
                    }
                    DataTable cloneddatatable = originalDataTable.Clone();
                    Console.WriteLine("\nAfter cloning");
                    if (cloneddatatable.Rows.Count > 0)
                    {
                        foreach (DataRow row in cloneddatatable.Rows)
                        {
                            Console.WriteLine(row[0] + ", " + row[1] + ", " + row[2]);
                        }
                    }
                    else
                    {
                        Console.WriteLine("cloneDataTable is Empty");
                        Console.WriteLine("Adding Data to cloneDataTable");
                        cloneddatatable.Rows.Add(101, "Test1", "Test1@dotnettutorial.net", "1234567890");
                        cloneddatatable.Rows.Add(101, "Test2", "Test1@dotnettutorial.net", "1234567890");
                        foreach (DataRow row in cloneddatatable.Rows)
                        {
                            Console.WriteLine(row[0] + ", " + row[1] + ", " + row[2]);
                        }
                    }
                    Console.WriteLine("\nusing delete method:");
                    Console.WriteLine("Deleting 1 row: ");

                    foreach (DataRow row in originalDataTable.Rows)
                    {
                        if (Convert.ToInt32(row[0]) == 101)
                        {
                            row.Delete();
                            Console.WriteLine("row with id =101 is deleted");
                        }                       
                    }
                    originalDataTable.AcceptChanges();
                    Console.WriteLine("After deletion: ");
                    foreach(DataRow row in originalDataTable.Rows)
                    {
                        Console.WriteLine(row[0] + ", " + row[1] + ", " + row[2]);
                    }
                    Console.WriteLine("\nExecuting reject changes: ");
                    foreach (DataRow row in originalDataTable.Rows)
                    {
                        if (Convert.ToInt32(row["ID"]) == 102)
                        {
                            row.Delete();
                            Console.WriteLine("row with id =102 is deleted");
                        }                        
                    }
                    originalDataTable.RejectChanges();
                    Console.WriteLine("rollbacking the changes: ");
                    foreach (DataRow row in originalDataTable.Rows)
                    {
                        Console.WriteLine(row[0] + ", " + row[1] + ", " + row[2]);
                    }
                  
                    Console.WriteLine("\nusing remove method: ");
                    foreach(DataRow row in originalDataTable.Select())
                    {
                        if (Convert.ToInt32(row[0]) == 102)
                        {
                            originalDataTable.Rows.Remove(row);
                            Console.WriteLine("row with id =102 is deleted");
                        }
                    }
                    Console.WriteLine("After deletion: ");
                    foreach (DataRow row in originalDataTable.Rows)
                    {
                        Console.WriteLine(row[0] + ", " + row[1] + ", " + row[2]);
                    }
                }
            }
            catch(Exception ex) 
            { 
                Console.WriteLine(ex.Message);
            }
            Console.ReadKey();
        }
    }
}
