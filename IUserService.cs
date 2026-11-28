public interface IUserService
{
    void AddUser(User user);
    void GetUser();
    void Update(int id,string n,int a,string A);
    void Update(User user);
    void Delete(int id);
}