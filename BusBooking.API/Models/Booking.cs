namespace BusBooking.API.Models{
    public class Booking{
        public int Id{get;set;}
        public int UserId{get;set;}
        public int BusId{get;set;}
        public int RouteId {get;set;}

        public DateTime start_date {get;set;}
        public DateTime end_date {get;set;}
        public DateTime start_time {get;set;}
        public DateTime end_time {get;set;}


        public User User{get;set;}
        public Bus Bus {get;set;}
        public Route Route {get;set;}
    }
}