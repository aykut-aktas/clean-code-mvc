namespace PasswordManager.AutoMapperConfig
{
    /// <summary>
    /// AutoMapper Startup Task
    /// </summary>
    public class AutoMapperStartupTask 
    {
        public void Execute()
        {
            AutoMapperConfiguration.Init();
        }
    }
}