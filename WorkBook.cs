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
        /// <summary>
        /// Helper that wraps Excel interop for opening workbooks, reading header
        /// columns and extracting row data. Requires Excel to be installed.
        /// </summary>
        private Workbook ExWBook;
        private Worksheet wrkSht;
        private Microsoft.Office.Interop.Excel.Application exApp;
        public WorkBook()
        { }





        /// <summary>
        /// Open an Excel workbook and select the named worksheet.
        /// </summary>
        /// <param name="file_path">Full path to the Excel file.</param>
        /// <param name="sheetName">Worksheet name to open, defaults to "Results".</param>
        /// <returns>Task that resolves to true on success, false on error.</returns>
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

        /// <summary>
        /// Read the header row from <paramref name="startRow"/> between <paramref name="startCol"/>
        /// and the last non-empty column and return the column names.
        /// </summary>
        /// <param name="startCol">One-based starting column index.</param>
        /// <param name="startRow">One-based starting row index for the header.</param>
        /// <returns>Task resolving to a list of column name strings.</returns>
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




        /// <summary>
        /// Determine the number of populated rows starting at <paramref name="startRow"/>.
        /// </summary>
        /// <param name="startRow">One-based starting row to inspect.</param>
        /// <returns>Number of rows found, or -1 if none detected.</returns>
        public int FindNoRows(int startRow)
        {

            for (int i = startRow; i < wrkSht.Rows.Count; i++)
            {
                
                if (wrkSht.Rows.Cells[i,1].value2 == null || wrkSht.Rows.Cells[i, 1].value2 == 0 && wrkSht.Rows.Cells[i, 2].value2 == 0)
                { return i-(startRow + 1); }
                
            }
            return -1;
        }

        /// <summary>
        /// Determine the number of populated columns starting at <paramref name="startCol"/>.
        /// </summary>
        /// <param name="startCol">One-based starting column to inspect.</param>
        /// <param name="startRow">Row index used to detect empty cells.</param>
        /// <returns>Index of the last populated column, or -1 on failure.</returns>
        public int FindNoCols(int startCol, int startRow)
        {

            for (int i = startCol; i < wrkSht.Columns.Count; i++)
            {

                
                if (wrkSht.Columns.Cells[startRow, i].value2 == null)
                { return i - (startCol); }

            }
            return -1;
        }


        /// <summary>
        /// Read rows of data from the worksheet between the start column/row and the detected end.
        /// Each row is returned as a list of strings (cells).
        /// </summary>
        /// <param name="startCol">One-based starting column index.</param>
        /// <param name="startRow">One-based starting row index for data rows.</param>
        /// <returns>Task resolving to a list of rows, each row a list of string values.</returns>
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

        /// <summary>
        /// Close the Excel application associated with this instance. Safe to call
        /// if the workbook was not opened.
        /// </summary>
        public void CloseWorkBook()
        {
                       
            
                if (exApp != null)
                {
                    exApp.Quit();


                }

            
        }






    }
}


