using aDomain.Entities.Commun;

namespace Domain.Entities;

public class User : BaseEntity
{
    #region Propreties

    public string Name { get; private set; }
    public int PhoneNumber { get; private set; }
    public string Address { get; private set; }
    public string CPF { get; private set; }
    public bool Gender  { get; private set; }
    public string Email { get; private set; }
    public string Password { get; private set; }
    public DateTime Age { get; private set; } 
    
    private readonly List<Role> _roles = new();
    public IReadOnlyCollection<Role> Roles => _roles.AsReadOnly();
    
    private readonly List<Order> _orders = new();
    public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();
    

    #endregion

    #region Constructor
    public User(string name, string email, string password, List<Role> roles, DateTime age, int phoneNumber, string address,
    string cpf, bool gender)
    {
        Name = name;
        Email = email;
        Password = password;
        _roles = roles;
        Age = age;
        PhoneNumber = phoneNumber;
        Address = address;
        CPF = cpf;
        Gender = gender;
    }
    
    #endregion

    public static bool CreateUser()
    {
        return true;
    }




}