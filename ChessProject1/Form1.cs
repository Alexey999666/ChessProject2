using ChessProject1.Models;
using ChessProject1.Models.Enums;

namespace ChessProject1
{
    public partial class Form1 : Form
    {
        private ChessBoard chessBoard;
        private TableLayoutPanel uiBoard;

        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            chessBoard = new ChessBoard();
            CreateUIBoard();
            DrawPieces();
        }

        private void CreateUIBoard()
        {
            // Создание визуальной доски (TableLayoutPanel)
            uiBoard = new TableLayoutPanel();
            uiBoard.RowCount = 8;
            uiBoard.ColumnCount = 8;
            uiBoard.Dock = DockStyle.Fill;

            // Добавление клеток
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    var cell = CreateBoardCell(row, col);
                    uiBoard.Controls.Add(cell, col, row);
                }
            }

            this.Controls.Add(uiBoard);
        }

        private Panel CreateBoardCell(int row, int col)
        {
            var panel = new Panel();
            panel.BackColor = (row + col) % 2 == 0 ? Color.LightGray : Color.DarkGray;
            panel.Click += Cell_Click;
            panel.Tag = new Position(row, col); // храним позицию
            return panel;
        }

        private void DrawPieces()
        {
            // Отрисовка фигур на основе chessBoard.Board
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    var piece = chessBoard.Board[row, col];
                    if (piece != null)
                    {
                        DrawPieceOnCell(row, col, piece);
                    }
                }
            }
        }

        private void DrawPieceOnCell(int row, int col, ChessPiece piece)
        {
            // Создание Label с символом фигуры
            var label = new Label();
            label.Text = GetPieceSymbol(piece);
            label.Font = new Font("Arial", 20);
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleCenter;

            // Добавляем на соответствующую клетку
            var cell = uiBoard.GetControlFromPosition(col, row);
            cell.Controls.Add(label);
        }

        private string GetPieceSymbol(ChessPiece piece)
        {
            // Возвращает Unicode символ для фигуры
            switch (piece.Type)
            {
                case PieceType.King: return piece.Color == PieceColor.White ? "♔" : "♚";
                case PieceType.Queen: return piece.Color == PieceColor.White ? "♕" : "♛";
                // ... остальные фигуры
                default: return "";
            }
        }

        private void Cell_Click(object sender, EventArgs e)
        {
            // Обработка клика по клетке
            var cell = (Panel)sender;
            var position = (Position)cell.Tag;

            // Логика выбора и перемещения фигур
        }
    }
}
