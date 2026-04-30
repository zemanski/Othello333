using Othello.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Othello.Control
{
    internal class GameDB
    {
        private readonly string saves;

        public GameDB(string savesPath = "saves")
        {
            saves = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, savesPath);
            Directory.CreateDirectory(saves);
        }

        public string SaveGame(OGame game, string saveName)
        {
            string ID = Guid.NewGuid().ToString();
            string path = Path.Combine(saves, $"{ID}.txt");

            string[] lines =
            {
                saveName,
                DateTime.Now.ToString(),
                game.CurrentPlayer.ToString(),
                OBoard.Serialize(game.Board)
            };

            File.WriteAllLines(path, lines);
            return ID;
        }

        public OGame LoadGame(string ID)
        {
            string path = Path.Combine(saves, $"{ID}.txt");
            if (!File.Exists(path)) return null;
            string[] lines = File.ReadAllLines(path);
            if (lines.Length < 4) throw new Exception($"Save file corrupt: <4 lines in game ID: {ID}.");
            if (lines[2].Trim() != "Black" && lines[2].Trim() != "White") throw new Exception($"Save file corrupt: {lines[2].Trim()} is not a valid player");
            CellState player = lines[2].Trim() == "Black" ? CellState.Black : CellState.White;
            OBoard board = OBoard.Deserialize(lines[3].Trim());
            return OGame.FromState(board, player);
        }

        private static int CountChar(string s, char c)
        {
            int count = 0;
            foreach (char ch in s) if (ch == c) count++;
            return count;
        }

        public List<SavedGameInfo> GetAllSaves()
        {
            List<SavedGameInfo> savedGames = new List<SavedGameInfo>();
            foreach (string path in Directory.GetFiles(saves, "*.txt"))
            {
                string[] lines = File.ReadAllLines(path);
                string boardState = lines[3].Trim();
                savedGames.Add(new SavedGameInfo
                {
                    SaveID = Path.GetFileNameWithoutExtension(path).ToString(),
                    SaveName = lines[0].Trim(),
                    SavedAt = DateTime.Parse(lines[1].Trim()),
                    CurrentTurn = lines[2].Trim(),
                    BlackScore = CountChar(boardState, 'B'),
                    WhiteScore = CountChar(boardState, 'W')
                });
            }
            return savedGames;
        }

        public void DeleteSave(int saveId)
        {
            string path = Path.Combine(saves, $"{saveId}.txt");
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
