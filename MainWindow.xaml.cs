using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Diagnostics;
using System.Threading.Tasks;

namespace DomineeringLab3
{
    public partial class MainWindow : Window
    {
        private GameLogic _game;
        private Button[,] _buttons;
        private Difficulty _currentDifficulty = Difficulty.Easy;

        public MainWindow()
        {
            InitializeComponent();
            _game = new GameLogic();
            CreateBoard();
            UpdateBoard();
            UpdateStatus("Ваша черга. Оберіть верхню клітинку вертикального доміно.");
        }

        private void CreateBoard()
        {
            BoardGrid.Children.Clear();
            _buttons = new Button[GameLogic.Size, GameLogic.Size];

            for (int r = 0; r < GameLogic.Size; r++)
            {
                for (int c = 0; c < GameLogic.Size; c++)
                {
                    var btn = new Button
                    {
                        Margin = new Thickness(1),
                        FontSize = 20,
                        FontWeight = FontWeights.Bold,
                        Tag = (r, c)
                    };
                    btn.Click += CellButton_Click;
                    _buttons[r, c] = btn;
                    BoardGrid.Children.Add(btn);
                }
            }
        }

        private void UpdateBoard()
        {
            for (int r = 0; r < GameLogic.Size; r++)
            {
                for (int c = 0; c < GameLogic.Size; c++)
                {
                    var btn = _buttons[r, c];
                    var state = _game.Board[r, c];

                    switch (state)
                    {
                        case CellState.Empty:
                            btn.Content = "";
                            btn.Background = (r + c) % 2 == 0
                                ? new SolidColorBrush(Color.FromRgb(230, 230, 230))
                                : new SolidColorBrush(Color.FromRgb(200, 200, 200));
                            break;

                        case CellState.Vertical:
                            btn.Content = "V";
                            btn.Background = new SolidColorBrush(Color.FromRgb(135, 206, 250));
                            break;

                        case CellState.Horizontal:
                            btn.Content = "H";
                            btn.Background = new SolidColorBrush(Color.FromRgb(250, 160, 160));
                            break;
                    }
                }
            }
        }

        private void UpdateStatus(string text)
        {
            StatusTextBlock.Text = text;
        }

        private void SetUiEnabled(bool enabled)
        {
            this.IsEnabled = enabled;
        }

        private bool IsGameOver(out string message)
        {
            bool humanCanMove = _game.HasAnyMoves(_game.HumanPlayer);
            bool computerCanMove = _game.HasAnyMoves(_game.ComputerPlayer);

            if (!humanCanMove && !computerCanMove)
            {
                message = "Немає доступних ходів ні в кого. Це НІЧИЯ!";
                return true;
            }

            if (!humanCanMove)
            {
                message = "Ви не можете зробити хід. Переміг комп'ютер.";
                return true;
            }

            if (!computerCanMove)
            {
                message = "Комп'ютер не може зробити хід. Ви перемогли!";
                return true;
            }

            message = "";
            return false;
        }

        private void ShowGameOverDialog(string message)
        {
            SetUiEnabled(true);

            MessageBoxResult result = MessageBox.Show(
                message + "\n\nБажаєте почати нову гру?",
                "Гра завершена!",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                _game.Reset();
                UpdateBoard();
                UpdateStatus("Нова гра. Ваша черга. Оберіть верхню клітинку вертикального доміно.");
            }
            else
            {
                Application.Current.Shutdown();
            }
        }

        private async Task FinishIfGameOverAfterHumanAsync()
        {
            if (IsGameOver(out string msg))
            {
                UpdateBoard();
                ShowGameOverDialog(msg);
            }
            else
            {
                UpdateStatus("Хід комп'ютера...");
                SetUiEnabled(false);

                Move computerMove = await ComputerMove();

                if (computerMove != null)
                {
                    _game.ApplyMove(_game.ComputerPlayer, computerMove);
                }

                SetUiEnabled(true);

                UpdateBoard();
                FinishIfGameOverAfterComputer();
            }
        }

        private void FinishIfGameOverAfterComputer()
        {
            if (IsGameOver(out string msg))
            {
                UpdateBoard();
                ShowGameOverDialog(msg);
            }
            else
            {
                UpdateStatus("Ваша черга. Оберіть верхню клітинку вертикального доміно.");
            }
        }

        private async void CellButton_Click(object sender, RoutedEventArgs e)
        {
            if (!this.IsEnabled) return;

            var button = (Button)sender;
            var (row, col) = ((int, int))button.Tag;

            var move = new Move { Row = row, Col = col };

            if (!_game.IsMoveLegal(_game.HumanPlayer, move))
            {
                UpdateStatus("Невірний хід. Оберіть верхню клітинку вертикального доміно (дві вільні клітинки по вертикалі).");
                return;
            }

            _game.ApplyMove(_game.HumanPlayer, move);
            UpdateBoard();

            await FinishIfGameOverAfterHumanAsync();
        }

        private async Task<Move> ComputerMove()
        {
            var moveTask = Task.Run(() => _game.GetBestMove(_game.ComputerPlayer, _currentDifficulty));

            Move bestMove = await moveTask;

            await Task.Delay(200);

            return bestMove;
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            _game.Reset();
            UpdateBoard();
            UpdateStatus("Нова гра. Ваша черга. Оберіть верхню клітинку вертикального доміно.");
        }

        private void DifficultyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DifficultyComboBox.SelectedItem is ComboBoxItem item)
            {
                string tag = item.Tag as string ?? "Easy";
                _currentDifficulty = tag switch
                {
                    "Medium" => Difficulty.Medium,
                    "Hard" => Difficulty.Hard,
                    _ => Difficulty.Easy
                };
            }
        }
    }
}