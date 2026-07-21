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
        public IChatMessageRepository ChatMessages { get; private set; }

        public INotificationRepository Notifications { get; }
        public UnitOfWork(AppDbContext context,
                          IUserRepository users,
                          IPostRepository posts,
                          ICommentRepository comments,
                          ILikeRepository likes,
                          IFollowRequestRepository followRequests,
                          IPostMediaRepository postMedias,
                          ITagRepository tags,
                          IChatMessageRepository chatMessages,
                          INotificationRepository notifications)
        {
            _context = context;
            Users = users;
            Posts = posts;
            Comments = comments;
            Likes = likes;
            FollowRequests = followRequests;
            PostMedias = postMedias;
            Tags = tags;
            ChatMessages = chatMessages;
            Notifications = notifications;
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }


        public void Dispose()
        {
            _context.Dispose();
        }
    }
}



