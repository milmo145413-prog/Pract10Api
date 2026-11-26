using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<(List<UserDTO> Items, int TotalCount)> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            var items = await _repository.GetAllAsync(page, pageSize, ct);
            var total = await _repository.CountAsync(ct);
            return (_mapper.Map<List<UserDTO>>(items), total);
        }

        public async Task<UserDTO?> GetByIdAsync(int id, CancellationToken ct)
        {
            var user = await _repository.GetByIdAsync(id, ct);
            return user is null ? null : _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO> CreateAsync(CreateUserDTO dto, CancellationToken ct)
        {
            var user = _mapper.Map<User>(dto);
            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();
            return _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO?> UpdateAsync(int id, UpdateUserDTO dto, CancellationToken ct)
        {
            var user = await _repository.GetByIdAsync(id, ct);
            if (user is null) return null;

            _mapper.Map(dto, user);
            _repository.Update(user);
            await _repository.SaveChangesAsync();
            return _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO?> PatchAsync(int id, PatchUserDTO dto, CancellationToken ct)
        {
            var user = await _repository.GetByIdAsync(id, ct);
            if (user is null) return null;

            if (dto.Usersname is not null) user.Usersname = dto.Usersname;
            if (dto.Password_hash is not null) user.Password_hash = dto.Password_hash;
            if (dto.Email is not null) user.Email = dto.Email;
            if (dto.Role_id is not null) user.Role_id = dto.Role_id.Value;

            _repository.Update(user);
            await _repository.SaveChangesAsync();
            return _mapper.Map<UserDTO>(user);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var user = await _repository.GetByIdAsync(id, ct);
            if (user is null) return false;

            _repository.Remove(user);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}