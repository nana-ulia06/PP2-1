using GREPO;

namespace DAL12_MSSQLXG
{
    public class Repository : IRepository<WSref, Comment>
    {
        private readonly MSSQLXGContext context;
        public Repository()
        {
            context = new MSSQLXGContext();
        }
        public List<Comment> getAllComment()
        {
            return context.Comments.ToList();
        }
        public List<WSref> getAllWSRef()
        {
            return context.WSRefs.ToList();
        }
        public bool addWSRef(WSref wsRef)
        {
            try
            {
                context.Add(wsRef);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении WSRef: {ex.Message}");
                return false;
            }
        }
        public bool addComment(Comment comment)
        {
            try
            {
                context.Add(comment);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении комментария: {ex.Message}");
                return false;
            }
        }
        public Comment? GetCommentById(int id)
        {
            return context.Comments.FirstOrDefault(c => c.Id == id);
        }
        public void Dispose()
        {
            context.Dispose();
        }
    }
}