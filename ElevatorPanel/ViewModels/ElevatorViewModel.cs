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
            if(!IsReadyToMove())
            {
                return;
            }

            if (CurrentFloor < 5 )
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
            if(!IsReadyToMove())
            {
                return;
            }

            if (CurrentFloor > 0)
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
            UpCommand = new RelayCommand(MoveUp, () => !IsServiceMode);
            DownCommand = new RelayCommand(MoveDown, () => !IsServiceMode);
            OpenDoorCommand = new RelayCommand(OpenDoor, () => !IsServiceMode);
            CloseDoorCommand = new RelayCommand(CloseDoor, () => !IsServiceMode);
            PassengerInCommand = new RelayCommand(PassengerIn, () => !IsServiceMode);
            PassengerOutCommand = new RelayCommand(PassengerOut, () => !IsServiceMode);
            GoToGroundCommand = new RelayCommand(() => GoToFloor(0), () => !IsServiceMode);
            GoToTopCommand = new RelayCommand(() => GoToFloor(5), () => !IsServiceMode);

            ResetServiceCommand = new RelayCommand(ResetService);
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
            if(FloorsTraveled >= 20)
            {
                IsServiceMode = true;
                Message = "Maintenance required.";
            }
        }

        public void ResetService()
        {
            FloorsTraveled = 0;
            IsServiceMode = false;
        }

        public RelayCommand ResetServiceCommand { get; }

        public void GoToFloor(int floor)
        {
            if (!IsReadyToMove())
            {
                return;
            }
            if (CurrentFloor == floor)
            {
                Message = "The elevator is already on this floor.";
                return;
            }
            TravelTo(floor);
        }

        public RelayCommand GoToGroundCommand { get; }
        public RelayCommand GoToTopCommand { get; }

        /* 14. feladat: Expressz gombok
• Készíts az ElevatorViewModel osztályban egy publikus void GoToFloor(int floor) metódust:
először az IsReadyToMove() metódust hívja meg, és ha az false-t ad vissza, ne csináljon semmi
mást. Ha a lift már a megadott emeleten van, a Message legyen „The elevator is already on this
floor.”. Egyébként hívja meg a TravelTo() metódust

• Hozz létre 2 új, csak get blokkos RelayCommand property-t: GoToGroundCommand és
GoToTopCommand. A konstruktorban lambdával hozd létre őket: az első a 0., a második az 5.
emeletre küldi a liftet a GoToFloor() metódussal
• Az ablak jobb oldalán, a „Reset service” gomb alá tegyél egy „Ground floor” és egy „Top floor”
gombot. Az elsőt a GoToGroundCommand-hoz, a másodikat a GoToTopCommand-hoz kösd
A rész végén commitold a változtatásokat. */
    }
}
