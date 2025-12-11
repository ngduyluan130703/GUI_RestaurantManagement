using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace DAL_RestaurantManagement
{
    public class ExportHoaDon
    {

        private dynamic application;
        private dynamic document;
        private object pathFile;

        public ExportHoaDon() { }

        public ExportHoaDon(string path)
        {
            this.pathFile = path;
            this.application = Activator.CreateInstance(Type.GetTypeFromProgID("Word.Application"));
            this.application.Visible = false;

            object missing = Type.Missing;
            this.document = this.application.Documents.Add(ref this.pathFile, ref missing, ref missing, ref missing);
        }

        public void WriteFields(Dictionary<string, string> values)
        {
            foreach (dynamic field in this.document.Fields)
            {
                string fieldName = field.Code.Text.Substring(11, field.Code.Text.IndexOf("\\") - 12).Trim();
                if (values.ContainsKey(fieldName))
                {
                    field.Select();
                    this.application.Selection.TypeText(values[fieldName]);
                }
            }
        }

        public void WriteTable(DataTable dataTable, int indexTable)
        {
            dynamic tableWord = this.document.Tables[indexTable];

            int lenrow = dataTable.Rows.Count;
            int lencol = dataTable.Columns.Count;

            for (int i = 0; i < lenrow; i++)
            {
                tableWord.Rows.Add();
                for (int j = 0; j < lencol; j++)
                {
                    tableWord.Cell(i + 2, j + 1).Range.Text = dataTable.Rows[i][j].ToString();
                }
            }
        }

        public void ShowWord()
        {
            this.application.Visible = true;
        }
    }
}
