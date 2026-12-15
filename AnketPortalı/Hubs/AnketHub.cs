using Microsoft.AspNetCore.SignalR;

namespace AnketPortal.Hubs
{
    // SignalR merkezi (hub): sunucu ile açık tarayıcılar arasındaki canlı bağlantı.
    // Tarayıcı /anket-hub adresine bağlanır (Program.cs'de MapHub ile tanımlı).
    // Mesajları controller'lar IHubContext<AnketHub> ile gönderir; bu yüzden
    // sınıfın içi boş kalabilir.
    public class AnketHub : Hub
    {
    }
}
