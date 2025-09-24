using ChessProject1.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessProject1.Models
{
    public class ChessPiece
    {
        public PieceType Type { get; set; }
        public PieceColor Color { get; set; }
        public bool HasMoved { get; set; } = false; // для рокировки и первого хода пешки

        public ChessPiece(PieceType type, PieceColor color)
        {
            Type = type;
            Color = color;
        }
        public bool IsEmpty()
        {
            return Type == PieceType.None;
        }
        public static ChessPiece Empty()
        {
            return new ChessPiece(PieceType.None, PieceColor.None);
        }
        public ChessPiece Clone()
        {
            return new ChessPiece(this.Type, this.Color)
            {
                HasMoved = this.HasMoved
            };
        }

        // Можно добавить методы получения доступных ходов
        //public List<Position> GetPossibleMoves(Position currentPosition)
        //{
        //    // логика расчета ходов
        //}
    }
}
