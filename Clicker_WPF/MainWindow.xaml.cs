using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;


namespace Clicker_WPF
{
    public partial class MainWindow : Window
    {
        private const int TotalPairs = 10;

        List<string> animalEmoji = new List<string>()
            {
                "🦊", "🦊",
                "🐭", "🐭",
                "🐯", "🐯",
                "🐸", "🐸",
                "🐔", "🐔",
                "🐷", "🐷",
                "🦒", "🦒",
                "🦄", "🦄",
                "🐕‍🦺", "🐕‍🦺",
                "🦔", "🦔",

            };

        private readonly DispatcherTimer _timer = new();
        private int _tenthOfSeconds;
        private int _mathesFound;

        private Random _random = new Random();
        private TextBlock _lastTextBlockClicked;
        private bool _findingMatch = false;
        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            SetUpGame();
        }

        private void InitializeTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(.1);
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _tenthOfSeconds++;
            timerText.Text = $"{_tenthOfSeconds / 10F:0.0s}";
            if (_mathesFound == TotalPairs)
            {
                _timer.Stop();
                timerText.Text += "- Play again?";
            }
        }

        private void AssignRandomEmojis() {
            var emojis = new List<string>(animalEmoji);

            foreach (var textBLock in mainGrid.Children.OfType<TextBlock>())
            {
                if (textBLock.Name != "timerText")
                {
                    textBLock.Visibility = Visibility.Visible;
                    int index = _random.Next(emojis.Count);
                    string nextEmoji = emojis[index];
                    textBLock.Text = nextEmoji;
                    emojis.RemoveAt(index);
                }

            }
        }
        private void SetUpGame()
        {
            AssignRandomEmojis();
            _timer.Start();
            _tenthOfSeconds = 0;
            _mathesFound = 0;
        }

        private void TextBlock(object sender, MouseButtonEventArgs e)
        {
            TextBlock? textBlock = sender as TextBlock;
            if (!(sender is TextBlock clickedTextBlock && clickedTextBlock.Visibility == Visibility.Visible))
            {
                return;
            }
            if (!_findingMatch)
            {
                clickedTextBlock.Visibility = Visibility.Hidden;
                _lastTextBlockClicked = clickedTextBlock;
                _findingMatch = true;
                return;
            }
            if (clickedTextBlock == _lastTextBlockClicked)
                return;
            if (clickedTextBlock.Text == _lastTextBlockClicked.Text)
            {
                clickedTextBlock.Visibility = Visibility.Hidden;
                _mathesFound++;
            } else { _lastTextBlockClicked.Visibility = Visibility.Visible; }
              _findingMatch = false;
        }

        private void timer_Click(object sender, MouseButtonEventArgs e)
        {
            if (_mathesFound == TotalPairs) {
                SetUpGame();
            }
        }
    }
}