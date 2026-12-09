using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace GameWPF.Game
{
    public enum NetworkRole { None, Host, Client }

    [Serializable]
    public class NetworkGameInfo
    {
        public GameState State { get; set; }
        public string ModifierText { get; set; }
    }

    public class NetworkManager
    {
        public NetworkRole Role { get; private set; }
        public event Action<NetworkGameInfo> OnStateReceived;
        public event Action<string, object> OnActionReceived;
        public event Action OnClientConnected;
        public event Action OnConnected; // НОВОЕ: Событие для Клиента
        public event Action<string> OnConnectionFailed;

        private TcpListener _listener;
        private TcpClient _client;
        private NetworkStream _stream;
        private bool _connectionFinished = false;

        public void StartHost(int port)
        {
            Role = NetworkRole.Host;
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            Task.Run(async () => {
                _client = await _listener.AcceptTcpClientAsync();
                _stream = _client.GetStream();
                _ = ReadLoopAsync();
                OnClientConnected?.Invoke();
            });
        }

        public void ConnectClient(string ip, int port)
        {
            Role = NetworkRole.Client;
            _client = new TcpClient();
            _connectionFinished = false;

            Timer timeoutTimer = new Timer((state) =>
            {
                if (!_connectionFinished)
                {
                    _connectionFinished = true;
                    try { _client.Close(); } catch { }
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        OnConnectionFailed?.Invoke("Не удалось найти игру (превышено время ожидания).");
                    });
                }
            }, null, 3000, Timeout.Infinite);

            try
            {
                _client.BeginConnect(ip, port, (ar) =>
                {
                    if (_connectionFinished) return;

                    try
                    {
                        _client.EndConnect(ar);
                        _connectionFinished = true;
                        timeoutTimer.Change(Timeout.Infinite, Timeout.Infinite);

                        _stream = _client.GetStream();
                        System.Windows.Application.Current.Dispatcher.Invoke(() =>
                        {
                            OnConnected?.Invoke(); // Сообщаем, что подключились
                        });
                        _ = ReadLoopAsync();
                    }
                    catch (Exception)
                    {
                        if (!_connectionFinished)
                        {
                            _connectionFinished = true;
                            System.Windows.Application.Current.Dispatcher.Invoke(() =>
                            {
                                OnConnectionFailed?.Invoke("Неверный IP-адрес или сеть недоступна.");
                            });
                        }
                    }
                }, null);
            }
            catch (Exception ex)
            {
                if (!_connectionFinished)
                {
                    _connectionFinished = true;
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        OnConnectionFailed?.Invoke("Ошибка: " + ex.Message);
                    });
                }
            }
        }

        public void SendState(NetworkGameInfo info)
        {
            if (Role == NetworkRole.Host && _stream != null)
                SendObject(new NetworkPacket { Type = "State", Data = info });
        }

        public void SendAction(string actionName, object payload)
        {
            if (Role == NetworkRole.Client && _stream != null)
                SendObject(new NetworkPacket { Type = "Action", ActionName = actionName, Data = payload });
        }

        private async Task ReadLoopAsync()
        {
            var buffer = new byte[1024 * 1024];
            while (true)
            {
                try
                {
                    int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    byte[] data = new byte[bytesRead];
                    Array.Copy(buffer, data, bytesRead);

                    var packet = (NetworkPacket)Deserialize(data);
                    if (packet.Type == "State")
                        OnStateReceived?.Invoke((NetworkGameInfo)packet.Data);
                    else if (packet.Type == "Action")
                        OnActionReceived?.Invoke(packet.ActionName, packet.Data);
                }
                catch { break; }
            }
        }

        private void SendObject(NetworkPacket packet)
        {
            try
            {
                byte[] data = Serialize(packet);
                _stream.Write(data, 0, data.Length);
            }
            catch { }
        }

        public static byte[] Serialize(object obj)
        {
            using (var ms = new MemoryStream())
            {
                var bf = new BinaryFormatter();
                bf.Serialize(ms, obj);
                return ms.ToArray();
            }
        }

        public static object Deserialize(byte[] data)
        {
            using (var ms = new MemoryStream(data))
            {
                var bf = new BinaryFormatter();
                return bf.Deserialize(ms);
            }
        }
    }

    [Serializable]
    public class NetworkPacket
    {
        public string Type { get; set; }
        public string ActionName { get; set; }
        public object Data { get; set; }
    }
}