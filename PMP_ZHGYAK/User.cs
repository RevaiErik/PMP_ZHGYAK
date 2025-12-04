using System;

namespace PMP_ZHGYAK
{
    public class User
    {
        private int id;
        private SubscriptionType subscriptionType;
        private int fee;
        private DateTime joinDate;
        private DateTime lastPaymentDate;
        private CountryName country;
        private int age;
        private DeviceType deviceType;

        public int Id => id;
        public SubscriptionType SubscriptionType => subscriptionType;
        public int Fee => fee;
        public DateTime JoinDate => joinDate;
        public DateTime LastPaymentDate => lastPaymentDate;
        public CountryName Country => country;
        public int Age => age;
        public DeviceType DeviceType => deviceType;

        public User(string data)
        {
            var parts = data.Split(',');
            id = int.Parse(parts[0]);
            subscriptionType = (SubscriptionType)Enum.Parse(typeof(SubscriptionType), parts[1]);
            fee = int.Parse(parts[2]);
            joinDate = DateTime.Parse(parts[3]);
            lastPaymentDate = DateTime.Parse(parts[4]);
            country = (CountryName)Enum.Parse(typeof(CountryName), parts[5]);
            age = int.Parse(parts[6]);
            deviceType = (DeviceType)Enum.Parse(typeof(DeviceType), parts[7]);
        }

        public int SubscriptionInDays()
        {
            return (DateTime.Today - joinDate).Days;
        }

        public int DaysSinceLastPayment()
        {
            return (DateTime.Today - lastPaymentDate).Days;
        }

        public string DataAsText()
        {
            return $"User ID: {id} ({country}, {subscriptionType}, {deviceType}). Subscription: {SubscriptionInDays()} days, last payment: {DaysSinceLastPayment()} days.";
        }
    }
}
