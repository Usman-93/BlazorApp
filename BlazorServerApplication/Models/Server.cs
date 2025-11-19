namespace BlazorServerApplication.Models;

public class Server
{
        public int ServerId { get; set; }
        public string? Name { get; set; }
        public string? City { get; set; }
        public bool IsOnline { get; set; }

    public Server()
    {
            Random random = new Random();
            int randomNumber = random.Next(0, 2);
            this.IsOnline = randomNumber == 0? false : true;
    }

}
