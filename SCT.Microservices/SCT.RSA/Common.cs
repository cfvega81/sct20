using System.Text;

namespace SCT.RSA
{
    public static class Common
    {
        public static byte[] GetBytes(this string me)
        {
            return Encoding.UTF8.GetBytes(me);
        }
    }
}
