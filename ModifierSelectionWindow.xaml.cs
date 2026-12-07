using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using GameWPF.Game;

namespace GameWPF
{
    public partial class ModifierSelectionWindow : Window
    {
        private List<GameModifier> _allModifiers;
        private GameModifier _selectedModifier;
        private DispatcherTimer _timer;
        private Random _rnd = new Random();
        private bool _isStartingGame = false;

        // Для плавной анимации
        private Stopwatch _stopwatch = new Stopwatch();
        private double _rouletteDurationMs = 5500; // Длительность 5.5 секунд

        private HeroDefinition _playerHero;
        private HeroDefinition _botHero;

        public ModifierSelectionWindow(HeroDefinition playerHero, HeroDefinition botHero)
        {
            InitializeComponent();
            _playerHero = playerHero;
            _botHero = botHero;

            this.Closing += ModifierWindow_Closing;
            App.ApplyScreenModeToAllWindows();

            _allModifiers = ModifierDatabase.GetAll();

            // Запускаем таймер рулетки
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(30); // Начинаем быстро
            _timer.Tick += Timer_Tick;
            _timer.Start();
            _stopwatch.Start();
        }

        private void ModifierWindow_Closing(object sender, CancelEventArgs e)
        {
            if (!_isStartingGame && Application.Current.MainWindow != null)
            {
                Application.Current.MainWindow.Show();
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            double elapsed = _stopwatch.Elapsed.TotalMilliseconds;
            double progress = elapsed / _rouletteDurationMs;

            // Если время вышло - останавливаемся
            if (progress >= 1.0)
            {
                StopAnimation();
                return;
            }

            // Меняем картинку
            var m = _allModifiers[_rnd.Next(_allModifiers.Count)];
            Slot1Name.Text = m.Name;
            Slot1Desc.Text = m.Description;

            // МАГИЯ ПЛАВНОСТИ: Интервал увеличивается по мере приближения к концу
            // progress^3 дает очень резкое замедление в конце (ease-out)
            double newInterval = 30 + Math.Pow(progress, 3) * 300;
            _timer.Interval = TimeSpan.FromMilliseconds(newInterval);
        }

        private void StopAnimation()
        {
            _timer.Stop();
            _stopwatch.Stop();

            // Выбираем финальный режим
            _selectedModifier = _allModifiers[_rnd.Next(_allModifiers.Count)];
            Slot1Name.Text = _selectedModifier.Name;
            Slot1Desc.Text = _selectedModifier.Description;

            // Анимация пульсации (увеличение и уменьшение)
            DoubleAnimation scaleAnim = new DoubleAnimation(1.0, 1.15, TimeSpan.FromMilliseconds(200));
            scaleAnim.AutoReverse = true;
            scaleAnim.Completed += (s, ev) => { StartButton.IsEnabled = true; };

            SlotScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, scaleAnim);
            SlotScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, scaleAnim);
        }

        private void Skip_Click(object sender, RoutedEventArgs e)
        {
            if (_timer.IsEnabled)
            {
                StopAnimation();
            }
            else
            {
                Start_Click(sender, e);
            }
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            _isStartingGame = true;
            var modsList = new List<GameModifier>();
            modsList.Add(_selectedModifier);

            GameWindow game = new GameWindow(modsList, _playerHero, _botHero);
            game.Show();
            this.Close();
        }
    }
}