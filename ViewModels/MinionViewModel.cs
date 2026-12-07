using System.ComponentModel;
using GameWPF.Game;

namespace GameWPF.ViewModels
{
    public class MinionViewModel : INotifyPropertyChanged
    {
        public Minion Minion { get; private set; }
        public string Name { get { return Minion.Definition.Name; } }
        public int Attack { get { return Minion.Attack; } }
        public int Health { get { return Minion.Health; } }
        public bool CanAttack { get { return Minion.CanAttack && !Minion.JustSummoned; } }

        // ЭТО СВОЙСТВО НУЖНО ДЛЯ ПРАВОГО КЛИКА
        public string Description { get { return Minion.Definition.Text; } }

        private bool _isSelected;
        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("IsSelected"));
                }
            }
        }

        public MinionViewModel(Minion minion)
        {
            Minion = minion;
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}