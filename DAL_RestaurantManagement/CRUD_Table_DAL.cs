using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_RestaurantManagement
{
    public class CRUD_Table_DAL
    {
        private Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();

        public CRUD_Table_DAL()
        {
        }
        public IQueryable<_Table> GetAllTables()
        {
            return from table in db._Tables select table;
        }
        public IQueryable<Tag> GetTagsByTableId(string tableId)
        {
            var query = from tableDetail in db.Table_details
                        join tag in db.Tags on tableDetail.id_tag equals tag.id_tag
                        where tableDetail.id_table == tableId
                        select tag;

            return query;
        }
        public void AddTableTag(string tableId, string tagId)
        {
            var tableTag = new Table_detail
            {
                id_table = tableId,
                id_tag = tagId
            };
            db.Table_details.InsertOnSubmit(tableTag);
            db.SubmitChanges();
        }

        public void RemoveTableTag(string tableId, string tagId)
        {
            var tableTag = db.Table_details
                .SingleOrDefault(td => td.id_table == tableId && td.id_tag == tagId);

            if (tableTag != null)
            {
                db.Table_details.DeleteOnSubmit(tableTag);
                db.SubmitChanges();
            }
            else
            {
                throw new Exception("Không tìm thấy mối quan hệ giữa bàn và loại bàn.");
            }
        }
    }
}
