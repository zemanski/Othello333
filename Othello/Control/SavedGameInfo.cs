using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Othello.Control
{
    public class SavedGameInfo
    {
        public string SaveID { get; set; }
        public string SaveName { get; set; }
        public int BlackScore { get; set; }
        public int WhiteScore { get; set; }
        public string CurrentTurn { get; set; }   // "Black" or "White"
        public DateTime SavedAt { get; set; }
    }
}
