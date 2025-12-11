using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_RestaurantManagement
{
    public class CRUD_Tag_DAL
    {
        private Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();
        public IQueryable<Tag> getAllTags()
        {
            return from rows in db.Tags select rows;
        }

        public void AddTag(string tagId, string tagName)
        {
            var newTag = new Tag
            {
                id_tag = tagId,
                _name = tagName
            };

            db.Tags.InsertOnSubmit(newTag);
            db.SubmitChanges();
        }
        public void UpdateTag(string tagId, string tagName)
        {
            var tag = db.Tags.SingleOrDefault(t => t.id_tag == tagId);
            if (tag != null)
            {
                tag._name = tagName;
                db.SubmitChanges();
            }
            else
            {
                throw new Exception("Không tìm thấy Tag với mã đã cung cấp.");
            }
        }
        public void DeleteTag(string tagId)
        {
            var tagToDelete = db.Tags.SingleOrDefault(t => t.id_tag == tagId);
            if (tagToDelete != null)
            {
                db.Tags.DeleteOnSubmit(tagToDelete);
                db.SubmitChanges();
            }
            else
            {
                throw new Exception("Không tìm thấy Tag với mã đã cung cấp.");
            }
        }
        public List<Tag> GetListTags()
        {
            return db.Tags.ToList();
        }

    }
}
