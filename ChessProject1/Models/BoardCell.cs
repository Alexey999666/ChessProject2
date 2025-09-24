using ChessProject1.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessProject1.Models
{
    public class BoardCell
    {
        // 1. Позиция на доске (логика)
        public int Row { get; set; }
        public int Column { get; set; }

        // 2. Ссылка на фигуру (логика)
        public ChessPiece Piece { get; set; }

        // 3. Ссылка на визуальный элемент (UI)
        public Control UIControl { get; set; }

        // 4. Дополнительные свойства
        public bool IsSelected { get; set; }
        public bool IsHighlighted { get; set; }
        public Color OriginalColor { get; set; }

        public BoardCell(int row, int column)
        {
            Row = row;
            Column = column;
            Piece = null; // Изначально пустая клетка
            IsSelected = false;
            IsHighlighted = false;
        }

        // Методы для удобства
        public bool IsEmpty()
        {
            return Piece == null || Piece.Type == PieceType.None;
        }

        public bool HasPieceOfColor(PieceColor color)
        {
            return !IsEmpty() && Piece.Color == color;
        }
    }
}
