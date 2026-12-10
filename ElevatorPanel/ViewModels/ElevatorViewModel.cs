using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.Input;

namespace ElevatorPanel.ViewModels
{
    public class ElevatorViewModel : ViewModelBase
    {
        private int _currentFloor = 0;
        private string _message = string.Empty;

        public int CurrentFloor
        {
            get { return _currentFloor; }
            set
            {
                _currentFloor = value;
                OnPropertyChanged(nameof(FloorName));
            }
        }

        public string Message
        {
            get { return _message; }
            set
            {
                _message = value;
                OnPropertyChanged();
            }
        }

        public void MoveUp()
        {
            if (CurrentFloor < 5)
            {
                CurrentFloor++;
                Message = string.Empty;
            }
            else
            {
                Message = "This is the top floor.";
            }
        }

        public void MoveDown()
        {
            if (CurrentFloor > 0)
            {
                CurrentFloor--;
                Message = string.Empty;
            }
            else
            {
                Message = "This is the ground floor.";
            }
        }

        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }

        public ElevatorViewModel()
        {
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(MoveDown);
        }

        public string FloorName
        {
            get
            {
                return CurrentFloor switch
                {
                    0 => "Ground floor",
                    5 => "Top floor",
                    _ => $"Floor {CurrentFloor}"
                };
                
            }

        }

        /* 4. feladat: Az emelet neve
• Hozz létre az ElevatorViewModel osztályban egy publikus string property-t FloorName néven,
privát változó nélkül, csak get blokkal. A 0. emeleten „Ground floor”, az 5. emeleten „Top floor”, a
többin az emelet számával „Floor 1”, „Floor 2” alakú szöveget adjon vissza
• Az ablak bal oldalán a CurrentFloor helyett mostantól a FloorName jelenjen meg
• A FloorName-nek nincs set blokkja, ezért nem tud szólni a saját változásáról. Oldd meg, hogy az
emelet neve minden emeletváltáskor frissüljön az ablakban
A rész végén commitold a változtatásokat. */
    }
}
