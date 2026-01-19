using System.Text.Json.Serialization;

namespace clientes.dtos
{
    public class userCreatedDTO
    {
        private string _nameUser;


        [JsonPropertyName("name_user")]
        public string NameUser { 
            get { return _nameUser; } 
            set { _nameUser = value; }
        }

        private string _firstName;
        [JsonPropertyName("first_name")]
        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        private string _lastName;
        [JsonPropertyName("last_name")]
        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        public userCreatedDTO() : this("","","")
        {
            
        }
        public userCreatedDTO(string nameUser, string firstName, string lastName)
        {
            this.NameUser = nameUser;
            this.FirstName = firstName;
            this.LastName = lastName;
        }

    }
}
