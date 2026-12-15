using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    /// <summary>
    /// Сервис для работы с помещениями.
    /// </summary>
    public class RoomsService
    {
        private readonly ScheduleDbContext _context;

        public RoomsService(ScheduleDbContext context) => _context = context;

        /// <summary>
        /// Получает список всех помещений.
        /// </summary>
        public async Task<List<Rooms>> GetAllAsync()
        {
            return await _context.Rooms
                .AsNoTracking()
                .Include(r => r.TypeRooms)
                .Include(r => r.Sectors)
                .ToListAsync();
        }

        /// <summary>
        /// Получает помещение по идентификатору.
        /// </summary>
        public async Task<Rooms?> GetByIdAsync(int id)
        {
            return await _context.Rooms
                .AsNoTracking()
                .Include(r => r.TypeRooms)
                .Include(r => r.Sectors)
                .FirstOrDefaultAsync(r => r.Id == id);  
        }

        /// <summary>
        /// Создаёт новое помещение.
        /// </summary>
        public async Task<Rooms> CreateAsync(Rooms model)
        {
            _context.Rooms.Add(model);
            await _context.SaveChangesAsync();

            return model;
        }

        /// <summary>
        /// Обновляет данные существующего помещения.
        /// </summary>
        public async Task<bool> UpdateAsync(int id, Rooms model)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return false;

            room.Number = model.Number;
            room.CountPlace = model.CountPlace;
            room.TypeRoomsId = model.TypeRoomsId;
            room.SectorsId = model.SectorsId;

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Удаляет помещение.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return false;

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
