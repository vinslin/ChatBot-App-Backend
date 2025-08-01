
namespace ChatBot_App_Backend.data.Entities
{
    public class User
    {
        public Guid id { get; set; }

        public string name { get; set; }

        public string email { get; set; }

        public string password { get; set; }

        public int role { get; set; } // 0 = employee, 1 = manger, 2 = director

        public string created_at { get; set; }

        public string? updated_at { get; set; }

        public string? UpdartedBy { get; set; } // username of the user who updated the record
    }
}
