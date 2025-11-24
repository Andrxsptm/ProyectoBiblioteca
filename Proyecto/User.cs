using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto
{
    public class User
    {
        private string file = "users.json";
        public int Id { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }

        public void SaveUsersJson(List<User> users)
        {
            string json = JsonConvert.SerializeObject(users, Formatting.Indented);
            File.WriteAllText(file, json);

        }


        public List<User> ReadUsersJson()
        {
            if(File.Exists(file))
            {
                string json = File.ReadAllText(file);
                List<User> users = JsonConvert.DeserializeObject<List<User>>(json);
                return users;
            }
            else
            {
                return new List<User>();
            }
        }

       
    }
}
