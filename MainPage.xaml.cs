using TarefasApp.Models;
using TarefasApp.Services;


//Julia Lemos

namespace TarefasApp;

public partial class MainPage : ContentPage
{
    private DataBase _database = new DataBase();

    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var tarefas = await _database.GetTarefasAsync();
        TarefasListView.ItemsSource = tarefas;
    }

    private async void OnAdicionarClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new AdicionarEditarTarefaModal());
    }

    private async void OnTarefaTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is Tarefa tarefaSelecionada)
        {
            await Navigation.PushAsync(new DetalhesTarefaPage(tarefaSelecionada));
        }
    }
}