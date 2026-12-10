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
                OnPropertyChanged(nameof(StatusText));
            }
        }

        

        public string Message
        {
            get { return _message; }
            set
            {
                _message = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusText));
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
                OnPropertyChanged(nameof(StatusText));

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
            if (IsServiceMode)
            {
                Message = "The elevator is out of service.";
                return false;
            }
            else if (IsOverloaded)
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
                OnPropertyChanged(nameof(StatusText));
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

        private bool _isServiceMode = false;
        public bool IsServiceMode
        {
            get { return _isServiceMode; }
            set
            {
                _isServiceMode = value;
                OnPropertyChanged();
                Message = string.Empty;
                OnPropertyChanged(nameof(StatusText));
            }
        }

        public string StatusText
        {
            get
            {
                if (IsServiceMode)
                {
                    return "Out of service";
                }
                else if (IsOverloaded)
                {
                    return "Overloaded";
                }
                else if (Door == DoorState.DoorStateEnum.Open)
                {
                    return "Door open";
                }
                else
                {
                    return $"Ready: {FloorName}";
                }
            }
        }
        /* 11. feladat: Állapotsor
• Hozz létre az ElevatorViewModel osztályban egy publikus string property-t StatusText néven,
privát változó nélkül, csak get blokkal. Ebben a sorrendben az első igaz eset szövegét adja vissza:
szerviz üzemmódban „Out of service”, túlterhelt liftnél „Overloaded”, nyitott ajtónál „Door open”.
Ha egyik sem igaz, a FloorName alapján „Ready: Floor 3” alakú szöveget adjon vissza
• Az ablak bal oldalán legfelül, az emelet neve fölött jelenjen meg az állapotsor: egy új TextBlock,
amely a StatusText-hez kötődik
• Keresd meg az összes olyan, set blokkal is rendelkező property-t, amelynek a változása
megváltoztathatja a StatusText szövegét, és a set blokkjukban jelezd a StatusText változását is
A rész végén commitold a változtatásokat. */
    }
}
