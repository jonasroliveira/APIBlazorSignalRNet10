using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Shared.DTOS;
using Microsoft.JSInterop;
using Shared.Interfaces;

namespace Client.Components;

partial class NotificationHub : ComponentBase
{
    [Inject] public NavigationManager Navigation { get; set; } = default!;
    [Inject] public HttpClient Http { get; set; } = default!;
    [Inject] public IJSRuntime JS { get; set; } = default!;
    [Inject] public IRegistroRepository Repository { get; set; } = default!;    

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
           var ultimaMensagem = dados.FirstOrDefault()?.Mensagem ?? "Novo item adicionado!";
           string msgFormatada = $"{ultimaMensagem} às {DateTime.Now:HH:mm}";
           await JS.InvokeVoidAsync("showBootstrapToast", "liveToast", msgFormatada);
       });

        await hubConnection.StartAsync();                
        StateHasChanged();
    }

    private async Task CarregarDados()
    {
        try
        {
            dados = await Repository.ObterTodosAsync();
            StateHasChanged();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
    }
}