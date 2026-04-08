using System;
using System.Collections.Generic;

namespace Dictionary
{
    public class Program
    {
        static void Main(string[] agrs)
        {
            Dictionary<string, string> /*definindo uma coleção de chave e valor*/
                cookies = new Dictionary<string, string>();
            /*instanciando a coleção*/
            cookies["user"] = "maria"; /*adicionando um item a coleção, onde user é a chave e maria é o valor*/
            cookies["email"] = "maria@gmail.com";
            cookies["phone"] = "1199999-9999";

            Console.WriteLine(cookies["email"]);
            Console.WriteLine(cookies["phone"]);

            cookies.Remove("email");

            if (cookies.ContainsKey("email"))
            {
                Console.WriteLine(cookies["email"]);
            }
            else
            {
                Console.WriteLine("There is no 'email' key");
            }

            Console.WriteLine("Size: " + cookies.Count);

            Console.WriteLine("All cookies: ");
            foreach (KeyValuePair<string, string> item in cookies)
            {
                Console.WriteLine(item.Key + ": " + item.Value);
                }
            }
        }
    }