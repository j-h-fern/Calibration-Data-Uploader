using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Threading;


namespace Cal_db_app
{
    public class DbConn
    {
        /// <summary>
        /// Database connection wrapper used by the app. Uses an OLE DB provider
        /// to run SQL queries and return results. Other components set the
        /// `input` SQL string and call these methods to execute queries.
        /// </summary>
        private string connectionnString { get; set; }

        private OleDbConnection conn;

        public List<string> colName { get; private set; }
        public OleDbDataAdapter dataAdapter { get; private set; }
        public DataSet ds { get; private set; }
        public string input { get; set; }
        private bool lck;
        



        /// <summary>
        /// Create a new <see cref="DbConn"/> using the given OLE DB connection string.
        /// </summary>
        /// <param name="_connectionString">OLE DB connection string for the target database.</param>
        public DbConn(string _connectionString)
        {
            connectionnString = _connectionString;

            conn = new OleDbConnection(connectionnString);
            lck = false;

        }






        /// <summary>
        /// Execute the SQL currently present in <see cref="input"/> and return rows as arrays of strings.
        /// This method uses a Task wrapper but runs synchronous OleDb operations internally.
        /// </summary>
        /// <returns>A Task that resolves to a list of string arrays (rows) or null on error.</returns>
        public Task<List<string[]>> Query()
        {
            Task<List<string[]>> T = Task<List<string[]>>.Factory.StartNew(() =>
            {
                try
                {
                    conn.Open();
                    OleDbDataReader reader = createCommand();
                    List<string[]> output = new List<string[]>();
                    getColnames(reader);

                    while (reader.Read())
                    {
                        var noCol = reader.FieldCount;

                        string[] arr = new string[noCol];
                        for (var i = 0; i <= noCol - 1; i++)
                        {

                            var col = reader.GetValue(i);
                            if (col != null)
                            {
                                arr[i] = col.ToString();
                            }
                        }
                        output.Add(arr);
                    }
                    reader.Close();
                    conn.Close();

                    if(output.Count == 0)
                    {
                        throw new Exception("No result Found");
                    }
                    return output;
                }

                catch (Exception e)
                {
                    Console.WriteLine(e);
                    conn.Close();
                    return null;

                }



            });

            return T;



        }
        /// <summary>
        /// Synchronous overload that executes the SQL in <see cref="input"/> and returns rows.
        /// </summary>
        /// <param name="test">Unused parameter (kept for historical compatibility).</param>
        /// <returns>List of string arrays representing rows, or null on failure.</returns>
        public List<string[]> Query(string test)
        {
           
            
                try
                {
                    conn.Open();
                    OleDbDataReader reader = createCommand();
                    List<string[]> output = new List<string[]>();
                    getColnames(reader);

                    while (reader.Read())
                    {
                        var noCol = reader.FieldCount;

                        string[] arr = new string[noCol];
                        for (var i = 0; i <= noCol - 1; i++)
                        {

                            var col = reader.GetValue(i);
                            if (col != null)
                            {
                                arr[i] = col.ToString();
                            }
                        }
                        output.Add(arr);
                    }
                    reader.Close();
                    conn.Close();

                    if (output.Count == 0)
                    {
                        throw new Exception("No result Found");
                    }
                    return output;
                }

                catch (Exception e)
                {
                    Console.WriteLine(e);
                    conn.Close();
                    return null;

                }



         

           



        }
        // loads string in the Db input variable to the DB
        /// <summary>
        /// Execute a non-query SQL statement held in <see cref="input"/> (typically an INSERT/UPDATE).
        /// Returns true on success, false on OleDbException.
        /// </summary>
        /// <returns>Task resolving to success (true/false).</returns>
        public Task<bool> InsertQuery() 
        {
            try
            {
                OleDbCommand command = new OleDbCommand(input);
                command.Connection = conn;
                conn.Open();
                command.ExecuteNonQuery();
                conn.Close();

                return (Task.FromResult(true));
            }
            catch (OleDbException)
            {

                conn.Close();
                return Task.FromResult(false);

            }
            

        }


        /// <summary>
        /// Run the SQL in <see cref="input"/> and fill an internal DataSet (used by UI data grids).
        /// </summary>
        /// <returns>Task resolving to true on success, false on failure.</returns>
        public Task<bool> dataGridQuery()
        {
            Task<bool> T = Task<bool>.Factory.StartNew(()=>
            {
                
                try
                {
                    dataAdapter = new OleDbDataAdapter(input, conn);
                    ds = new DataSet();
                    conn.Open();
                    dataAdapter.Fill(ds, "query");
                    conn.Close();

                    return true;
                }
                catch (OleDbException)
                {

                    conn.Close();
                    return false;
                    
                }


            });
            return T;

            



        }
        

        /// <summary>
        /// Populate the public `colName` list from the provided <see cref="OleDbDataReader"/>'s schema.
        /// </summary>
        /// <param name="reader">Open <see cref="OleDbDataReader"/> with results available.</param>
        public void getColnames(OleDbDataReader reader)
        {

            var table = reader.GetSchemaTable();
            
            colName = new List<string>();
            foreach(DataRow value in table.Rows)
            {
                 colName.Add(value[0].ToString());
                
                
                
            }
                
            

        }

        /// <summary>
        /// Create and execute an <see cref="OleDbCommand"/> using the current <see cref="input"/>
        /// and return the reader for consumption by callers.
        /// </summary>
        /// <returns>An open <see cref="OleDbDataReader"/>; caller should close it when done.</returns>
        public OleDbDataReader createCommand()
        {
            
            OleDbDataReader reader = null;
            OleDbCommand command = new OleDbCommand(input);
            command.Connection = conn;
            reader = command.ExecuteReader();

            return reader;

        }
        

        public void testQuery(string input)
        {

                conn.Open();
                OleDbDataReader reader = null;
                OleDbCommand command = new OleDbCommand(input);
                command.Connection = conn;
                reader = command.ExecuteReader();
                int noRow = reader.Depth;
                Console.WriteLine(noRow);

            while (reader.Read())
                {
                    

                for (var i = 0; i <= reader.FieldCount-1; i++)
                    {

                        var col = reader.GetValue(i);
                        if(col != null)
                        {
                            Console.Write($"|{col}");
                        }
                    }
                    Console.WriteLine();
                }
                reader.Close();
                conn.Close();
            

        }

        /// <summary>
        /// Toggle an internal lock flag used by callers to coordinate operations.
        /// </summary>
        public  void Toggledblock()
        {
            lck = !lck;
        }

        /// <summary>
        /// Busy-check the internal lock flag. Blocks while locked and returns the final value.
        /// </summary>
        /// <returns>Current value of the lock flag after any blocking wait.</returns>
        public bool CheckLock()
        {
            while (lck) { }
            return lck;
        }

    }


    
}
