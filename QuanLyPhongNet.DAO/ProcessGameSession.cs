using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using QuanLyPhongNet.DTO;
using QuanLyPhongNet.Common;
using Microsoft.EntityFrameworkCore;

namespace QuanLyPhongNet.DAO
{
    public class ProcessGameSession
    {
        private QuanLyPhongNetDbContext _dbContext;

        public ProcessGameSession(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<GameSession> LoadAllGameSessions()
        {
            try
            {
                // Load dữ liệu từ bảng GameSessions trong database
                var sessions = _dbContext.GameSessions
                    .OrderByDescending(gs => gs.StartTime)
                    .ToList();
                
                Console.WriteLine($"Debug: Loaded {sessions.Count} GameSessions from database");
                return sessions;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi load GameSessions: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return new List<GameSession>();
            }
        }

        public void SaveGameSession(GameSession session)
        {
            try
            {
                // Lưu GameSession vào database
                _dbContext.GameSessions.Add(session);
                _dbContext.SaveChanges();
                Console.WriteLine($"Đã lưu GameSession: {session.ClientName} - {session.UserName} vào database");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lưu GameSession: {ex.Message}");
                throw;
            }
        }

        public GameSession GetGameSessionById(int sessionId)
        {
            try
            {
                return _dbContext.GameSessions.FirstOrDefault(gs => gs.SessionID == sessionId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy GameSession: {ex.Message}");
                return null;
            }
        }

        public List<GameSession> GetGameSessionsByUserName(string userName)
        {
            try
            {
                return _dbContext.GameSessions
                    .Where(gs => gs.UserName == userName)
                    .OrderByDescending(gs => gs.StartTime)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy GameSessions theo UserName: {ex.Message}");
                return new List<GameSession>();
            }
        }

        public List<GameSession> GetGameSessionsByClientName(string clientName)
        {
            try
            {
                return _dbContext.GameSessions
                    .Where(gs => gs.ClientName == clientName)
                    .OrderByDescending(gs => gs.StartTime)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy GameSessions theo ClientName: {ex.Message}");
                return new List<GameSession>();
            }
        }
    }
}
