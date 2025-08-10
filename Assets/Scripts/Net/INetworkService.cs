public interface INetworkService {
  void Connect();
  void CreateMatch(string roomName);
  void JoinMatch(string roomName);
  void SendMove(Move m);
  void Disconnect();
}
