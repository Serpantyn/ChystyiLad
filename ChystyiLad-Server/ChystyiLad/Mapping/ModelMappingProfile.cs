using AutoMapper;
using ChystyiLad.DTO.Comment;
using ChystyiLad.DTO.Follow;
using ChystyiLad.DTO.Like;
using ChystyiLad.DTO.LookUp;
using ChystyiLad.DTO.Post;
using ChystyiLad.DTO.Tab;
using ChystyiLad.DTO.User;
using ChystyiLad.Models;

namespace ChystyiLad.Mapping
{
    public class ModelMappingProfile : Profile
    {
        public ModelMappingProfile()
        {
            #region Follow Mappings

            CreateMap<FollowDto, Follow>();

            #endregion

            #region Like Mappings

            CreateMap<LikeCreateDto, Like>();
            CreateMap<Like, LikeCreateDto>();

            #endregion

            #region Lookup Mappings

            CreateMap<Instrument, InstrumentDto>();
            CreateMap<DifficultyLevel, DifficultyLevelDto>();
            CreateMap<SkillLevel, SkillLevelDto>();

            #endregion

            #region Comment Mappings

            CreateMap<Comment, CommentDto>().ForMember(dest => dest.AuthorUsername,
                opt => opt.MapFrom(src => src.User.Username))
                .ForMember(dest => dest.LikeCount, opt => opt.MapFrom(src => src.Likes.Count));
            CreateMap<CommentDto, Comment>();
            CreateMap<Comment, CommentCreateDto>();
            CreateMap<CommentCreateDto, Comment>();

            #endregion

            #region Tab Mappings

            CreateMap<Tab, TabViewDto>()
                .ForMember(dest => dest.AuthorUsername,
                    opt => opt.MapFrom(src => src.User.Username))
                .ForMember(dest => dest.InstrumentName,
                    opt => opt.MapFrom(src => src.Instrument.InstrumentName))
                .ForMember(dest => dest.DifficultyLevelName,
                    opt => opt.MapFrom(src => src.DifficultyLevel.DifficultyLevelName));
            CreateMap<TabViewDto, Tab>();
            CreateMap<TabCreateDto, Tab>();
            CreateMap<Tab, TabCreateDto>();
            CreateMap<TabUpdateDto, Tab>();
            CreateMap<Tab, TabUpdateDto>();
            #endregion

            #region Post Mappings

            CreateMap<Post, PostViewDto>()
                .ForMember(dest => dest.Created,
                    opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.AuthorUsername,
                    opt => opt.MapFrom(src => src.User.Username))
                .ForMember(dest => dest.LikeCount,
                    opt => opt.MapFrom(src => src.Likes.Count))
                .ForMember(dest => dest.CommentCount,
                    opt => opt.MapFrom(src => src.Comments.Count))
                .ForMember(dest => dest.LinkedTabId, 
                    opt => opt.MapFrom(src => src.TabId))
                .ForMember(dest => dest.LinkedTabName, opt =>
                    opt.MapFrom(src => src.Tab != null ? src.Tab.Title : null))
                .ForMember(dest => dest.IsLikedByCurrentUser, opt => opt.Ignore());
            CreateMap<PostViewDto, Post>();
            CreateMap<PostCreateDto, Post>();
            CreateMap<Post, PostCreateDto>();
            CreateMap<PostUpdateDto, Post>();
            CreateMap<Post, PostUpdateDto>();
            #endregion

            #region User Mappings

            CreateMap<User, UserViewDto>()
                .ForMember(dest => dest.SkillLevelName,
                    opt => opt.MapFrom(src => src.SkillLevel.SkillLevelName))
                .ForMember(dest => dest.FollowersCount,
                    opt => opt.MapFrom(src => src.Followers.Count))
                .ForMember(dest => dest.FollowingCount,
                    opt => opt.MapFrom(src => src.Following.Count))
                .ForMember(dest => dest.PostsCount,
                    opt => opt.MapFrom(src => src.Posts.Count))
                .ForMember(dest => dest.TabsCount,
                    opt => opt.MapFrom(src => src.Tabs.Count));
            CreateMap<UserViewDto, User>();
            CreateMap<UserCreateDto, User>();
            CreateMap<User, UserCreateDto>();
            CreateMap<UserUpdateDto, User>();
            CreateMap<User, UserUpdateDto>();

            #endregion
        }
    }
}
