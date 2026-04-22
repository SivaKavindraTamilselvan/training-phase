namespace BusBooking.API.Models{
    public class Bus{
        public int Id{get;set;}
        public string RegisterNumber{get;set;}
        public int seats {get;set;}
        public decimal cost {get;set;}
        public int UserID {get;set;}
        public User User{get;set;}
    }
}