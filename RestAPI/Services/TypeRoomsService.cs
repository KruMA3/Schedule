using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    /// <summary>
    /// Сервис для работы с типами помещений.
    /// </summary>
    public class TypeRoomsService
    {
        private readonly ScheduleDbContext _context;

        public TypeRoomsService(ScheduleDbContext context) => _context = context;

        /// <summary>
        /// Получает список всех типов помещений.
        /// </summary>
        public async Task<List<TypeRooms>> GetAllAsync()
        {
            return await _context.TypeRooms
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Получает тип помещения по идентификатору.
        /// </summary>
        public async Task<TypeRooms?> GetByIdAsync(int id)
        {
            return await _context.TypeRooms
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        /// <summary>
        /// Создаёт новый тип помещения.
        /// </summary>
        public async Task<TypeRooms> CreateAsync(TypeRooms model)
        {
            var typeRoom = new TypeRooms
            {
                TypeName = model.TypeName
            };

            _context.TypeRooms.Add(typeRoom);
            await _context.SaveChangesAsync();

            return typeRoom;
        }

        /// <summary>
        /// Обновляет данные существующего типа помещения.
        /// </summary>
        public async Task<bool> UpdateAsync(int id, TypeRooms model)
        {
            var typeRoom = await _context.TypeRooms.FindAsync(id);

            if (typeRoom == null)
                return false;

            typeRoom.TypeName = model.TypeName;

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Удаляет тип помещения.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var typeRoom = await _context.TypeRooms.FindAsync(id);

            if (typeRoom == null)
                return false;

            _context.TypeRooms.Remove(typeRoom);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
