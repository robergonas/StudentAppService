namespace StudentApp.Domain.Interfaces;

public interface ICryptographyService
{    
    string Decrypt(string cipherText);
}