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
                TravelTo(CurrentFloor + 1);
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
                TravelTo(CurrentFloor - 1);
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

        private int _floorsTraveled = 0;

        public int FloorsTraveled
        {
            get { return _floorsTraveled; }
            set
            {
                _floorsTraveled = value;
                OnPropertyChanged();
            }
        }

        private void TravelTo(int floor)
        {
            FloorsTraveled += Math.Abs(floor - CurrentFloor);
            CurrentFloor = floor;
            Message = string.Empty;
        }
        /* 12. feladat: Emeletszámláló
• Az ElevatorViewModel osztályban hozz létre 1 privát változót: _floorsTraveled (int,
kezdőértéke 0). Hozz létre 1 publikus property-t: FloorsTraveled. A get blokk adja vissza a privát
megfelelőt, a set blokk a privát változónak állítja be az értéket, majd meghívja az
OnPropertyChanged() metódust
• Az ablak bal oldalán, az összsúly alatt jelenjen meg a megtett emeletek száma „Floors traveled: 0”
alakban. Ehhez egy új TextBlock-ot köss a FloorsTraveled-hez, a feliratot pedig StringFormat-
tal add hozzá
• Készíts egy privát void TravelTo(int floor) metódust. A FloorsTraveled nőjön annyival,
ahány emeletet a lift a CurrentFloor-tól a floor-ig megtesz, pl. az 5. emeletről a 2. emeletre 3-
mal. Ezután a CurrentFloor vegye fel a floor értékét. A Message legyen üres szöveg
• Módosítsd a MoveUp() és a MoveDown() metódust: a CurrentFloor és a Message módosítása
helyett hívják meg a TravelTo() metódust a következő emelet számával. A „This is the top floor.”
és a „This is the ground floor.” üzenet megmarad */
    }
}
