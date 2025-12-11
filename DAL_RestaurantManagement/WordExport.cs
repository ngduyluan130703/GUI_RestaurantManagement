using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Word = Microsoft.Office.Interop.Word;

namespace DAL_RestaurantManagement
{
    public class WordExport
    {
        Word.Application _app;
        Word.Document _doc;
        object _path;
        public WordExport(string path, bool createApp)
        {
            _path = path;
            _app = new Word.Application();
            _app.Visible = createApp;
            object obj = System.Reflection.Missing.Value;
            _doc = _app.Documents.Add(ref _path, ref obj, ref obj, ref obj);
        }

        public void WriteDataTable(DataTable dataTable, int index)
        {
            Word.Table tbl = _doc.Tables[index];
            int numberOfRow = dataTable.Rows.Count;
            int numberOfCol = dataTable.Columns.Count;
            for (int i = 0; i < numberOfRow; ++i)
            {
                object obj = System.Reflection.Missing.Value;
                tbl.Rows.Add(obj);
                for (int j = 0; j < numberOfCol; ++j)
                {
                    tbl.Cell(i + 2, j + 1).Range.Text = dataTable.Rows[i][j].ToString();
                }
            }
        }

        public void WriteFields(Dictionary<string, string> values)
        {
            foreach (Word.Field field in _doc.Fields)
            {
                string fieldName = field.Code.Text.Substring(11, field.Code.Text.IndexOf("\\") - 12).Trim();
                if (values.ContainsKey(fieldName))
                {
                    field.Select();
                    _app.Selection.TypeText(values[fieldName]);
                }
            }
        }
    }
}
