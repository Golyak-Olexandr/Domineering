using System;
using System.Collections.Generic;

namespace DomineeringLab3
{
    public enum CellState
    {
        Empty,
        Vertical,
        Horizontal
    }

    public enum Player
    {
        Vertical,
        Horizontal
    }

    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }

    public class Move
    {
        public int Row { get; set; }
        public int Col { get; set; }
    }

    public class GameLogic
    {
        public const int Size = 8;

        public CellState[,] Board { get; }

        public Player HumanPlayer { get; } = Player.Vertical;
        public Player ComputerPlayer => HumanPlayer == Player.Vertical ? Player.Horizontal : Player.Vertical;

        private readonly Random _random = new Random();

        public GameLogic()
        {
            Board = new CellState[Size, Size];
            Reset();
        }

        public void Reset()
        {
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    Board[r, c] = CellState.Empty;
        }

        public Player GetOpponent(Player p)
        {
            return p == Player.Vertical ? Player.Horizontal : Player.Vertical;
        }

        public List<Move> GetLegalMoves(Player player)
        {
            var moves = new List<Move>();

            if (player == Player.Vertical)
            {

                for (int r = 0; r < Size - 1; r++)
                {
                    for (int c = 0; c < Size; c++)
                    {
                        if (Board[r, c] == CellState.Empty &&
                            Board[r + 1, c] == CellState.Empty)
                        {
                            moves.Add(new Move { Row = r, Col = c });
                        }
                    }
                }
            }
            else
            {

                for (int r = 0; r < Size; r++)
                {
                    for (int c = 0; c < Size - 1; c++)
                    {
                        if (Board[r, c] == CellState.Empty &&
                            Board[r, c + 1] == CellState.Empty)
                        {
                            moves.Add(new Move { Row = r, Col = c });
                        }
                    }
                }
            }

            return moves;
        }

        public bool HasAnyMoves(Player player)
        {
            return GetLegalMoves(player).Count > 0;
        }

        public bool IsMoveLegal(Player player, Move move)
        {
            if (move == null)
                return false;

            int r = move.Row;
            int c = move.Col;

            if (r < 0 || r >= Size || c < 0 || c >= Size)
                return false;

            if (player == Player.Vertical)
            {
                if (r >= Size - 1)
                    return false;

                return Board[r, c] == CellState.Empty &&
                       Board[r + 1, c] == CellState.Empty;
            }
            else
            {
                if (c >= Size - 1)
                    return false;

                return Board[r, c] == CellState.Empty &&
                       Board[r, c + 1] == CellState.Empty;
            }
        }

        public bool ApplyMove(Player player, Move move)
        {
            if (!IsMoveLegal(player, move))
                return false;

            int r = move.Row;
            int c = move.Col;

            if (player == Player.Vertical)
            {
                Board[r, c] = CellState.Vertical;
                Board[r + 1, c] = CellState.Vertical;
            }
            else
            {
                Board[r, c] = CellState.Horizontal;
                Board[r, c + 1] = CellState.Horizontal;
            }

            return true;
        }

        public void UndoMove(Player player, Move move)
        {
            int r = move.Row;
            int c = move.Col;

            if (player == Player.Vertical)
            {
                Board[r, c] = CellState.Empty;
                Board[r + 1, c] = CellState.Empty;
            }
            else
            {
                Board[r, c] = CellState.Empty;
                Board[r, c + 1] = CellState.Empty;
            }
        }

        private int Evaluate(Player maximizingPlayer)
        {
            int myMoves = GetLegalMoves(maximizingPlayer).Count;
            int oppMoves = GetLegalMoves(GetOpponent(maximizingPlayer)).Count;
            return myMoves - oppMoves;
        }

        private int Minimax(int depth, Player currentPlayer, Player maximizingPlayer, int alpha, int beta)
        {
            var moves = GetLegalMoves(currentPlayer);
            var opponentMoves = GetLegalMoves(GetOpponent(currentPlayer));

            if (moves.Count == 0 && opponentMoves.Count == 0)
            {
                return 0;
            }

            if (moves.Count == 0)
            {
                if (currentPlayer == maximizingPlayer)
                    return int.MinValue + depth;
                else
                    return int.MaxValue - depth;
            }

            if (depth == 0)
            {
                return Evaluate(maximizingPlayer);
            }

            bool isMaximizing = currentPlayer == maximizingPlayer;
            int bestValue = isMaximizing ? int.MinValue : int.MaxValue;

            foreach (var move in moves)
            {
                ApplyMove(currentPlayer, move);
                int eval = Minimax(depth - 1, GetOpponent(currentPlayer), maximizingPlayer, alpha, beta);
                UndoMove(currentPlayer, move);

                if (isMaximizing)
                {
                    if (eval > bestValue)
                        bestValue = eval;

                    if (eval > alpha)
                        alpha = eval;

                    if (beta <= alpha)
                        break;
                }
                else
                {
                    if (eval < bestValue)
                        bestValue = eval;

                    if (eval < beta)
                        beta = eval;

                    if (beta <= alpha)
                        break;
                }
            }

            return bestValue;
        }

        public Move? GetBestMove(Player aiPlayer, Difficulty difficulty)
        {
            var legalMoves = GetLegalMoves(aiPlayer);
            if (legalMoves.Count == 0)
                return null;

            if (difficulty == Difficulty.Easy)
            {
                int idx = _random.Next(legalMoves.Count);
                return legalMoves[idx];
            }

            int depth = difficulty switch
            {
                Difficulty.Medium => 3,
                Difficulty.Hard => 5,
                _ => 3
            };

            int bestValue = int.MinValue;
            Move? bestMove = null;
            int alpha = int.MinValue;
            int beta = int.MaxValue;

            foreach (var move in legalMoves)
            {
                ApplyMove(aiPlayer, move);
                int eval = Minimax(depth - 1, GetOpponent(aiPlayer), aiPlayer, alpha, beta);
                UndoMove(aiPlayer, move);

                if (eval > bestValue || bestMove == null)
                {
                    bestValue = eval;
                    bestMove = move;
                }

                if (eval > alpha)
                    alpha = eval;
            }

            if (difficulty == Difficulty.Medium && legalMoves.Count > 1)
            {
                if (_random.NextDouble() < 0.3)
                {
                    int idx = _random.Next(legalMoves.Count);
                    return legalMoves[idx];
                }
            }

            return bestMove;
        }
    }
}