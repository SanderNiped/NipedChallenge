namespace NipedChallenge
{
    /// <summary>
    /// For deserializing json.
    /// </summary>
    public class ClientDataList
    {
        public List<Client> clients
        {
            get; set;
        }

        public ClientDataList()
        {
            clients = [];
        }
    }
}
