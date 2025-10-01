using TarefasApp.Models;
using TarefasApp.Services;

//Julia Lemos

namespace TarefasApp;

public partial class AdicionarEditarTarefaModal : ContentPage
{
    private Tarefa _tarefa;
    private DataBase _database = new DataBase();

    public AdicionarEditarTarefaModal(Tarefa tarefa = null)
    {
        InitializeComponent();

        if (tarefa != null)
        {
            _tarefa = tarefa;
            Title = "Editar Tarefa";
            TituloEntry.Text = _tarefa.Titulo;
            DescricaoEditor.Text = _tarefa.Descricao;
            PrioridadePicker.SelectedIndex = _tarefa.Prioridade - 1;
        }
        else
        {
            _tarefa = new Tarefa();
            Title = "Adicionar Tarefa";
            PrioridadePicker.SelectedIndex = 0;
        }
    }

    private async void OnSalvarClicked(object sender, EventArgs e)
    {
        _tarefa.Titulo = TituloEntry.Text;
        _tarefa.Descricao = DescricaoEditor.Text;
        _tarefa.Prioridade = PrioridadePicker.SelectedIndex + 1;

        if (_tarefa.Id == 0) 
        {
            _tarefa.DataCriacao = DateTime.Now;
        }

        await _database.SaveTarefaAsync(_tarefa);

        await Navigation.PopModalAsync();
    }

    private async void OnCancelarClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}