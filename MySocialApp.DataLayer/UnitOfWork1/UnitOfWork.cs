//using MySocialApp.DataLayer.Interfaces;
using MySocialApp.DataLayer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySocialApp.DataLayer
{
    public class UnitOfWork : IDisposable
    {
        private readonly AppDbContext _context;

        public IUserRepository Users { get; }
        public IPostRepository Posts { get; }
        public ICommentRepository Comments { get; }
        public ILikeRepository Likes { get; }
        public IFollowRequestRepository FollowRequests { get; }
        public IPostMediaRepository PostMedias { get; }
        public ITagRepository Tags { get; }
<<<<<<< HEAD
        public IChatMessageRepository ChatMessages { get; private set; }

        public INotificationRepository Notifications { get; }
=======

>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
        public UnitOfWork(AppDbContext context,
                          IUserRepository users,
                          IPostRepository posts,
                          ICommentRepository comments,
                          ILikeRepository likes,
                          IFollowRequestRepository followRequests,
                          IPostMediaRepository postMedias,
<<<<<<< HEAD
                          ITagRepository tags,
                          IChatMessageRepository chatMessages,
                          INotificationRepository notifications)
=======
                          ITagRepository tags)
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
        {
            _context = context;
            Users = users;
            Posts = posts;
            Comments = comments;
            Likes = likes;
            FollowRequests = followRequests;
            PostMedias = postMedias;
            Tags = tags;
<<<<<<< HEAD
            ChatMessages = chatMessages;
            Notifications = notifications;
=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

<<<<<<< HEAD

=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}

<<<<<<< HEAD


=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
