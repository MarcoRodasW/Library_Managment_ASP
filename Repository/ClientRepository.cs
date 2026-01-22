public class ClientRepository : IClientRepository
{
    private readonly ApplicationDBContext _db;

    public ClientRepository(ApplicationDBContext db)
    {
        _db = db;
    }

    public bool ClientExists(int id)
    {
        return _db.Clients.Any(c => c.Id == id);
    }

    public bool ClientExists(string name)
    {
        return _db.Clients.Any(c => c.Name.ToLower().Trim() == name.ToLower().Trim());
    }

    public bool CreateClient(Client client)
    {
        client.CreatedAt = DateTime.Now;
        _db.Clients.Add(client);
        return Save();
    }

    public ICollection<Client> GetAllClients()
    {
        return _db.Clients.OrderBy(c => c.Name).ToList();
    }

    public Client? GetClientById(int id)
    {
        return _db.Clients.FirstOrDefault(c => c.Id == id);
    }

    public bool Save()
    {
        return _db.SaveChanges() >= 0;
    }
}