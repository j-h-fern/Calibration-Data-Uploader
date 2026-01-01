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
        private string connectionnString { get; set; }

        private OleDbConnection conn;

        public List<string> colName { get; private set; }
        public OleDbDataAdapter dataAdapter { get; private set; }
        public DataSet ds { get; private set; }
        public string input { get; set; }
        private bool lck;
        



        public DbConn(string _connectionString)

        {
            connectionnString = _connectionString;

            conn = new OleDbConnection(connectionnString);
            lck = false;

        }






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
        

        public void getColnames(OleDbDataReader reader)
        {

            var table = reader.GetSchemaTable();
            
            colName = new List<string>();
            foreach(DataRow value in table.Rows)
            {
                 colName.Add(value[0].ToString());
                
                
                
            }
                
            

        }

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

        public  void Toggledblock()
        {
            lck = !lck;
        }

        public bool CheckLock()
        {
            while (lck) { }
            return lck;
        }

    }


    
}
