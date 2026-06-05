using System;
namespace TestWindowsFormsApp
{
    public class Video
    {
        public string VideoCode, Category, Title, mainactor, director, Publisher;
        public DateTime PublishDate = DateTime.Today;
    }
    public class Member
    {
        public int MemberNo;
        public string Name, Jumin, Grade, Gender, Phone, Mobile, ZipCode, Address, CardId;
    }
    public class Setting
    {
        public int SwitchPeriod, NewRentDays, NewRentFee, NewOverdueFee,
                   OldRentDays, OldRentFee, OldOverdueFee;
    }
}