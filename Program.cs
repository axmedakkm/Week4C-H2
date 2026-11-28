UserService userService=new UserService();

User user1=new User()
{
    Id=1,
    Name="Aziz",
    Age=16,
    Address="Vagzal"    
};

userService.AddUser(user1);

User UpdateUser1=new User()
{
    Id=1,
    Name="Azizak",
    Age=16,
    Address="Vagzal"    
};

userService.Update(UpdateUser1);

System.Console.WriteLine(user1.Name);