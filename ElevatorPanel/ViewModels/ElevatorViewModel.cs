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
                OnPropertyChanged();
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

        /* 3. feladat: Fel és le
    • Készíts az ElevatorViewModel osztályban egy publikus void MoveUp() metódust: ha a
    CurrentFloor kisebb 5-nél, nőjön 1-gyel, és a Message legyen üres szöveg. Különben a Message
    legyen „This is the top floor.”
    • Hozd létre a publikus void MoveDown() metódust: ha a CurrentFloor nagyobb 0-nál, csökkenjen
    1-gyel, és a Message legyen üres szöveg. Különben a Message legyen „This is the ground floor.”.
    Mindkét metódus a property-ket módosítsa, ne a privát változókat, különben a felület nem frissül
    • Telepítsd a CommunityToolkit.Mvvm NuGet csomagot (a szükséges using:
    CommunityToolkit.Mvvm.Input). Hozz létre 2 publikus, csak get blokkos RelayCommand property-

    t: UpCommand és DownCommand. Készíts publikus konstruktort, amely létrehozza őket: az UpCommand
    a MoveUp(), a DownCommand a MoveDown() metódust hívja
    • Tegyél az ablak jobb oldalára két gombot egymás alá: az „Up” gombot kösd az UpCommand-hoz, a
    „Down” gombot a DownCommand-hoz */
    }
}
