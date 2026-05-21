using System.IO;
using System.Security.Cryptography;

namespace DotNetLicensing
{
	public class LicenseAdmin
	{
		public string LoadKeyPairs(string file)
		{
			return File.OpenText(file).ReadToEnd();
		}

		public void CreateKeyPairs(string directory)
		{
			RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(2048);
			string data = rSACryptoServiceProvider.ToXmlString(includePrivateParameters: true);
			string data2 = rSACryptoServiceProvider.ToXmlString(includePrivateParameters: false);
			StringToFile(directory + "public.xml", data2);
			StringToFile(directory + "private.xml", data);
		}

		private void StringToFile(string outfile, string data)
		{
			StreamWriter streamWriter = File.CreateText(outfile);
			streamWriter.Write(data);
			streamWriter.Close();
		}
	}
}
