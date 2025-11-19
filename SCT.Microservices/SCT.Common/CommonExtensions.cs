using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Common
{
    public static class CommonExtensions
    {
        public static void Deconstruct<T>(this T[] items, out T t0)
        {
            t0 = items.Length > 0 ? items[0] : default(T);
        }

        public static void Deconstruct<T>(this T[] items, out T t0, out T t1)
        {
            t0 = items.Length > 0 ? items[0] : default(T);
            t1 = items.Length > 1 ? items[1] : default(T);
        }

        public static decimal Fix(this decimal me, int precision)
        {
            return decimal.Round(me, precision, MidpointRounding.ToNegativeInfinity);
        }

        public static decimal ToDecimal(this string me)
        {
            decimal value = default(decimal);
            return decimal.TryParse(me, out value) ? value : 0m;
        }

        /// <summary>
        /// Convierte el importe especificado en el formato de 6 decimales
        /// </summary>
        /// <param name="me"></param>
        /// <returns></returns>
        public static string ToCantidad(this decimal me)
        {
            return me.ToString(Constants.CFDI.Formato.Cantidad);
        }

        /// <summary>
        /// Convierte el importe especificado en el formato de 6 decimales
        /// </summary>
        /// <param name="me"></param>
        /// <returns></returns>
        public static string ToImporte(this decimal me)
        {
            return me.ToString(Constants.CFDI.Formato.Importe);
        }

        /// <summary>
        /// Convierte el importe especificado en el formato a 2 decimales
        /// </summary>
        /// <param name="me"></param>
        /// <returns></returns>
        public static string ToImporteMXN(this decimal me)
        {
            return me.ToString(Constants.CFDI.Formato.ImporteMXN); //$"{Math.Round(me, Constants.IMPORTEMXN, MidpointRounding.ToPositiveInfinity)}";
        }

        /// <summary>
        /// Convierte el importe especificado en el formato de 3 decimales
        /// </summary>
        /// <param name="me"></param>
        /// <returns></returns>
        public static string ToPeso(this decimal me)
        {
            return me.ToString(Constants.CFDI.Formato.Peso);
        }

        public static byte[] GetBytes(this string me)
        {
            return Encoding.UTF8.GetBytes(me);
        }

        public static string GetString(this byte[] me)
        {
            return Encoding.UTF8.GetString(me);
        }

        public static byte[] ReadBytes(this string filename)
        {
            return File.ReadAllBytes(filename);
        }

        public static string ToBase64(this byte[] me)
        {
            return Convert.ToBase64String(me);
        }

        public static byte[] FromBase64(this string me)
        {
            return Convert.FromBase64String(me);
        }

        public static byte[] ToXml<T>(this T comprobante, Dictionary<string, string> dicNameSpaces) where T : class
        {
            XmlSerializer xml = new XmlSerializer(typeof(T));
            XmlSerializerNamespaces xmlns = new XmlSerializerNamespaces();
            foreach (KeyValuePair<string, string> kv in dicNameSpaces)
            {
                xmlns.Add(kv.Key, kv.Value);
            }
            using MemoryStream ms = new MemoryStream();
            xml.Serialize(ms, comprobante, xmlns);
            return ms.ToArray();
        }

        public static byte[] CFDIToXml<T>(this T comprobante, Dictionary<string, string> dicNameSpaces) where T : ComprobanteAbstract
        {
            XmlSerializer xml = new XmlSerializer(comprobante.GetType());
            XmlSerializerNamespaces xmlns = new XmlSerializerNamespaces();
            foreach (KeyValuePair<string, string> kv in dicNameSpaces)
            {
                xmlns.Add(kv.Key, kv.Value);
            }
            using MemoryStream ms = new MemoryStream();
            xml.Serialize(ms, comprobante, xmlns);
            return ms.ToArray();
        }

        public static T FromXml<T>(this byte[] objeto) where T : class
        {
            XmlSerializer xml = new XmlSerializer(typeof(T));
            using MemoryStream ms = new MemoryStream(objeto);
            return (T)xml.Deserialize(ms);
        }

        public static string GetMessages(this Exception me)
        {
            if (me.InnerException == null)
            {
                return me.Message;
            }
            return $"{me.Message}, {me.InnerException.GetMessages()}";
        }

        public static GenericResponse ToResponse(this Exception me)
        {
            return new GenericResponse
            {
                Status = false,
                Message = me.GetMessages()
            };
        }

        public static GenericResponse<T> ToResponse<T>(this T me)
        {
            return new GenericResponse<T>
            {
                Data = me,
                Status = true,
                Message = "Ok"
            };
        }

        public static GenericResponse<T> ToResponse<T>(this T me, string message)
        {
            return new GenericResponse<T>
            {
                Data = me,
                Status = true,
                Message = message
            };
        }

        public static GenericResponse<dynamic> ToResponseDynamic<dynamic>(this dynamic me)
        {
            return new GenericResponse<dynamic>
            {
                Data = me,
                Status = true,
                Message = "Ok"
            };
        }

        public static string Route(this string me)
        {
            
            return me.Replace(RootPath(), "");
        }

        public static string RootPath()
        {
            string root = (Environment.OSVersion.Platform) switch
            {
                PlatformID.Win32NT => "~\\",
                _ => "./"
            };
            return root;
        }

        
    }
}

namespace System.Linq.Expressions
{
    public static class Extension
    {
        //public static IQueryable<T> WhereLike<T>(this IQueryable<T> source, string propertyName, string pattern)
        //{
        //    if (null == source) throw new ArgumentNullException("source");
        //    if (string.IsNullOrEmpty(propertyName)) throw new ArgumentNullException("propertyName");
        //    var a = Expression.Parameter(typeof(T), "a");
        //    var prop = Expression.Property(a, propertyName);
        //    var valu = Expression.Constant(pattern);
        //    var body = Expression.Call(typeof(EF), "Functions.Like", new Type[] { typeof(string), typeof(string) }, prop, valu);
        //    var fn = Expression.Lambda<Func<T, bool>>(body, a);
        //    EF.Functions.Like()
        //    return source.Where(fn);
        //}
    }
}
