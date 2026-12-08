/*
1. Pakowanie przesyłek

Pracownik ma spakować 20 przesyłek. Dodaj Stepper pozwalający ustawić liczbę przygotowanych przesyłek od 0 do 20, Label pokazujący tę liczbę oraz ProgressBar przedstawiający wykonanie planu.

Użyj konwertera do przeliczenia liczby przesyłek na wartość postępu od 0 do 1. Dla 0 przesyłek pasek powinien być pusty, dla 10 wypełniony do połowy, a dla 20 całkowicie. Początkowo ustaw 0.

2. Formularz zgłoszenia usterki

Dodaj Editor do wpisania opisu usterki oraz Button z napisem „Wyślij zgłoszenie”.

Za pomocą konwertera steruj właściwością IsEnabled przycisku. Przycisk ma być dostępny wyłącznie wtedy, gdy opis zawiera przynajmniej jeden znak inny niż biały znak. Pusty tekst i same spacje mają blokować przycisk. Dostępność przycisku ma zmieniać się podczas pisania.

Obsługa wysyłania zgłoszenia nie jest wymagana.

3. Wybór adresu dostawy

Wyświetl przykładowy zapisany adres dostawy w Label. Dodaj zaznaczony początkowo CheckBox z opisem „Użyj zapisanego adresu” oraz Editor do wpisania innego adresu.

Edytor ma być widoczny wyłącznie po odznaczeniu pola wyboru. Wykorzystaj konwerter do powiązania zaznaczenia pola z właściwością IsVisible edytora. Konwerter ma jedynie przekształcać wartość logiczną, bez przepisywania lub zapisywania adresu.

4. Dostosowanie wielkości tekstu

Przygotuj podgląd tekstu z możliwością powiększania. Dodaj Slider ustawiający powiększenie od 50% do 200% oraz Label z przykładowym tekstem.

Konwerter ma przeliczać procent powiększenia na właściwość FontSize. Rozmiar czcionki ma zmieniać się proporcjonalnie: przy 100% wynosi 20, przy 50% — 10, a przy 200% — 40. Początkowo ustaw 100%.

7. Priorytet zgłoszenia

Dodaj Picker z priorytetami zgłoszenia: „Zwykły”, „Ważny” i „Pilny”. Obok umieść BoxView będący kolorowym oznaczeniem wybranego priorytetu.

Konwerter ma zamieniać wybraną nazwę na kolor: szary dla zwykłego zgłoszenia, pomarańczowy dla ważnego i czerwony dla pilnego. Początkowo wybierz „Zwykły”.

9. Dostępność książek w bibliotece

Wyświetl w CollectionView trzy przykładowe książki. Każda książka ma mieć właściwość z tytułem oraz właściwość logiczną informującą o jej dostępności.

W szablonie elementu wyświetl tytuł i komunikat „Dostępna” albo „Wypożyczona”. Komunikat uzyskaj przez konwerter wartości logicznej na tekst. Przygotuj dane tak, aby na liście występowały oba stany.

*/

using System.Collections.ObjectModel;
using ConvertersPracticeMauiApp.Data;

namespace ConvertersPracticeMauiApp
{
    public partial class MainPage : ContentPage
    {
        private int ilePrzesylek;
        public int IlePrzesylek 
        {
            get { return ilePrzesylek; }
            set { ilePrzesylek = value; OnPropertyChanged(); }
        }
        private string tekstZ2;
        public string TekstZ2
        {
            get { return tekstZ2; }
            set { tekstZ2 = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Ksiazka> Ksiazki { get; set; }
        public ObservableCollection<string> PickerZ7Colletion { get; set; }
        private string pickerZ7ColletionWybrany;
        public string PickerZ7ColletionWybrany
        {
            get { return pickerZ7ColletionWybrany; }
            set { pickerZ7ColletionWybrany = value; OnPropertyChanged(); }
        }
        public MainPage()
        {
            
            Ksiazki = new ObservableCollection<Ksiazka>
            {
                new Ksiazka
                {
                    Tytul = "Ciekawa ksiazka 1",
                    Dostepna = true
                },

                new Ksiazka
                {
                    Tytul = "Ciekawa ksiazka 2",
                    Dostepna = true
                },

                new Ksiazka
                {
                    Tytul = "Ciekawa ksiazka 2",
                    Dostepna = false
                }
            };
            PickerZ7Colletion = new ObservableCollection<string>()
        {
            "Zwykły",
            "Ważny",
            "Pilny"
        };
            PickerZ7ColletionWybrany = PickerZ7Colletion.First();
            InitializeComponent();
        }
    }
}