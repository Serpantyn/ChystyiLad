using ChystyiLad.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace ChystyiLad.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        #region private

        private readonly ChystyiLadContext _chystyiLadContext;
        private IDifficultyLevelRepository _difficultyLevelRepository;
        private IInstrumentRepository _instrumentRepository;
        private ISkillLevelRepository _skillLevelRepository;
        private ILikeRepository _likeRepository;
        private ICommentRepository _commentRepository;
        private IUserRepository _userRepository;
        private ITabRepository _tabRepository;
        private IFollowRepository _followRepository;
        private IPostRepository _postRepository;

        #endregion 

        public UnitOfWork(ChystyiLadContext applicationContext)
        {
            _chystyiLadContext = applicationContext;
        }

        public IDifficultyLevelRepository DifficultyLevelRepository
        {
            get
            {
                return _difficultyLevelRepository = _difficultyLevelRepository
                        ?? new DifficultyLevelRepository(_chystyiLadContext);
            }
        }

        public IInstrumentRepository InstrumentRepository
        {
            get
            {
                return _instrumentRepository = _instrumentRepository
                        ?? new InstrumentRepository(_chystyiLadContext);
            }
        }

        public ISkillLevelRepository SkillLevelRepository
        {
            get
            {
                return _skillLevelRepository = _skillLevelRepository
                        ?? new SkillLevelRepository(_chystyiLadContext);
            }
        }

        public ILikeRepository LikeRepository
        {
            get
            {
                return _likeRepository = _likeRepository
                        ?? new LikeRepository(_chystyiLadContext);
            }
        }

        public ICommentRepository CommentRepository
        {
            get
            {
                return _commentRepository = _commentRepository
                        ?? new CommentRepository(_chystyiLadContext);
            }
        }

        public IUserRepository UserRepository
        {
            get
            {
                return _userRepository = _userRepository
                        ?? new UserRepository(_chystyiLadContext);
            }
        }

        public ITabRepository TabRepository
        {
            get
            {
                return _tabRepository = _tabRepository
                        ?? new TabRepository(_chystyiLadContext);
            }
        }

        public IFollowRepository FollowRepository
        {
            get
            {
                return _followRepository = _followRepository
                        ?? new FollowRepository(_chystyiLadContext);
            }
        }

        public IPostRepository PostRepository
        {
            get
            {
                return _postRepository = _postRepository
                        ?? new PostRepository(_chystyiLadContext);
            }
        }

        public async Task CommitAsync()
        {
            await _chystyiLadContext.SaveChangesAsync();
        }

        public void Rollback()
        {
            _chystyiLadContext.Dispose();
        }

        public IDbContextTransaction BeginTransaction()
        {
            return _chystyiLadContext.Database.BeginTransaction();
        }
    }
}
