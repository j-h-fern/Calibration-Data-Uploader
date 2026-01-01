using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Sen_load
{
    internal class WorkBook
    {
        private Workbook ExWBook;
        private Worksheet wrkSht;
        private Microsoft.Office.Interop.Excel.Application exApp;
        public WorkBook()
        { }





        public  Task<bool> OpenDoc(string file_path, string sheetName = "Results")
        {
            exApp = null;

            try
            {
                exApp = new Microsoft.Office.Interop.Excel.Application();

                this.ExWBook = exApp.Workbooks.Open(file_path);
                this.wrkSht = (Worksheet)ExWBook.Worksheets[sheetName];




                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"\nError message: {ex.Message}\n\n" +
                $"Details:\n\n{ex.StackTrace}");
                return Task.FromResult(false);
            }



        }

        public Task<List<string>> GetColumns(int startCol, int startRow)
        {
            List<string> results = new List<string>();
            int endCol = FindNoCols(startCol,startRow);

            
            Range values = wrkSht.Range[$"{GetAlpha.Alpha(startCol)}{startRow}", $"{GetAlpha.Alpha(endCol)}{startRow}"];

            foreach (var v in values.Value2)
            {
                results.Add(v.ToString());
            }
            return Task.FromResult(results);
        }




        public int FindNoRows(int startRow)
        {

            for (int i = startRow; i < wrkSht.Rows.Count; i++)
            {
                
                if (wrkSht.Rows.Cells[i,1].value2 == null || wrkSht.Rows.Cells[i, 1].value2 == 0 && wrkSht.Rows.Cells[i, 2].value2 == 0)
                { return i-(startRow + 1); }
                
            }
            return -1;
        }

        public int FindNoCols(int startCol, int startRow)
        {

            for (int i = startCol; i < wrkSht.Columns.Count; i++)
            {

                
                if (wrkSht.Columns.Cells[startRow, i].value2 == null)
                { return i - (startCol); }

            }
            return -1;
        }


        public  Task<List<List<string>>> GetResults(int startCol, int startRow)
        {
            int noEntries= this.FindNoRows(startRow) + startRow;
            int endCol = FindNoCols(startCol, startRow);

            List<List<string>> results = new List<List<string>>();

            for (int i = startRow; i <= noEntries; i++)
            {

                Range values = wrkSht.Range[$"{GetAlpha.Alpha(startCol)}{i}",$"{GetAlpha.Alpha(endCol)}{i}"];
                
                List<string> result = new List<string>();
                foreach (var v in values.Value2)
                {
                    result.Add(v.ToString());

                    

                }
                results.Add(result);


            }
            return Task.FromResult(results);

        }

        public void CloseWorkBook()
        {
                       
            
                if (exApp != null)
                {
                    exApp.Quit();


                }

            
        }






    }
}


