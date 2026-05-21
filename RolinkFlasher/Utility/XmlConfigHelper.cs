using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using System.Xml;
using System.IO;
using System.Security.Cryptography;

namespace xPlus.Utility
{
    public class XmlConfigHelper
    {
        public static void Save<T>(T obj, string filePath)
        {
            XmlSerializer ser = new XmlSerializer(obj.GetType());
            XmlWriter xmlwrite = XmlWriter.Create(filePath, new XmlWriterSettings { Indent = true });
            ser.Serialize(xmlwrite, obj);
            xmlwrite.Close();
        }

        public static T Load<T>(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentNullException("filePath");
            }
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(filePath);
            }

            XmlSerializer serializer = new XmlSerializer(typeof(T));
            FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);

            T obj = (T)serializer.Deserialize(fs);
            fs.Close();
            return obj;
        }

        public static void EncryptAndSerialize<T>(string filename, T obj)
        {
            var key = DES.Create();
            var e = key.CreateEncryptor(Encoding.ASCII.GetBytes("86693636"), Encoding.ASCII.GetBytes("86693636"));
            using (var fs = File.Open(filename, FileMode.Create))
            using (var cs = new CryptoStream(fs, e, CryptoStreamMode.Write))
                (new XmlSerializer(typeof(T))).Serialize(cs, obj);
        }

        public static T DecryptAndDeserialize<T>(string filename)
        {
            var key = DES.Create();
            var d = key.CreateDecryptor(Encoding.ASCII.GetBytes("86693636"), Encoding.ASCII.GetBytes("86693636"));
            using (var fs = File.Open(filename, FileMode.Open))
            using (var cs = new CryptoStream(fs, d, CryptoStreamMode.Read))
                return (T)(new XmlSerializer(typeof(T))).Deserialize(cs);
        }
    }
}
