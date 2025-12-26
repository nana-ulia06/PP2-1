using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GREPO;

namespace DAL12_JSONXG
{
    public interface IRepository :  IRepository<WSref, Comment> { }
    public class Repository : IRepository
    { 
        private readonly JSONXGContext context;
        private readonly string fileName = "WSRef_G.json";

        public Repository()
        {
            context = JSONXGContext.Create(fileName);
        }

        public List<Comment> getAllComment()
        {
            return context.Comments == null ? new List<Comment>() : context.Comments;
        }
        public List<WSref> getAllWSRef()
        {
            return context.WSRefs == null ? new List<WSref>() : context.WSRefs;
        }
        public bool addWSRef(WSref wsref)
        {
            bool rc = false;

            if (wsref != null && context.WSRefs != null)
            {
                wsref.Id = context.WSRefs.Any() ? context.WSRefs.Max(w => w.Id) + 1 : 1;
                context.WSRefs.Add(wsref);
                rc = context.SaveChanges() > 0;
            }

            return rc;
        }
        public bool addComment(Comment comment)
        {
            bool rc = false;

            if (comment != null && context.WSRefs != null && context.WSRefs.Count > 0)
            {
                var wsref = context.WSRefs.FirstOrDefault(w => w.Id == comment.WSrefId);

                if (wsref != null)
                {
                    wsref.Comments ??= new List<Comment>();
                    wsref.Comments.Add(comment);
                    rc = true;
                }
            }

            return rc;
        }
        public Comment? GetCommentById(int id)
        {
            return context.Comments.FirstOrDefault(c => c.Id == id);
        }
        public void Dispose() { }
    }
}
