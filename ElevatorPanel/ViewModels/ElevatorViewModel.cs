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
            if (Door == DoorState.DoorStateEnum.Open)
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
        /* 8. feladat: Be- és kiszállás
• Készíts az ElevatorViewModel osztályban egy publikus void PassengerIn() metódust. Ha az ajtó
csukva van, a Message legyen „Open the door first.”. Ha az ajtó nyitva van, de a lift túlterhelt, a
Message legyen „The elevator is overloaded.”. Egyébként a PassengerCount nőjön 1-gyel, és a
Message legyen üres szöveg
• Hozd létre a publikus void PassengerOut() metódust. Ha az ajtó csukva van, a Message legyen
„Open the door first.”. Ha az ajtó nyitva van, de nincs utas a liftben, a Message legyen „The
elevator is empty.”. Egyébként a PassengerCount csökkenjen 1-gyel, és a Message legyen üres
szöveg
• Hozz létre 2 új, csak get blokkos RelayCommand property-t: PassengerInCommand és
PassengerOutCommand. A konstruktorban hozd létre őket úgy, hogy az első a PassengerIn(), a
második a PassengerOut() metódust hívja
• Az ablak jobb oldalán, a „Close door” gomb alá tegyél egy „Passenger in” és egy „Passenger out”
gombot, és kösd őket a két új parancshoz */
    }
}
