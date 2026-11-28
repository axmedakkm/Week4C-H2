public class UserService : IUserService
{
    List<User> users=[];
    public void AddUser(User user)
    {
        users.Add(user);
    }

    public void Delete(int id)
    {
        users.RemoveAt(id-1);
    }

    public void GetUser()
    {
        foreach (var item in users)
        {
            Console.WriteLine($"Id: {item.Id}. {item.Name}");
        }
    }

    public void Update(int id, string n, int a, string A)
    {
        foreach (var item in users)
        {
            if (item.Id == id)
            {
                item.Name=n;
                item.Age=a;
                item.Address=A;
            }
        }
    }

    public void Update(User user)
    {
        foreach (var item in users)
        {
            if (item.Id == user.Id)
            {
                item.Name=user.Name;
                item.Age=user.Age;
                item.Address=user.Address;
            }
        }
    }
}