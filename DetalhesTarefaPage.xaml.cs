using TarefasApp.Models;
using TarefasApp.Services;

//Julia Lemos

namespace TarefasApp;

public partial class DetalhesTarefaPage : ContentPage
{
    private Tarefa _tarefa;
    
    private DataBase _database = new DataBase();

    public DetalhesTarefaPage(Tarefa tarefa)
    {
        InitializeComponent();
        _tarefa = tarefa;
        BindingContext = _tarefa;
    }

    private async void OnEditarClicked(object sender, EventArgs e)
    {
        var editarModal = new AdicionarEditarTarefaModal(_tarefa);
        await Navigation.PushModalAsync(editarModal);

        editarModal.Disappearing += (s, args) => {
            BindingContext = null;
            BindingContext = _tarefa;
        };
    }

    private async void OnExcluirClicked(object sender, EventArgs e)
    {
        bool resposta = await DisplayAlert("Confirmar Exclusão", "Tem certeza que deseja excluir esta tarefa?", "Sim", "Não");

        if (resposta)
        {
          
            await _database.DeleteTarefaAsync(_tarefa);

            await Navigation.PopAsync();
        }
    }
}