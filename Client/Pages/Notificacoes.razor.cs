using Microsoft.AspNetCore.Components;
using Shared.DTOS;
using Shared.Interfaces;
using Microsoft.AspNetCore.SignalR.Client;

namespace Client.Pages;

public partial class Notificacoes : ComponentBase
{
    [Inject] public HttpClient Http { get; set; } = default!;
    [Inject] public IRegistroRepository Repository { get; set; } = default!; 
    [Inject] public NavigationManager Navigation { get; set; } = default!;    

    private HubConnection? hubConnection;
    private List<RegistroDataDto> dados = new();

    protected override async Task OnInitializedAsync()
    {  
        hubConnection = new HubConnectionBuilder()
            .WithUrl(Navigation.ToAbsoluteUri("/chathub"))
            .WithAutomaticReconnect()
            .Build();

        hubConnection.On("AtualizarPaginaInteira", async () =>
       {
           await CarregarDados();
           await InvokeAsync(StateHasChanged);
       });

        await hubConnection.StartAsync();
        await CarregarDados();
        StateHasChanged();
        
    }

    private async Task CarregarDados()
    {
        try
        {
            dados = await Repository.ObterTodosAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
    }
}