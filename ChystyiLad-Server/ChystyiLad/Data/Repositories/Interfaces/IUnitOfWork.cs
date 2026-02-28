using Microsoft.EntityFrameworkCore.Storage;

namespace ChystyiLad.Data.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public IDifficultyLevelRepository DifficultyLevelRepository { get; }
        public IInstrumentRepository InstrumentRepository { get; }
        public ISkillLevelRepository SkillLevelRepository { get; }
        public ILikeRepository LikeRepository { get; }
        public ICommentRepository CommentRepository { get; }
        public IUserRepository UserRepository { get; }
        public ITabRepository TabRepository { get; }
        public IFollowRepository FollowRepository { get; }
        public IPostRepository PostRepository { get; }

        Task CommitAsync();

        void Rollback();

        IDbContextTransaction BeginTransaction();
    }
}
