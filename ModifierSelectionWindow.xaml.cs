using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using GameWPF.Game;

namespace GameWPF
{
    public partial class ModifierSelectionWindow : Window
    {
        private GameModifier _selectedModifier;
        private bool _isStartingGame = false;

        private HeroDefinition _playerHero;
        private HeroDefinition _botHero;

        public ModifierSelectionWindow(HeroDefinition playerHero, HeroDefinition botHero)
        {
            InitializeComponent();
            _playerHero = playerHero;
            _botHero = botHero;

            this.Closing += ModifierWindow_Closing;
            App.ApplyScreenModeToAllWindows();

            // Сразу выбираем модификатор
            var allModifiers = ModifierDatabase.GetAll();
            var rnd = new Random();
            _selectedModifier = allModifiers[rnd.Next(allModifiers.Count)];
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Ждем ровно 2 секунды (на экране пусто)
            await Task.Delay(2000);

            // Заполняем текст
            Slot1Name.Text = _selectedModifier.Name;
            Slot1Desc.Text = _selectedModifier.Description;

            // Настраиваем только масштабирование (БЕЗ сдвигов!)
            ScaleTransform scale = new ScaleTransform(0.7, 0.7); // Начинаем с 70% размера

            ResultPanel.RenderTransform = scale;
            ResultPanel.RenderTransformOrigin = new Point(0.5, 0.5); // Строго по центру панели!

            // Длительность анимации - 1.2 секунды (плавно)
            TimeSpan duration = TimeSpan.FromMilliseconds(1200);

            // Очень мягкая кривая замедления
            QuinticEase easing = new QuinticEase { EasingMode = EasingMode.EaseOut };

            // 1. Плавное проявление (Fade In)
            DoubleAnimation fadeIn = new DoubleAnimation(0, 1, duration) { EasingFunction = easing };
            ResultPanel.BeginAnimation(OpacityProperty, fadeIn);

            // 2. Плавное увеличение из центра (Scale)
            DoubleAnimation scaleX = new DoubleAnimation(0.7, 1.0, duration) { EasingFunction = easing };
            DoubleAnimation scaleY = new DoubleAnimation(0.7, 1.0, duration) { EasingFunction = easing };
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleX);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleY);

            // Включаем кнопку
            StartButton.IsEnabled = true;
        }

        private void ModifierWindow_Closing(object sender, CancelEventArgs e)
        {
            if (!_isStartingGame && Application.Current.MainWindow != null)
                Application.Current.MainWindow.Show();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedModifier == null) return;

            _isStartingGame = true;
            var modsList = new List<GameModifier> { _selectedModifier };

            GameWindow game = new GameWindow(modsList, _playerHero, _botHero);
            game.Show();
            this.Close();
        }
    }
}