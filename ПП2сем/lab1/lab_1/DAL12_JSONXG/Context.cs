using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using GREPO;

namespace DAL12_JSONXG
{
    public class JSONXGContext : IDisposable
    {
        FileStream fs;
        public List<WSref> WSRefs { get; private set; }
        public List<Comment> Comments
        {
            get
            {
                List<Comment> rc = new List<Comment>();
                this.WSRefs.ForEach(wsref => { wsref.Comments?.ForEach(comment => rc.Add(comment)); });
                return rc;
            }
        }

        private JSONXGContext(string FileName)
        {
            if (!File.Exists(FileName))
            {
                this.fs = new FileStream(FileName, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
                JsonSerializer.SerializeAsync<List<WSref>>(this.fs, this.WSRefs = new List<WSref>()).Wait();
            }
            else
            {
                this.fs = new FileStream(FileName, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
                this.WSRefs = this.Load();
            }
        }
        public static JSONXGContext Create(string FileName) { return new JSONXGContext(FileName); }
        private List<WSref> Load()
        {
            this.fs.Seek(0, SeekOrigin.Begin);
            List<WSref>? wsrefs = JsonSerializer.DeserializeAsync<List<WSref>?>(fs).Result;
            return (wsrefs == null) ? new List<WSref>() : wsrefs;
        }
        public int SaveChanges()
        {
            this.fs.Seek(0, SeekOrigin.Begin);
            JsonSerializer.SerializeAsync<List<WSref>>(this.fs, this.WSRefs == null ? new List<WSref>() : this.WSRefs);
            return 1;
        }
        private int MaxWSRefsId()
        {
            int rc = 0;
            if (this.WSRefs.Count > 0) rc = this.WSRefs.Max(wsref => wsref.Id);
            return rc;
        }
        public bool addWSRef(WSref wsref)
        {
            wsref.Id = MaxWSRefsId() + 1;
            this.WSRefs.Add(wsref);
            return true;
        }
        private int MaxCommentsId()
        {
            int maxId = 0;
            foreach(var wsref in WSRefs)
            {
                if (wsref.Comments != null && wsref.Comments.Count > 0)
                {
                    int currentMaxId = wsref.Comments.Max(comment => comment.Id);
                    if (currentMaxId > maxId)
                    {
                        maxId = currentMaxId;
                    }
                }
            }

            return maxId;
            /*int rc = 0;
            int? m = 0;
            this.WSRefs.ForEach(wsref => {
                m = wsref.Comments.Max(comment => comment.Id);
                rc = (m != null && m > rc) ? (int)m : rc;
            });
            return rc;*/
        }
        public bool addComment(Comment comment)
        {
            bool rc = false;
            int idx = this.WSRefs.FindIndex(wsref => wsref.Id == comment.WSrefId);
            if (rc = (idx >= 0))
            {
                comment.Id = this.MaxCommentsId() + 1;
                this.WSRefs[idx].Comments.Add(comment);
            }
            return rc;
        }
        public void Dispose() { fs.Dispose(); }
    }
}
