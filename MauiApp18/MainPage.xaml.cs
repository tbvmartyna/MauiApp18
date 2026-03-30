namespace MauiApp18
{
    public partial class MainPage : ContentPage
    {
       Databasenotatka baza = new Databasenotatka();

        Notatka? edytowanaNotatka = null;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await OdswiezListeAsync();
        }

        async Task OdswiezListeAsync()
        {
            var notatki = await baza.PobierzWszystkieAsync();
            NotatkiLista.ItemsSource = notatki;
            LicznikLabel.Text = $"Notatek: {notatki.Count}";

        }
        async void OnZapiszCLicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TytulEntry.Text))
            {
                await DisplayAlert("Błąd", "Podaj tytuł notatki.", "OK");
                return;
            }

            if (edytowanaNotatka != null)
            {
                edytowanaNotatka.Tytul = TytulEntry.Text.Trim();
                edytowanaNotatka.Tresc = TrescEditor.Text?.Trim() ?? "";

                await baza.ZapiszNotatkeAsync(edytowanaNotatka);

                edytowanaNotatka = null;
                ZapiszButton.Text = "Dodaj notatkę";
            }
            else
            {
                var notatka = new Notatka
                {
                    Tytul = TytulEntry.Text.Trim(),
                    Tresc = TrescEditor.Text.Trim() ?? "",
                    Datautworzenia = DateTime.Now
                };

                await baza.ZapiszNotatkeAsync(notatka);
            }
            TytulEntry.Text = "";
            TrescEditor.Text = "";
            await OdswiezListeAsync();
        }

        async void OnNotatkaSelected (object sender,SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Notatka notatka)
                return;

            NotatkiLista.SelectedItem = null;

            string akcja = await DisplayActionSheet(
                notatka.Tytul, "Anuluj", null, "Edytuj", "Usuń");

            if (akcja == "Edytuj")
            {
                edytowanaNotatka = notatka;
                TytulEntry.Text = notatka.Tytul;
                TrescEditor.Text = notatka.Tresc;

                ZapiszButton.Text = "Zapisz zmiany";
            }
            else if(akcja== "Usuń")
            {
                bool potwierdzone = await DisplayAlert(
                    "Potwierdzenie", $"Czy na pewno chcesz usunąć notatkę \"{notatka.Tytul}\"?", "Usuń", "Anuluj");

                if (potwierdzone)
                {
                    await baza.UsunNotatkeAsync(notatka);
                    await OdswiezListeAsync();
                }
            }
        }


    }
    
}
