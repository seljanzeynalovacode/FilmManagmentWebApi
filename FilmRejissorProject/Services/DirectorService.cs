using FilmRejissorProject.Dtos;
using FilmRejissorProject.Mappers.Interfaces;
using FilmRejissorProject.Models;
using FilmRejissorProject.Repostories.Interfaces;
using FilmRejissorProject.Services.Interfaces;

namespace FilmRejissorProject.Services
{
    public class DirectorService : IDirectorService
    {
        private readonly IDirectorRepostory _directorRepostory;
        private readonly IDirectorMapper _mapper;

        public  DirectorService(IDirectorRepostory directorRepostory, IDirectorMapper directorMapper)
        {
            _directorRepostory = directorRepostory;
            _mapper = directorMapper;
        }

        public async Task<DirectorReadDto> CreateDirectorAsync(DirectorCreateDto directorCreateDto)
        {
            
            var director = _mapper.MapToModel(directorCreateDto);
            var createdDirector = await _directorRepostory.CreateDirectorAsync(director);
            return _mapper.MapToReadDto(createdDirector);
        }

        public async Task<bool> DeleteDirectorAsync(int id)
        {
            return await _directorRepostory.DeleteDirectorAsync(id);
        }

        public async Task<IEnumerable<DirectorReadDto>> GetAllDirectorsAsync()
        {
            var directors = await _directorRepostory.GetAllDirectorsAsync();

            // 🔥 DƏYİŞİKLİK: Tam IEnumerable standartına uyğun olaraq siyahı mapper metodun çağırıldı
            return _mapper.MapToReadDtoList(directors.ToList());
        }

        public async Task<DirectorReadDto> GetDirectorByIdAsync(int id)
        {
            var director = await _directorRepostory.GetDirectorByIdAsync(id);
            if (director == null)
            {
                return null;
            }
            return _mapper.MapToReadDto(director);
        }

        public async Task<DirectorReadDto> UpdateDirectorAsync(int id, DirectorCreateDto directorCreateDto)
        {
            // 🔥 DƏYİŞİKLİK: Yenə manual mapper metodları tətbiq olundu
            var director = _mapper.MapToModel(directorCreateDto);
            director.Id = id;
            var updatedDirector = await _directorRepostory.UpdateDirectorAsync(director);
            if (updatedDirector == null)
            {
                return null;
            }
            return _mapper.MapToReadDto(updatedDirector);
        }
    }
}