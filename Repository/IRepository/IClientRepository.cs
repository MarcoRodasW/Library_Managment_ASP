public interface IClientRepository
{
    ICollection<Client> GetAllClients();
    Client? GetClientById(int id);
    bool ClientExists(int id);
    bool ClientExists(string name);
    bool CreateClient(Client client);
    bool Save();

}