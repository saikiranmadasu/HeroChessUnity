using UnityEngine;
public class MockNetwork : INetworkService {
  public void Connect(){ Debug.Log("[MockNetwork] Connected"); }
  public void CreateMatch(string roomName){ Debug.Log("[MockNetwork] Room created: "+roomName); }
  public void JoinMatch(string roomName){ Debug.Log("[MockNetwork] Joined room: "+roomName); }
  public void SendMove(Move m){ Debug.Log("[MockNetwork] Move sent: "+m.from+"->"+m.to); }
  public void Disconnect(){ Debug.Log("[MockNetwork] Disconnected"); }
}
