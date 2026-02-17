using Android.App;
using Android.OS;
using Android.Widget;
using System;
using System.Timers;
using Android.Content;

namespace FINAL_PROJECT_MODULE_3
{
    [Activity(Label = "MainGame", MainLauncher = false)]
    public class MainGame : Activity
    {
        private const int gridSize = 3;
        private int score = 0;
        private int timerSeconds = 30;
        private Timer timer;
        private ImageButton[,] gameGrid = new ImageButton[gridSize, gridSize];
        private Point ufoPosition;
        private Random random = new Random();

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.MainGame);

            InitializeGameGrid();
            StartTimer();
            PlaceGameElements();
        }

        private void InitializeGameGrid()
        {
            GridLayout gridLayout = FindViewById<GridLayout>(Resource.Id.gridLayout1);

            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    int buttonId = Resources.GetIdentifier($"imageButton{row * gridSize + col + 1}", "id", PackageName);
                    gameGrid[row, col] = FindViewById<ImageButton>(buttonId);
                    gameGrid[row, col].SetImageResource(Resource.Drawable.tiles);
                    gameGrid[row, col].Click += OnTileClicked;
                }
            }
        }

        private void StartTimer()
        {
            timer = new Timer(1000);
            timer.Elapsed += OnTimerElapsed;
            timer.Start();
        }

        private void OnTimerElapsed(object sender, ElapsedEventArgs e)
        {
            RunOnUiThread(() =>
            {
                timerSeconds--;
                UpdateTimer();

                if (timerSeconds <= 0)
                {
                    timer.Stop();
                    GameOver();
                }
            });
        }

        private void UpdateTimer()
        {
            TextView timerLabel = FindViewById<TextView>(Resource.Id.timerLabel);
            timerLabel.Text = $"TIMER: {timerSeconds}";
        }

        private void UpdateScore(int points)
        {
            score += points;
            TextView scoreLabel = FindViewById<TextView>(Resource.Id.scoreLabel);
            scoreLabel.Text = $"SCORE: {score}";
        }

        private void PlaceGameElements()
        {
            ClearGrid();
            ufoPosition = PlaceElement("ufo");
            PlaceElement("moon");

            int enemyCount = random.Next(1, 3);
            for (int i = 0; i < enemyCount; i++)
            {
                PlaceElement("enemy");
            }

            int starCount = random.Next(1, 4);
            for (int i = 0; i < starCount; i++)
            {
                PlaceElement("star");
            }
        }

        private void ClearGrid()
        {
            foreach (var button in gameGrid)
            {
                button.SetImageResource(Resource.Drawable.tiles);
                button.Tag = null;
            }
        }

        private Point PlaceElement(string elementType)
        {
            Point position;
            do
            {
                int row = random.Next(gridSize);
                int col = random.Next(gridSize);
                if (gameGrid[row, col].Tag == null)
                {
                    gameGrid[row, col].Tag = elementType;
                    gameGrid[row, col].SetImageResource(GetDrawableForElement(elementType));
                    position = new Point(row, col);
                    break;
                }
            } while (true);
            return position;
        }

        private int GetDrawableForElement(string elementType)
        {
            switch (elementType)
            {
                case "ufo":
                    return Resource.Drawable.ufo;
                case "moon":
                    return Resource.Drawable.moon;
                case "enemy":
                    return Resource.Drawable.enemy;
                case "star":
                    return Resource.Drawable.star;
                default:
                    return Resource.Drawable.tiles;
            }
        }

        private void OnTileClicked(object sender, EventArgs e)
        {
            ImageButton clickedButton = (ImageButton)sender;
            Point clickedPosition = GetPositionOfButton(clickedButton);

            if (clickedPosition != null && IsAdjacent(ufoPosition, clickedPosition))
            {
                MoveUfo(clickedPosition);
            }
        }

        private Point GetPositionOfButton(ImageButton button)
        {
            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    if (gameGrid[row, col] == button)
                    {
                        return new Point(row, col);
                    }
                }
            }
            return null;
        }

        private bool IsAdjacent(Point p1, Point p2)
        {
            return Math.Abs(p1.Row - p2.Row) + Math.Abs(p1.Column - p2.Column) == 1;
        }

        private void MoveUfo(Point newPosition)
        {
            var currentCell = gameGrid[ufoPosition.Row, ufoPosition.Column];
            var newCell = gameGrid[newPosition.Row, newPosition.Column];
            string newTag = newCell.Tag?.ToString();

            currentCell.SetImageResource(Resource.Drawable.tiles);
            currentCell.Tag = null;

            ufoPosition = newPosition;

            if (newTag == "enemy")
            {
                newCell.SetImageResource(Resource.Drawable.tiles);
                newCell.Tag = null;

                timerSeconds -= 20;
                UpdateTimer();

                UpdateScore(50); 
            }
            else if (newTag == "moon")
            {
                timerSeconds += 5;
                UpdateTimer();

                UpdateScore(20); 
                PlaceGameElements();
            }
            else if (newTag == "star")
            {
                newCell.SetImageResource(Resource.Drawable.tiles);
                newCell.Tag = null;

                UpdateScore(5); 
            }

            gameGrid[ufoPosition.Row, ufoPosition.Column].SetImageResource(GetDrawableForElement("ufo"));
            gameGrid[ufoPosition.Row, ufoPosition.Column].Tag = "ufo";
        }

        private void GameOver()
        {
            RunOnUiThread(() =>
            {
                AlertDialog.Builder builder = new AlertDialog.Builder(this);
                builder.SetTitle("Game Over");
                builder.SetMessage("Enter your name:");

                EditText input = new EditText(this);
                builder.SetView(input);

                builder.SetPositiveButton("OK", (sender, args) =>
                {
                    string playerName = input.Text;
                    SaveHighscore(score, playerName);
                    NavigateToHighscoreActivity();
                });

                builder.SetNegativeButton("Cancel", (sender, args) =>
                {
                    NavigateToHighscoreActivity();
                });

                builder.Show();
            });
        }

        private void SaveHighscore(int score, string playerName)
        {
            HighscoreManager.SaveHighscore(score, playerName);
        }

        private void NavigateToHighscoreActivity()
        {
            Intent intent = new Intent(this, typeof(HighscoreActivity));
            StartActivity(intent);
            Finish();
        }

        private void RestartGame()
        {
            timer.Stop();
            timerSeconds = 30;
            score = 0; 
            UpdateTimer();
            UpdateScore(score);
            PlaceGameElements();
            StartTimer();
        }

        [Activity(Label = "How to Play")]
        public class HowToPlayActivity : Activity
        {
            protected override void OnCreate(Bundle savedInstanceState)
            {
                base.OnCreate(savedInstanceState);
                SetContentView(Resource.Layout.Howtoplay);
            }
        }

        private class Point
        {
            public int Row { get; set; }
            public int Column { get; set; }

            public Point(int row, int column)
            {
                Row = row;
                Column = column;
            }
        }
    }
}
