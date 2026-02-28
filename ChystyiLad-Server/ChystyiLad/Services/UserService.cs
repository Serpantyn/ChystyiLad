using AutoMapper;
using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.DTO.User;
using ChystyiLad.Models;
using ChystyiLad.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<UserViewDto> CreateUserAsync(UserCreateDto dto)
        {
            var existingUser = await _unitOfWork.UserRepository.GetUserByUsernameAsync(dto.Username);
            if (existingUser != null)
            {
                throw new ValidationException("Username is already taken.");
            }

            var newUser = _mapper.Map<User>(dto);

            newUser.RegistrationDate = DateOnly.FromDateTime(DateTime.UtcNow);
            newUser.LastLogin = DateTime.UtcNow;
            newUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            _unitOfWork.UserRepository.Add(newUser);
            await _unitOfWork.CommitAsync();

            return await GetUserByIdAsync(newUser.Id);
        }

        public async Task DeleteUserAsync(long userId, long authTestUserId)
        {
            if (userId != authTestUserId)
            {
                throw new ValidationException("You are not authorized to delete this user.");
            }

            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return;
            }

            _unitOfWork.UserRepository.Remove(user);
            await _unitOfWork.CommitAsync();
        }

        public async Task<IEnumerable<UserViewDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.UserRepository.GetAllUsersWithDetailsAsync();
            return _mapper.Map<IEnumerable<UserViewDto>>(users);
        }

        public async Task<UserViewDto> GetUserByIdAsync(long userId)
        {
            var user = await _unitOfWork.UserRepository.GetUserWithDetailsAsync(userId);
            if (user == null)
            {
                return null;
            }
            return _mapper.Map<UserViewDto>(user);
        }

        public async Task UpdateUserAsync(long userId, UserUpdateDto dto, long authTestUserId)
        {
            if (userId != authTestUserId)
            {
                throw new ValidationException("You are not authorized to update this profile.");
            }

            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new ValidationException("User not found.");
            }

            _mapper.Map(dto, user);

            _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.CommitAsync();
        }
    }
}
