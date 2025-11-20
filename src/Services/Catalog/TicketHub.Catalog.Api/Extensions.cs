namespace TicketHub.Catalog.Api;

public static class Extensions
{
    extension(IHostEnvironment hostEnvironment)
    {
        /// <summary>
        /// Checks if the current host environment name is Development.local
        /// </summary>
        /// <returns>true if the environment name is Development.local, otherwise false.</returns>
        public bool IsLocalDevelopment() => hostEnvironment.IsEnvironment($"{Environments.Development}.local");
    }
}