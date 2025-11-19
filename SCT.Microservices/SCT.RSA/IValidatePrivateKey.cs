namespace SCT.RSA
{
    public interface IValidatePrivateKey : ISearchFile
    {
        string KeyPass { get; set; }
    }
}
