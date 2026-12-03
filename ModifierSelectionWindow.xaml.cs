using System;
using System.Collections.Generic;
using System.Windows;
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
        private int _ticks = 0;

        public ModifierSelectionWindow()
        {
            InitializeComponent();
            _allModifiers = ModifierDatabase.GetAll();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(50);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            var m = _allModifiers[_rnd.Next(_allModifiers.Count)];
            Slot1Name.Text = m.Name;
            Slot1Desc.Text = m.Description;

            _ticks++;
            if (_ticks > 50)
            {
                StopAnimation();
            }
        }

        private void StopAnimation()
        {
            _timer.Stop();

            _selectedModifier = _allModifiers[_rnd.Next(_allModifiers.Count)];

            Slot1Name.Text = _selectedModifier.Name;
            Slot1Desc.Text = _selectedModifier.Description;

            StartButton.IsEnabled = true;
        }

        private void Skip_Click(object sender, RoutedEventArgs e)
        {
            if (_ticks <= 50)
                StopAnimation();
            else
                Start_Click(sender, e);
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            var modsList = new List<GameModifier>();
            modsList.Add(_selectedModifier);

            GameWindow game = new GameWindow(modsList);
            game.Show();
            this.Close();
        }
    }
}