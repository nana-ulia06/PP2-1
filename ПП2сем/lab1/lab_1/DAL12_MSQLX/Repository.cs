using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using REPO;

namespace DAL12_MSSQLX
{
    public class Repository : IRepository
    {
        MSSQLContext context;
        private Repository()
        {
            this.context = new MSSQLContext();
        }
        public static IRepository Create() { return new Repository(); }
        public List<Comment> getAllComment()
        {
            List<Comment> rc = new List<Comment>();
            if (this.context.Comments != null)
            {
                rc.AddRange(this.context.Comments);
            }
            return rc;
        }
        public List<WSRef> getAllWSRef()
        {
            List<WSRef> rc = new List<WSRef>();
            if (this.context.WSRefs != null)
            {
                rc.AddRange(this.context.WSRefs);
            }
            return rc;
        }
        public bool addWSRef(WSRef wsref)
        {
            bool rc = false;
            if (this.context.WSRefs != null)
            {
                context.Database.BeginTransaction();
                context.WSRefs.Add(wsref);
                rc = (context.SaveChanges() > 0);
                WSRef x = context.WSRefs.OrderByDescending(e => e.Id).First();
                context.Database.CommitTransaction();
            }
            return rc;
        }
        public bool addComment(Comment comment)
        {
            bool rc = false;
            if (this.context.Comments != null)
            {
                context.Database.BeginTransaction();
                context.Comments.Add(comment);
                rc = (context.SaveChanges() > 0);
                Comment x = context.Comments.OrderByDescending(e => e.Id).First();
                context.Database.CommitTransaction();
            }
            return rc;
        }

        public void Dispose()
        {
            this.context.Dispose();
        }
    }
}
