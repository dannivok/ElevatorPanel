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
            if (CurrentFloor < 5 && IsReadyToMove())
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
            if (CurrentFloor > 0 && IsReadyToMove())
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
            OpenDoorCommand = new RelayCommand(OpenDoor);
            CloseDoorCommand = new RelayCommand(CloseDoor);
            PassengerInCommand = new RelayCommand(PassengerIn);
            PassengerOutCommand = new RelayCommand(PassengerOut);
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

        private DoorState.DoorStateEnum _door = DoorState.DoorStateEnum.Closed;

        public DoorState.DoorStateEnum Door
        {
            get { return _door; }
            set
            {
                _door = value;
                OnPropertyChanged();
            }
        }

        public void OpenDoor()
        {
            Door = DoorState.DoorStateEnum.Open;
            Message = string.Empty;
        }

        public void CloseDoor()
        {
            Door = DoorState.DoorStateEnum.Closed;
            Message = string.Empty;
        }
        public RelayCommand OpenDoorCommand { get; }
        public RelayCommand CloseDoorCommand { get; }

        private bool IsReadyToMove()
        {
            if (IsOverloaded)
            {
                Message = "The elevator is overloaded.";
                return false;
            }
            else if (Door == DoorState.DoorStateEnum.Open)
            {
                Message = "Close the door first.";
                return false;
            }
            
            return true;
        }

        private int _passengerCount = 0;

        public int PassengerCount
        {
            get { return _passengerCount; }
            set
            {
                _passengerCount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalWeight));
                OnPropertyChanged(nameof(IsOverloaded));
            }
        }
        
        public int TotalWeight { get { return PassengerCount * 75; } }
        public bool IsOverloaded { get { return TotalWeight > 400; } }

        public void PassengerIn()
        {
            if (Door == DoorState.DoorStateEnum.Closed)
            {
                Message = "Open the door first.";
            }
            else if (IsOverloaded)
            {
                Message = "The elevator is overloaded.";
            }
            else
            {
                PassengerCount++;
                Message = string.Empty;
            }
        }

        public void PassengerOut()
        {
            if (Door == DoorState.DoorStateEnum.Closed)
            {
                Message = "Open the door first.";
            }
            else if (PassengerCount == 0)
            {
                Message = "The elevator is empty.";
            }
            else
            {
                PassengerCount--;
                Message = string.Empty;
            }
        }


        public RelayCommand PassengerInCommand { get; }
        public RelayCommand PassengerOutCommand { get; }

        public string WeightColor
        {
            get
            {
                return IsOverloaded ? "Red" : "Black";
            }
        }

        /* 9. feladat: Túlterhelés
• Bővítsd az IsReadyToMove() metódust: ha a lift túlterhelt, a Message legyen „The elevator is
overloaded.”, és adjon vissza false-t. Ezt még az ajtó előtt vizsgálja
• Hozz létre egy publikus string property-t WeightColor néven, privát változó nélkül, csak get
blokkal. Túlterhelt liftnél a „Red”, különben a „Black” szöveget adja vissza
• A súlyt mutató TextBlock Foreground értékét kösd a WeightColor-hoz, és oldd meg, hogy a szín
is frissüljön, amikor az utasok száma változik
• Teszteld: 6 utasnál a súly pirosra vált, és a lift csukott ajtóval sem indul el
A rész végén commitold a változtatásokat. */
    }
}
