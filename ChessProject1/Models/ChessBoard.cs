using ChessProject1.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessProject1.Models
{
    public class ChessBoard
    {
        public ChessPiece[,] Board { get; private set; }

        public ChessBoard()
        {
            Board = new ChessPiece[8, 8];
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            // Расстановка фигур в начальную позицию
            // Белые фигуры
            Board[0, 0] = new ChessPiece(PieceType.Rook, PieceColor.White);
            Board[0, 1] = new ChessPiece(PieceType.Knight, PieceColor.White);
            // ... и так все фигуры

            // Черные фигуры
            Board[7, 0] = new ChessPiece(PieceType.Rook, PieceColor.Black);
            // ... и т.д.
        }

        //public bool MovePiece(Position from, Position to)
        //{
        //    // Логика перемещения фигур
        //    // Проверка правил хода
        //}
    }

    public class Position
    {
        public int Row { get; set; }
        public int Column { get; set; }

        public Position(int row, int column)
        {
            Row = row;
            Column = column;
        }
    }
}
