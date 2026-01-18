using System.ComponentModel.DataAnnotations.Schema;

namespace clientes.Models
{
    [Table("users")]
    public class User
    {
        private int _id;

        [Column("id")]
        public int Id { get { return _id; } set { _id = value; } }


        private string? _name;

        [Column("name")]
        public string Name { 
            get { 
                return (_name == null) ? "" : _name; 
            } 
            set { 
                if (value.Equals(null))
                {
                    _name = "";
                }
                } 
        }

        private string? _first_name;

        [Column("first_name")]
        public string First_name
        {
            set { _first_name = value; }
            get { return _first_name;  }
        }

        private string? _last_name;
        
        [Column("last_name")]
        public string Last_name
        {
            set { _last_name = value; }
            get { return _last_name;  }
        }

    }
}
