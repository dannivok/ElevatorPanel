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
        public RelayCommand OpenDoorCommand { get{ return new RelayCommand(OpenDoor); } }
        public RelayCommand CloseDoorCommand { get { return new RelayCommand(CloseDoor); } }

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



        /*public int TotalWeight => PassengerCount * 75;

        public bool IsOverloaded => TotalWeight > 400;*/

        /* 7. feladat: Létszám és súly
• Az ElevatorViewModel osztályban hozz létre 1 privát változót: _passengerCount (int,
kezdőértéke 0). Hozz létre 1 publikus property-t: PassengerCount. A get blokk adja vissza a privát
megfelelőt, a set blokk a privát változónak állítja be az értéket, majd meghívja az
OnPropertyChanged() metódust
• Hozz létre 2 publikus property-t privát változó nélkül, csak get blokkal. TotalWeight (int): az
utasok száma szorozva 75-tel. IsOverloaded (bool): true, ha a TotalWeight nagyobb 400-nál,
különben false
• Az ablak bal oldalán, az ajtó állapota alatt jelenjen meg az utasok száma „Passengers: 0”, alatta
pedig az összsúly „Weight: 0 kg” alakban. Az első TextBlock-ot a PassengerCount-hoz, a
másodikat a TotalWeight-hez kösd, a feliratokat StringFormat-tal add hozzá
• A PassengerCount set blokkja jelezze a TotalWeight változását is */
    }
}
