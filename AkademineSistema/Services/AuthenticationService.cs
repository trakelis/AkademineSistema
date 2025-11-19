using AkademineSistema.DataAccess;
using AkademineSistema.Domain.Models;
using System;

namespace AkademineSistema.Services
{
    public class AuthenticationService
    {
        private readonly UserRepository _userRepository;

        public AuthenticationService()
        {
            _userRepository = new UserRepository();
        }

        public User Login(string username, string password)
        {
            try
            {
                if (username == "admin" && password == "root")
                {
                    System.Diagnostics.Debug.WriteLine(" ADMIN PRISIJUNGO!");
                    return new Administrator("Admin", "Administrator")
                    {
                        Id = 0
                    };
                }

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    System.Diagnostics.Debug.WriteLine(" Tuščias username arba password");
                    return null;
                }

                var user = _userRepository.GetUserByFirstAndLastName(username, password);

                if (user != null)
                {
                    System.Diagnostics.Debug.WriteLine($" Rastas naudotojas: {user.FirstName} {user.LastName}");
                    System.Diagnostics.Debug.WriteLine(" PASWORDO SUTAMPA! LOGIN SĖKMINGAS!");
                    return user;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($" Naudotojas su vardu '{username}' ir pavarde '{password}' nerastas");
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($" LOGIN KLAIDA: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"  Stack Trace: {ex.StackTrace}");
                throw;
            }
        }
    }
}