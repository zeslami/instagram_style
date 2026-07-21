using MySocialApp.DataLayer.Model;

namespace MySocialApp.DataLayer
{
    public class ChatMessageRepository : GenericRepository<Message>, IChatMessageRepository
    {
        private readonly AppDbContext _context;

        public ChatMessageRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
