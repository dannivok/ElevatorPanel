using System;
using System.Collections.Generic;
using System.Text;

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

        /* 2. feladat: Az ElevatorViewModel váza
• Készítsd el a ViewModels mappába az ElevatorViewModel.cs fájlt, benne a publikus
ElevatorViewModel osztályt, amely a ViewModelBase-ből származik
• Hozz létre 2 privát változót: _currentFloor (int, kezdőértéke 0) és _message (string,
kezdőértéke üres szöveg). Hozz létre 2 publikus property-t: CurrentFloor és Message. A get blokk
adja vissza a privát megfelelőt, a set blokk a privát változónak állítja be az értéket, majd meghívja
az OnPropertyChanged() metódust
• Az App.xaml-ből töröld a StartupUri beállítást. Az App.xaml.cs-be kerüljön be a using
ElevatorPanel.ViewModels; sor, majd az App osztályban írd felül az OnStartup metódust:
protected override void OnStartup(StartupEventArgs e). A metódus hívja meg a
base.OnStartup(e) metódust, hozzon létre egy MainWindow ablakot, a DataContext-je legyen
egy új ElevatorViewModel, végül jelenítse meg az ablakot a Show() metódussal
• A MainWindow.xaml-ben oszd két oszlopra a Grid-et, és tegyél mindkét oszlopba egy StackPanel-
t. A bal oldalon jelennek meg a lift adatai, a jobb oldalon lesznek a gombok
• Tegyél az ablak bal oldalára két TextBlock-ot egymás alá: a felső a CurrentFloor-t, az alsó a
Message-et jelenítse meg. Az üzenet mindig legalul marad, a későbbi szövegek fölé kerülnek */
    }
}
